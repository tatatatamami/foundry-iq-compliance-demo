# Foundry IQ Knowledge Graphs (Public Preview)

Phase 1 の UI は引き続き Mock Mode です。この手順は UI と独立し、既存リソースを使って Search 内に Knowledge Source、Knowledge Base と管理対象インデックスを作成します。モデル呼び出しや取り込みには課金・時間が発生し得ます。実際のサービスでは未実行です。

## 前提と初期化

- PowerShell 7、Azure CLI、VS Code と REST Client 拡張機能。使用アカウントに issue 記載の Search/Blob ロール、Search のシステム割り当て ID に Blob 読み取りと Foundry モデル使用のロールが必要です。ロール設定済みでも実アクセスの確認が必要です。
- `config.example.json` を同じディレクトリの `config.local.json` にコピーし、subscription ID を設定します。現在のサブスクリプションと一致させてください。
- `az login` と `az account set --subscription <subscription-id>` 後、リポジトリルートの PowerShell で以下を**ドットソース**します。CLI から Storage Resource ID と Foundry アカウントの `properties.endpoint` を取得し、`payloads/generated/entity-source.json` を生成します。モデル endpoint が当該デプロイに対応することを Portal/CLI で確認してください。

```powershell
. ./scripts/foundry-iq/Initialize-Environment.ps1
code .
```

VS Code の REST Client は VS Code プロセスの環境変数を使用します。既存の VS Code インスタンスが環境を引き継がない場合は閉じてから起動してください。Search トークンは `https://search.azure.com/.default` スコープで取得し、プロセス環境にのみ保持します。期限切れ時は再実行して VS Code を再起動します。トークン、ローカル設定、レスポンスや生成物をコミット・共有しないでください。

`01-connection.http` の GET が成功すること、次のコマンドが想定コンテナーを読み取れることを確認します（ローカル利用者の権限の確認であり、Search の Managed Identity のアクセス証明ではありません）。

```powershell
az storage blob list --account-name stcompliancedemo --container-name compliance-documents --auth-mode login --query "[].name" -o tsv
```

Blob の実数と名称を `data/manifest.csv` と照合してください。リポジトリの prepared 文書は16件で、17件目は誤ラベルのため隔離されています。Azure に17件あるという前提は未検証です。隔離文書を取り込まず、差分を確認してください。

## Entity Graph

1. `data/ontology/compliance-ontology.jsonld` をレビューします。初期化スクリプトは JSON、平坦な型、重複 ID、オブジェクトプロパティの定義済み domain/range を検査しますが、**全 JSON-LD 制約を網羅する検証ではありません**。[公式仕様](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-entity-graph)と照合してください。ファイルがない場合は停止します。実在しない文書・関係を生成しません。
2. `02-entity-knowledge-source.http` を送る前に生成 JSON を確認してください。PUT は同名 source を更新し、取り込みを開始します。結果を監視するまで重複実行しないでください。
3. `03-ingestion-status.http` の定義で `azureBlobParameters.createdResources` の `index`、`graphIndex`、`indexer` を取得します。未返却なら待機して再取得し、固定名を推測しません。indexer 変数に返却名を設定します。status の `lastSynchronizationState.endTime`、空の `currentSynchronizationState`、`itemsUpdatesFailed` が 0 であることと、エラーを確認します。`synchronizationStatus: active` は完了を意味しません。`graphStatistics.triplesWritten` はその同期中の書き込み数で、グラフの総数ではありません。
4. `04-entity-knowledge-base.http` を実行し、`05-direct-graph-query.http` の graphIndex を返却名に変更します。エンティティ・1/2/3 hop・provenance を確認します。結果が空でも構文や同期の成功だけでは抽出成功を示しません。実際の根拠文書と照合してください。
5. `06-entity-retrieval.http` の activity、生成 GQL、graph result、references、hydrated source を確認します。グラフ探索が常に選ばれるとは限りません。

抽出後にオントロジーを変更する場合、作成時に再処理可能なキャッシュが必要です。後からキャッシュを追加したり、既存のオントロジーを削除したりできません。ここではキャッシュを構成していないため、変更には新しい source での再処理を計画してください。

## Topic Graph と比較

Topic Graph は Entity Graph の作成では生成されません。`07-topic-graph.http` はトピック作成を実行しません。[Foundry IQ skills plugin](https://learn.microsoft.com/en-us/azure/developer/azure-skills/plugins/foundry-iq/foundry-iq) が利用可能な環境で、既存 Azure リソースの再利用を指定し、操作・コストを個別に確認のうえ、同一データセットの**別の** content index とトピック index を準備してください。plugin が利用できない場合、ここで停止し未完了と記録します。Entity source が所有するインデックスを変更しないでください。

準備済みの content index で vector field の `topicGraphProfile` が `vectorSearch.topicGraphProfiles` を指し、profile の `indexName` がトピック index を指すこと、vectorizer が設定されていることを確認します。必要なリンクは別の content index に対して [公式手順](https://learn.microsoft.com/en-us/azure/search/vector-search-how-to-topic-graph)に従い設定します。作成後 `07` の名前とフィールドを実値に変更し、source と KB を作成します。

同じ質問を `06`、`08`、`09`、`10` に設定し比較します。`08`/`09` は Entity の `createdResources.index` を指定します。Topic 側も同じ文書集合を別途インデックスするため、チャンク化・フィールド・検索パラメーターの差を記録してください。`09` は検索対象フィールドに text vectorizer が必要です。結果の件数・出典・根拠一致・欠落・誤り・時間・topic balanced/diverse の違いを記録します。方式間でスコアを直接比較せず、法的結論とみなさないでください。

その他の手順、制限、検証記録項目は [設計・検証資料](../../docs/foundry-iq/validation-plan.md) を参照してください。質問を変数に入力する場合、JSON の引用符などは適切にエスケープしてください。
