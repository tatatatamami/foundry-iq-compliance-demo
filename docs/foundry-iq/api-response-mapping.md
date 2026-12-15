# API 応答の読み取り方

このページは Foundry IQ API のスキーマ定義ではありません。リポジトリに API の実応答はなく、アプリも Mock Mode のみです。エンドポイント、要求・応答 JSON、認証、API バージョンをここで推測・定義しないでください。実装時はリンク先の Microsoft Learn の手順と、その時点の API リファレンスを正とします。

## 作成・同期・抽出を分けて確認する

| 観測対象 | 読み取り方 | それだけでは言えないこと |
|---|---|---|
| knowledge source の作成応答 | source が受け付けられたことと、生成リソースへの参照を確認する | 文書の同期やグラフ抽出が完了したとは限らない |
| `createdResources` | source が所有する生成リソース名への参照。読み取り専用として扱う。初回の作成応答では `graphIndex` がまだ含まれない場合がある | プロパティが見えない時点で作成失敗、または空グラフとは断定できない |
| 同期状態 | source が同期可能な状態か、同期処理にエラーがないかを確認する | `synchronizationStatus: "active"` は同期可能であることを示し、抽出完了を意味しない |
| 同期中のグラフ統計 | `graphStatistics.triplesWritten` が返る場合、その同期で書き込まれた数として読む | グラフの総トリプル数とは限らない |
| 生成インデックス参照 | Learn の Entity graph 手順に従い、`createdResources.index` を source のチャンク参照、`createdResources.graphIndex` を直接のグラフクエリに使う | 生成リソース名を任意に変更したり、その managed index を直接編集したりしてよいわけではない |

作成応答が返ったこと、同期が可能なこと、同期が実行されたこと、文書からグラフ情報が抽出・書き込まれたことは、それぞれ別の確認段階です。いずれか一つの状態から次の段階を推定しないでください。抽出失敗の調査では、同期エラーと生成 indexer の状態を確認します。

上記のフィールド名と意味は、リンク先の Entity graph 手順で説明される範囲に限ります。ここに未記載のフィールド、状態値、応答全体の形、API バージョン依存の挙動を追加する場合は、公式リファレンスで確認してから別途記述してください。

### 公式ドキュメント

- [Entity graph の作成とクエリ — 生成リソースと同期状態](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-entity-graph)
- [Enrichment cache の管理](https://learn.microsoft.com/en-us/azure/search/enrichment-cache-how-to-manage)
- [Topic graph retrieval の構成](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-topic-graph)
