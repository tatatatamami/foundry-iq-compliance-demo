[CmdletBinding()]
param(
    [string]$ConfigPath = (Join-Path $PSScriptRoot 'config.local.json')
)

$ErrorActionPreference = 'Stop'

function Invoke-AzJson {
    param([string[]]$Arguments)
    $result = & az @Arguments --output json
    if ($LASTEXITCODE -ne 0) { throw "Azure CLI failed: az $($Arguments -join ' ')" }
    return ($result | ConvertFrom-Json)
}

$config = Get-Content -LiteralPath $ConfigPath -Raw | ConvertFrom-Json
foreach ($key in @('subscriptionId', 'searchEndpoint', 'storageResourceGroup', 'storageAccount', 'container', 'foundryResourceGroup', 'foundryResource', 'chatDeployment', 'chatModel', 'embeddingDeployment', 'embeddingModel')) {
    if (-not $config.$key -or $config.$key -match '^<.*>$') { throw "Set $key in $ConfigPath." }
}
$account = Invoke-AzJson @('account', 'show')
if ($account.id -ne $config.subscriptionId) {
    throw "Active subscription $($account.id) differs from configured subscription. Run az account set --subscription $($config.subscriptionId)."
}

$ontologyPath = Join-Path $PSScriptRoot '../../data/ontology/compliance-ontology.jsonld'
if (-not (Test-Path -LiteralPath $ontologyPath)) { throw "Ontology missing: $ontologyPath. Provide the original JSON-LD ontology." }
$ontology = Get-Content -LiteralPath $ontologyPath -Raw | ConvertFrom-Json -AsHashtable
if ($ontology['@context'] -isnot [System.Collections.IDictionary] -or $ontology['@graph'] -isnot [array] -or $ontology['@graph'].Count -eq 0) {
    throw 'Ontology must contain an object @context and a nonempty flat @graph.'
}
$classes = @{}
$ids = @{}
foreach ($entry in $ontology['@graph']) {
    if ($entry -isnot [System.Collections.IDictionary] -or -not $entry['@id'] -or $entry['@type'] -notin @('owl:Class', 'owl:ObjectProperty', 'owl:DatatypeProperty')) {
        throw 'Each ontology entry must have an @id and a supported flat class or property type.'
    }
    if ($ids.ContainsKey($entry['@id'])) { throw "Duplicate ontology id: $($entry['@id'])" }
    $ids[$entry['@id']] = $true
    if ($entry['@type'] -eq 'owl:Class') { $classes[$entry['@id']] = $true }
}
foreach ($entry in $ontology['@graph'] | Where-Object { $_['@type'] -eq 'owl:ObjectProperty' }) {
    if (-not $classes.ContainsKey($entry['rdfs:domain']['@id']) -or -not $classes.ContainsKey($entry['rdfs:range']['@id'])) {
        throw "Object property $($entry['@id']) must refer to declared domain and range classes."
    }
}

$storage = Invoke-AzJson @('storage', 'account', 'show', '--name', $config.storageAccount, '--resource-group', $config.storageResourceGroup)
$foundry = Invoke-AzJson @('cognitiveservices', 'account', 'show', '--name', $config.foundryResource, '--resource-group', $config.foundryResourceGroup)
if (-not $storage.id -or -not $foundry.properties.endpoint -or $foundry.properties.endpoint -notmatch '^https://[^/]+/?$') {
    throw 'Could not discover a storage resource ID and HTTPS Foundry model endpoint.'
}
$token = & az account get-access-token --scope 'https://search.azure.com/.default' --query accessToken --output tsv
if ($LASTEXITCODE -ne 0 -or -not $token) { throw 'Failed to obtain Search access token.' }

$modelEndpoint = $foundry.properties.endpoint.TrimEnd('/')
function New-Model($deployment, $model) {
    return @{ kind = 'azureOpenAI'; azureOpenAIParameters = @{ resourceUri = $modelEndpoint; deploymentId = $deployment; modelName = $model } }
}
$payload = @{
    name = 'compliance-entity-ks'
    kind = 'azureBlob'
    resultsProcessing = 'none'
    azureBlobParameters = @{
        connectionString = "ResourceId=$($storage.id)"
        containerName = $config.container
        ingestionParameters = @{
            contentExtractionMode = 'minimal'
            disableImageVerbalization = $true
            chatCompletionModel = New-Model $config.chatDeployment $config.chatModel
            embeddingModel = New-Model $config.embeddingDeployment $config.embeddingModel
        }
        graphExtraction = @{
            graphName = 'compliance-graph'
            pageDegreeOfParallelism = 2
            ontology = @{ kind = 'inline'; name = 'compliance-v1'; value = ($ontology | ConvertTo-Json -Depth 100 -Compress) }
        }
    }
}
$generated = Join-Path $PSScriptRoot 'payloads/generated'
New-Item -ItemType Directory -Force -Path $generated | Out-Null
$payload | ConvertTo-Json -Depth 100 | Set-Content -LiteralPath (Join-Path $generated 'entity-source.json') -Encoding utf8

$env:FOUNDRY_IQ_SEARCH_ENDPOINT = $config.searchEndpoint.TrimEnd('/')
$env:FOUNDRY_IQ_SEARCH_TOKEN = $token
$env:FOUNDRY_IQ_MODEL_ENDPOINT = $modelEndpoint
$env:FOUNDRY_IQ_CHAT_DEPLOYMENT = $config.chatDeployment
$env:FOUNDRY_IQ_CHAT_MODEL = $config.chatModel
Write-Host "Subscription: $($account.id); Foundry endpoint: $modelEndpoint"
Write-Host "Generated payloads/generated/entity-source.json. Search token is in the current process environment only."
Write-Host 'Check Search access with 01-connection.http and Blob access with az storage blob list --auth-mode login.'
Write-Warning 'Ontology checks are structural only; review the full constrained JSON-LD specification before creating the source.'
