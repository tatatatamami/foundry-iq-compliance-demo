using System.Text.Json;
using ComplianceStudio.Core;

namespace ComplianceStudio.Infrastructure;

public sealed class MockResearchService : IResearchService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private static readonly IReadOnlyList<Fixture> Fixtures = LoadFixtures();

    public Task<ResearchResult> ResearchAsync(ResearchRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var fixture = FindFixture(request.Question);
        if (fixture is null)
            return Task.FromResult(new ResearchResult(request.Question, false, new([], []), [],
                new("対応するモックシナリオがありません。質問例をお試しください。", [], [], [])));

        var evidence = fixture.Evidence.Select(e => new EvidenceDocument(e.Id, e.Title, e.DocumentType,
            e.ArticleReference, "", e.SourceUrl, null)).ToArray();
        var findings = fixture.Rules.Select(r => new ResearchFinding(r.Title, r.Description, r.EvidenceIds)).ToArray();
        var nodes = new List<GraphNode> { new("subject", fixture.Subject, "Research Subject", fixture.Summary, []) };
        nodes.AddRange(evidence.Select(e => new GraphNode(e.Id, e.Title, e.DocumentType, e.ArticleReference, [e.Id])));
        var edges = evidence.Select(e => new GraphEdge("edge-" + e.Id, "subject", e.Id, "related", "確認する", [e.Id])).ToArray();
        return Task.FromResult(new ResearchResult(request.Question, true, new(nodes, edges), evidence,
            new(fixture.Summary, findings, fixture.Conditions, fixture.Review)));
    }

    public async Task<RetrievalComparisonResult> CompareAsync(ResearchRequest request, CancellationToken cancellationToken = default)
    {
        var result = await ResearchAsync(request, cancellationToken);
        return new(Enum.GetValues<RetrievalMode>().Select(mode => new RetrievalComparison(mode,
            result.HasResults ? "説明用モック結果。実際の検索は実行していません。" : "対応するモックシナリオがありません。",
            result.Evidence, result.Graph.Nodes.Select(n => n.Label).ToArray(), new(result.Evidence.Count, null))).ToArray());
    }

    private static Fixture? FindFixture(string question)
    {
        if (string.IsNullOrWhiteSpace(question)) return null;
        // Require scenario-specific combinations rather than returning an unrelated default.
        var q = question.Normalize().ToLowerInvariant();
        if (q.Contains("コンプガチャ") || (q.Contains("ガチャ") && (q.Contains("集め") || q.Contains("揃え"))) ||
            (q.Contains("アイテム") && q.Contains("同種類") && q.Contains("異なる種類") && q.Contains("規制")))
            return Fixtures.FirstOrDefault(f => f.Id == "complete");
        if ((q.Contains("くじ") || q.Contains("ランダム")) &&
            (q.Contains("有料") || q.Contains("販売") || q.Contains("商品"))) return Fixtures.FirstOrDefault(f => f.Id == "random");
        if ((q.Contains("購入") || q.Contains("キャンペーン")) &&
            (q.Contains("特典") || q.Contains("抽選") || q.Contains("賞品"))) return Fixtures.FirstOrDefault(f => f.Id == "campaign");
        return null;
    }

    private static IReadOnlyList<Fixture> LoadFixtures()
    {
        var assembly = typeof(MockResearchService).Assembly;
        return assembly.GetManifestResourceNames().Where(n => n.EndsWith(".json", StringComparison.Ordinal))
            .Select(n => { using var stream = assembly.GetManifestResourceStream(n)!; return JsonSerializer.Deserialize<Fixture>(stream, JsonOptions)!; }).ToArray();
    }

    private sealed record Fixture(string Id, string Subject, string Summary, FixtureEvidence[] Evidence, FixtureRule[] Rules, string[] Conditions, string[] Review);
    private sealed record FixtureEvidence(string Id, string Title, string DocumentType, string ArticleReference, string SourceUrl);
    private sealed record FixtureRule(string Title, string Description, string[] EvidenceIds);
}
