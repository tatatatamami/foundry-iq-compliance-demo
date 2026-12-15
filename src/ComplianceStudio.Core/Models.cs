namespace ComplianceStudio.Core;

public enum RetrievalMode { Keyword, Vectors, TopicGraph, EntityGraph }

public record ResearchRequest(string Question, RetrievalMode Mode);
public record EvidenceDocument(string Id, string Title, string DocumentType, string ArticleReference, string Content, string SourceUrl, DateTimeOffset? RetrievedAt);
public record GraphNode(string Id, string Label, string EntityType, string Description, IReadOnlyList<string> EvidenceIds);
public record GraphEdge(string Id, string SourceId, string TargetId, string RelationshipType, string Label, IReadOnlyList<string> EvidenceIds);
public record KnowledgeGraph(IReadOnlyList<GraphNode> Nodes, IReadOnlyList<GraphEdge> Edges);
public record ResearchFinding(string Title, string Description, IReadOnlyList<string> EvidenceIds);
public record ResearchReport(string ExecutiveSummary, IReadOnlyList<ResearchFinding> ApplicableRules, IReadOnlyList<string> ConditionsAndExceptions, IReadOnlyList<string> AdditionalReviewItems);
public record RetrievalMetrics(int DocumentCount, TimeSpan? Elapsed);
public record RetrievalComparison(RetrievalMode Mode, string Overview, IReadOnlyList<EvidenceDocument> Documents, IReadOnlyList<string> Entities, RetrievalMetrics Metrics);
public record RetrievalComparisonResult(IReadOnlyList<RetrievalComparison> Results, bool IsMock = true);
public record ResearchResult(string Question, bool HasResults, KnowledgeGraph Graph, IReadOnlyList<EvidenceDocument> Evidence, ResearchReport Report, bool IsMock = true);

public interface IResearchService
{
    Task<ResearchResult> ResearchAsync(ResearchRequest request, CancellationToken cancellationToken = default);
    Task<RetrievalComparisonResult> CompareAsync(ResearchRequest request, CancellationToken cancellationToken = default);
}
