# オントロジー設計と変更方針

## チェックイン済みの設計語彙

唯一のチェックイン済みオントロジー案は [`data/ontology/compliance-ontology.jsonld`](../../data/ontology/compliance-ontology.jsonld) です。名前空間 `https://example.org/compliance#` はサンプル用です。本番用 URI や、Foundry IQ に登録済みのオントロジーを表してはいません。

### クラス

JSON-LD に定義されたクラス名は次のとおりです。大文字・小文字を含め、識別子をそのまま扱います。

- `Law` — 法律
- `Article` — 法令の条文
- `Notice` — 告示
- `Guidance` — 告示の運用基準、通達、行政機関の公式解説
- `FAQ` — 行政機関の個別 Q&A。掲載ページ名と質問番号を組み合わせて識別
- `RegulatoryConcept` — 景品類、一般懸賞、カード合わせ等の規制上の概念
- `SalesMechanism` — 有料ガチャ、有料くじ、購入特典等の方式
- `Requirement` — 明記された制限・禁止等の要求事項
- `Condition` — 要求事項の適用・非該当判断に必要な条件
- `Exception` — 対象の規制について明示された適用除外・非該当条件

### 関係

定義済みの object property は以下です。実際のデータに関係が存在することを保証するものではありません。

| 関係 | domain → range | 意味 |
|---|---|---|
| `containsArticle` | `Law` → `Article` | 法律に属する条文 |
| `authorizesNotice` | `Article` → `Notice` | 条文が告示の根拠であることが明記される場合 |
| `designatesConcept` | `Notice` → `RegulatoryConcept` | 告示が指定・定義する概念 |
| `definesConcept` | `Article` → `RegulatoryConcept` | 条文で定義される概念 |
| `interpretsNotice` | `Guidance` → `Notice` | 運用基準等が対象とする告示 |
| `referencesNotice` | `FAQ` → `Notice` | Q&A が明記する告示への参照 |
| `referencesGuidance` | `FAQ` → `Guidance` | Q&A が明記する通達・解説への参照 |
| `referencesArticle` | `FAQ` → `Article` | Q&A が明記する条文への参照 |
| `discussesMechanism` | `FAQ` → `SalesMechanism` | Q&A が扱う販売・提供方式 |
| `discussesConcept` | `FAQ` → `RegulatoryConcept` | Q&A が論じる規制概念 |
| `establishesRequirement` | `Notice` → `Requirement` | 告示が明記する制限・禁止 |
| `hasCondition` | `Requirement` → `Condition` | 要求事項の適用条件 |
| `hasException` | `Requirement` → `Exception` | 要求事項に対する明示的な例外 |
| `clarifiesCondition` | `Guidance` → `Condition` | 運用基準で説明される条件 |
| `illustratesCondition` | `FAQ` → `Condition` | Q&A が具体例で説明する条件 |
| `illustratesException` | `FAQ` → `Exception` | Q&A が明示する非該当・適用除外 |

関係を追加する際は、根拠文書の記述がその関係を支持するかをレビューします。FAQ が法令上の一般ルールを作る、例外が他の規制にも及ぶ、旧条番号が現行条番号と同一である、といった推定はしません。条番号や法令の改正時点は出典とともに区別します。

## オントロジーの更新

Entity graph のオントロジーは knowledge source 作成時に選定してください。Microsoft Learn の手順では、後からオントロジーを変更する必要がある場合、knowledge source 作成時に再処理を有効にした enrichment cache を構成する必要があります。この cache は後付けできません。作成時に cache を有効にしていない source では、変更したオントロジーを使う新しい source を作成する方針とし、既存 source の managed index を編集して対応しないでください。

変更前後でクラス・関係の差分、既存データへの影響、再処理の要否、根拠との対応をレビューします。cache の存在や設定状態はこのリポジトリから確認できず、ここでは live access も行っていません。

### 公式ドキュメント

- [Entity graph の作成とクエリ](https://learn.microsoft.com/en-us/azure/search/agentic-knowledge-source-how-to-entity-graph)
- [Enrichment cache の管理](https://learn.microsoft.com/en-us/azure/search/enrichment-cache-how-to-manage)
