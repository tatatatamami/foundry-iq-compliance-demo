using ComplianceStudio.Core;
using ComplianceStudio.Infrastructure;

namespace ComplianceStudio.Tests;

public class MockResearchServiceTests
{
    private readonly MockResearchService service = new();

    [Theory]
    [InlineData("有料ガチャで異なる種類のアイテムをすべて集めた利用者に限定特典を提供する場合", "有料ガチャ・コンプガチャ")]
    [InlineData("有料くじでランダムに商品を提供する場合", "ランダム型商品販売・有料くじ")]
    [InlineData("商品購入者全員への特典と抽選による賞品", "購入特典・抽選キャンペーン")]
    [InlineData("同種類のアイテムを集める場合と、異なる種類のアイテムを集める場合の規制", "有料ガチャ・コンプガチャ")]
    public async Task MatchesScenariosAndKeepsEvidenceReferences(string question, string subject)
    {
        var result = await service.ResearchAsync(new(question, RetrievalMode.EntityGraph));
        Assert.True(result.HasResults);
        Assert.Contains(result.Graph.Nodes, n => n.Label == subject);
        Assert.All(result.Graph.Edges.SelectMany(e => e.EvidenceIds), id => Assert.Contains(result.Evidence, e => e.Id == id));
        Assert.All(result.Evidence, e => { Assert.Empty(e.Content); Assert.Null(e.RetrievedAt); });
    }

    [Fact]
    public async Task UnknownQuestionDoesNotReturnUnrelatedResults()
    {
        var result = await service.ResearchAsync(new("個人情報保護について教えてください", RetrievalMode.Keyword));
        Assert.False(result.HasResults);
        Assert.Empty(result.Evidence);
    }

    [Fact]
    public async Task GenericItemCollectionIsNotAssumedToBeGacha()
    {
        var result = await service.ResearchAsync(new("ゲーム内でアイテムを集める方法", RetrievalMode.Keyword));
        Assert.False(result.HasResults);
    }

    [Fact]
    public async Task ComparisonIsExplicitlyMockAndHasNoInventedTiming()
    {
        var comparison = await service.CompareAsync(new("有料くじの商品", RetrievalMode.Keyword));
        Assert.True(comparison.IsMock);
        Assert.Equal(4, comparison.Results.Count);
        Assert.All(comparison.Results, result => Assert.Null(result.Metrics.Elapsed));
    }

    [Fact]
    public async Task HonorsCancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.ResearchAsync(new("ガチャ", RetrievalMode.Keyword), cts.Token));
    }
}
