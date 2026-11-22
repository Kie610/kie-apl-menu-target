# Agent instructions

kieAplMenuTarget（`com.kie.kie-apl-menu-target`）のリポジトリ。**このフォルダのルートが
そのまま VPM パッケージ**である。

## Scope and precedence

ユーザーの明示的な指示、この文書、既存コードの順に優先する。
ワークスペース全体の振り分け規則は `../../AGENTS.md` にある。

このリポジトリには実装だけが含まれる。**Unity 上での検証は `../../avatar-dev` で行う**
（`file:` 参照で読まれている）。

## Project contract

利用者はアバター制作者である。公開契約は次の 3 つ。

- 公開レベル: 第三者に配布する公開製品。
- 内部実装: `Editor/` と `Runtime/` の実装詳細、テスト用エントリポイント、ログ文言の内部構造。

- コンポーネント `AplMenuTarget`（`Runtime/AplMenuTarget.cs`）とそのフィールド名
  （0.3.0-alpha 時点: `targetLibraries`）
- 設置先の解決規則。**既定は MA Menu Group**で、コンポーネントは設置先と
  同一オブジェクトに配置する必要がある（0.2.1-alpha で確定）。
  **`targetLibraries` を指定した設置先は選択制**（指定したライブラリだけが入る）、
  **空の設置先は受け皿**（未指定の全ライブラリが入る。受け皿は階層順で最初の 1 つ
  だけが有効）。受け皿が無い未指定ライブラリは動かさない（0.3.0-alpha で確定。
  規則の正本は `Editor/AplMenuTargetPlugin.BuildPlan` の doc コメント）
- パッケージ ID `com.kie.kie-apl-menu-target`

## Dependencies and prior art

- `com.vrchat.avatars` ^3.7.0 / `nadena.dev.ndmf` ^1.14.0 / `nadena.dev.modular-avatar` ^1.10.0
- **対象は AvatarPoseLibrary（HhotateA）**。APL は購入アセットであり、このリポジトリには含まれない
- MA Menu Install Target が機能しない経路を補うのが目的。MA の既存機能と重複させない

## Invariants

- **APL 本体には手を加えない。** コンポーネントを動かさずにメニューだけを移すことが機能の内容である
- 設置先が不正な場合は黙って破棄せず、インスペクタで理由を示す（0.2.0-alpha で追加）

## APL 更新時の追従点検（0.2.2-alpha で明文化）

本パッケージは APL の内部に 4 点だけ依存している。**APL を更新したら、以下を
APL のソースコードと照らし合わせてから使う**（すべて `Editor/AplMenuTargetPlugin.cs` 冒頭の定数と判定）。

| こちら側 | APL 側の照合先 | ずれたときの症状 |
| --- | --- | --- |
| `AplPlugin` 定数（プラグイン型 FullName） | `DataConvertPlugin` の型名（QualifiedName を上書きしていないため FullName がそのまま ID） | `BeforePlugin` が空振りし、実行順序が保証されなくなる。**実装が警告を出す**（ライブラリは見つかったのにプラグイン型が解決できない場合） |
| `AplComponent` 定数（コンポーネント型 FullName） | `AvatarPoseLibrary` の型名 | ライブラリが 1 件も見つからなくなる。「見つかりません」警告で気づく |
| `IsMenuContainer` の判定条件 | `DataConvertPlugin.IsItemRoot` | こちらは入れ物と認識したが APL が認識しない＝移動したのに既定位置へ出る |
| 「親の中へ展開する」挙動そのもの | `DataConvertPlugin.BuildRuntimeMenu`（Installer をルートへ移す処理を含む） | 機能全体が無効化される |

点検後は動作確認（実機 or avatar-dev）を 1 回通し、`HANDOFF.agent.md` の verified を更新する。

## Tests

EditMode の単体テストは `../../avatar-dev-mini/Assets/Tests/Editor/`（別リポジトリ）にある。
APL 実物は使わず、同じ FullName のダミー型で `ApplyTo` の分岐を検証する。
実物との結合確認は実機（または avatar-dev）で行う。

## Change scope

- 1 つの変更で触れるのは 1 つの関心事に限る
- `CHANGELOG.md` は版ごとに記載する
- **`Editor/` か `Runtime/` を触ったら、コミット前に `../../avatar-dev-mini` で
  EditMode テストを実行する**（CI は無い。Unity のライセンスが必要なため手動で運用）。
  コマンドは `avatar-dev-mini/AGENTS.md` の Commands にある

## Safety and truth

- 実際に実行した検査だけを報告する。skip した検査と未実行の検査は PASS ではない。
  合否は件数付きで記載する
- 実アバターを対象とする検証は必ず複製に対して行う
- 明示的な権限なしに push、Release 作成、公開、remote 変更を行わない

## Commands

Unity の検証は `../../avatar-dev` を開いて行う。APL の実物が必要な検証は、購入アセットの
入ったプロジェクトでしか確認できない。その場合は対象と手順を報告に記載する。

## Release

1. `package.json` の `version` と `CHANGELOG.md` の見出しを合わせてコミットする
2. push 後、GitHub Actions の `Build Release`（`workflow_dispatch`）を手動で実行する
3. `../../vpm-listing` の `Build Repo Listing` が Release を拾う

## Handoff maintenance

現在の状態は `HANDOFF.agent.md` が正本である。作業メモをワークスペース直下に置かない。

### 管理資料の役割と更新責任

- `AGENTS.md`: リポジトリの恒久的な規約、公開契約、参照条件、検証条件を記録する。
  規約・契約・参照条件が変わった担当者が更新し、200 行・16,384 UTF-8 bytes 以下を維持する。
- `HANDOFF.agent.md`: 現在の状態、判断、実行済みの証拠、未実行、次の作業を
  handoff v1 schema で記録する。作業を終える担当者が live state と実行結果を更新する。
- `docs/`: 詳細な手順、根拠、旧状態の履歴を置く。現行の状態や規約と重複させず、必要な担当者が更新する。場面別の手順は `docs/agent-appendix.md` を該当作業時だけ読む。Obsidian Vault の `記録/kieAplMenuTarget/引き継ぎ履歴/`（`obsidian_semantic_search` または `obsidian_search_notes` の `folder` で引く）は旧状態と移行履歴の正本である。
- `CLAUDE.md`: `@AGENTS.md` から始まる Claude bridge として維持する。

手順パッケージ: `ai-project-management 0.5.0`（`WORKSPACE-ADOPT-PROMPT.md` 経由、2026-09-13）。
