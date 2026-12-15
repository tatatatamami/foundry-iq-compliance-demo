# トラブルシューティング

以下は Microsoft Learn に記載された動作をもとにした確認項目です。このリポジトリから Azure リソースの状態を参照しておらず、実際に発生した障害や診断結果を示すものではありません。

| 症状 | 確認・対応 |
|---|---|
| 作成直後に `createdResources.graphIndex` が見えない | 作成応答に `graphIndex` が含まれない場合があります。source の状態を再確認し、公式手順に沿って生成リソースが利用可能になってから参照します。見えないことだけで作成失敗とは判断しません。 |
| source が `active` なのに抽出結果がない | `active` は同期可能であることを示すので、抽出完了と同一視しません。同期が実行されたか、同期エラーと indexer の状態に問題がないかを確認します。 |
| `triplesWritten` が 0、または期待より小さい | この値は該当同期で書き込まれた数であり、グラフ全体の件数ではありません。値だけで既存グラフの有無や総量を断定せず、同期の診断情報とクエリ結果を確認します。 |
| 抽出したい関係・クラスが欠ける | 入力文書、抽出テキスト、作成時に選んだオントロジー、同期エラーを順に確認します。関係が文書で裏付けられているかも見直します。 |
| 作成済み source のオントロジーを変更できない | source 作成時に再処理有効の enrichment cache を設定したか確認します。cache は後付けできません。作成時に構成していなければ、更新オントロジーで新しい source を作成する方針です。managed index を直接編集して回避しません。 |
| Topic graph retrieval が使えない | Foundry IQ skills plugin が topic index を準備しているか確認し、既存コンテンツ index のベクトルフィールドと topic index のリンク・互換性、および同一 Search service 上の構成を確認します。Entity graph の managed index は編集せず、Topic graph 用の所有・管理対象 index を使います。 |
| 根拠に FAQ Q25 が出る、または件数が 17 件になる | `data/manifest.csv` では準備済み 16 件、別に誤ラベルの quarantine 1 件です。`faq_card_25_mislabeled.txt` を有料くじ Q25 として扱っていないか確認します。正しい Q25 は取得・照合されるまで利用対象外です。 |
| 画面に実データのような結果が表示される | このアプリの結果は説明用のモックです。Foundry IQ に接続した検索・抽出・同期結果として引用せず、原典と最新情報を公式サイトで確認してください。 |

### 公式ドキュメント

- [Entity graph の作成とクエリ](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-entity-graph)
- [Topic graph retrieval の構成](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-topic-graph)
- [Topic graph によるベクトル検索結果の多様化](https://learn.microsoft.com/en-us/azure/search/vector-search-how-to-topic-graph)
- [Enrichment cache の管理](https://learn.microsoft.com/en-us/azure/search/enrichment-cache-how-to-manage)
