# Entity graph と Topic graph の使い分け

## このリポジトリの位置づけ

このリポジトリは Mock Mode のデモです。`data/ontology/compliance-ontology.jsonld` は設計用の JSON-LD オントロジーであり、Azure 上の Foundry IQ に登録・検証されたことを示すものではありません。アプリケーションは Foundry IQ に接続せず、検索、抽出、同期、リソース作成も実行しません。以下は実装前の設計指針であり、稼働中リソースについての説明ではありません。

## 目的の違い

| 観点 | Entity graph | Topic graph |
|---|---|---|
| 表すもの | オントロジーに沿った、明示的なエンティティと型付き関係 | 文書集合の意味的なトピックと、検索結果の多様性 |
| 主な問い | 「どの FAQ がどの告示を参照するか」「要求事項にどの条件・例外があるか」などの関係・多段探索 | 「関連する複数のテーマから根拠文書を見つける」などの検索結果のテーマ分散 |
| 基盤 | Blob 文書のグラフ抽出と、作成時に指定するオントロジー | Foundry IQ skills plugin が準備する topic index と、それを使う検索設定 |
| このデモでの用途 | 規制文書間の根拠・解釈関係を、出典付きで設計する | 通常の文書検索で、特定テーマに偏らない根拠候補を得る設計 |

Entity graph は Topic graph の別名や単なる検索ランキングではありません。Entity graph は概念・関係の明示的なモデル、Topic graph はベクトル検索結果を複数トピックにまたがって選ぶ仕組みです。両方を使う場合も、用途とデータフローを分けて検証します。

## 推奨する構成境界

1. Entity graph 用の Blob knowledge source には、確認済みの規制文書と、このリポジトリのオントロジー案を基にレビューしたオントロジーを使います。
2. Topic graph を使う場合は、Foundry IQ skills plugin で topic index を準備し、対応するコンテンツ index と検索設定を構成します。Topic graph 機能にこの plugin が必要です。
3. Entity graph の knowledge source が所有・生成する managed index は直接編集しません。Topic graph は、所有者が管理する別のコンテンツ index で構成してください。Entity graph の抽出データや managed index を Topic graph の設定先とみなさないでください。
4. いずれの構成も、作成後に実際のリソース、同期結果、出典の対応を確認してから利用します。ここでは live access を行っていません。

### 公式ドキュメント

- [Entity graph の作成とクエリ](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-entity-graph)
- [Topic graph retrieval の構成](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-topic-graph)
- [Topic graph によるベクトル検索結果の多様化](https://learn.microsoft.com/en-us/azure/search/vector-search-how-to-topic-graph)
- [Foundry IQ の Microsoft Learn ガイド](https://learn.microsoft.com/en-us/azure/developer/azure-skills/plugins/foundry-iq/foundry-iq)
