# Entertainment Compliance Studio

Microsoft Foundry IQ の Knowledge Graphs を想定した、エンターテインメント業界向け規制調査ワークスペースの Phase 1 デモです。**Mock Mode のみ**で動作し、Azure への接続やリソース作成は行いません。調査結果は説明用であり、法的助言ではありません。

Phase 2 の独立した Azure 検証手順は [Foundry IQ スクリプト](scripts/foundry-iq/README.md) を参照してください。UI との接続はありません。

## 起動

.NET 10 SDK が必要です。

```sh
dotnet restore ComplianceStudio.sln
dotnet build ComplianceStudio.sln
dotnet test ComplianceStudio.sln
dotnet run --project src/ComplianceStudio.Web
```

起動時に表示される URL をブラウザーで開きます。質問例を選び「調査を実行」を押してください。対応するモックは有料ガチャ・コンプガチャ、ランダム型商品販売・有料くじ、購入特典・抽選キャンペーンの３種類です。簡易的なキーワード判定のため、これらに近い自由入力でも対応できない場合があります。

Knowledge Explorer のノードを選ぶと関連する根拠を表示します。Retrieval Lab、Research Report、Evidence Explorer に切り替えても入力は保持されます。Presentation Mode は 16:9 のスクリーンショット向けです。Markdown コピーにはブラウザーのクリップボード権限と安全なコンテキスト（localhost または HTTPS）が必要です。

## 構成

- `src/ComplianceStudio.Core`: モデルと `IResearchService`。
- `src/ComplianceStudio.Infrastructure`: JSON フィクスチャを読み込む `MockResearchService`。
- `src/ComplianceStudio.Web`: Blazor Interactive Server、Fluent UI、ローカル配信の Cytoscape.js。
- `data/mock`: 説明用フィクスチャ。グラフの関係は実検索結果ではありません。
- `tests/ComplianceStudio.Tests`: モックのシナリオ判定、根拠参照、キャンセル等のテスト。

原文は取得していないため表示・ハイライトしません。取得日時も記録していません。リンク先の公式サイトで原典と最新情報を確認してください。比較画面は４方式の動作を示すために同じモック根拠を表示し、実検索、精度、処理時間は計測していません。

## 設定と今後の接続

`src/ComplianceStudio.Web/appsettings.json` の `Research:MockMode` は既定で `true` です。`false` は Live Mode 未実装のため起動時に明示的にエラーとなります。将来は確認済みの Foundry IQ API 仕様に基づき `IResearchService` の実装、認証・設定、根拠取得とエラー処理を追加し、DI 登録を切り替えてください。認証情報は安全な構成プロバイダーから供給し、ソースに含めないでください。
