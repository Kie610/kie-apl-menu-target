# Handoff history

## Migration record

- procedure: ai-project-management 0.5.0 (WORKSPACE-ADOPT-PROMPT.md 経由, 2026-09-13)
- 2026-09-13: 旧 HANDOFF.agent.md を現行 handoff v1 schema へ正規化。日付・コマンド・件数・パス・ブランチ名・SHA は保持し、継続行を単一の C/A/U 箇条書きへまとめ、Next に blocked-by を付与し、live state（HEAD、upstream、dirty code 4 件）を更新した。現在も有効な公開契約・設計理由・検証条件は現行資料へ残した。
- 採用: C/A/U、証拠の status/kind/command/environment/scope/counts、skip と未実行の分離、live state 優先、AGENTS.md の上限、handoff v1 の役割分離。既存の検証・引き継ぎ運用へそのまま適用できる。
- 適合採用: Project contract、design priorities（既存動作・公開契約・最小実装の優先）、安全性、テストの真実性、現行資料と履歴の役割分離、作業後の更新責任、第三者配布向けの main/upstream の記録。既存の公開契約・既存ブランチ運用・対象レーンを優先して取り込んだ。
- 採用: `HANDOFF.md` 索引と `docs/agent-appendix.md` 補遺。役割と読む条件を短く分離し、現行資料への導線を追加するため。専用 worktree/branch の原則とリリースブランチ運用は既存の親統合責任・リリース手順に合わせて適用する。\n- 不採用: 今回の対象外である依存追加、外部サービス、課金、公開、push、remote 変更。管理資料合成の範囲を越えるため。

## Original HANDOFF.agent.md before 2026-09-13 migration

```markdown
# Agent handoff v1

updated: 2026-08-23
repo: D:/GitHub_WorkSpace/VRC/kie-packages/com.kie.kie-apl-menu-target (origin = github.com/Kie610/kie-apl-menu-target)
work_branch: main
upstream: origin/main (**1.0.0 をリリース済み**・VPM listing へ配信済み・未 push 1 件あり)
base: main@b8406bb
goal: AvatarPoseLibrary のメニューを、コンポーネントを動かさずに好きな場所へ設置する

## State

complete:
- C: 0.3.0-alpha (ローカル)。**ライブラリごとの設置先指定** — `AplMenuTarget` へ
  `targetLibraries` (GameObject リスト) を追加。指定した設置先は選択制、空は受け皿
  (従来挙動)。受け皿複数は従来どおり最初のみ + 警告。不正参照・重複指定は警告、
  受け皿の無い未指定ライブラリは動かさず情報ログ。インスペクタのプレビューは
  BuildPlan (ビルドと同一の計画関数) を共有して追随
- C: 0.2.2-alpha (ローカル)。エッジケース対応の回 — ルート付き APL / 設置先が APL の
  子孫 / 設置先複数、の 3 件を「壊れず・黙らず」へ。APL プラグイン型の消失検知を追加。
  EditMode テスト 7 件を avatar-dev-mini へ新設
- C: 0.2.1-alpha 公開済み。既定の設置先を MA Menu Group にし、同一オブジェクト必須を明記した回
- C: 設置先が不正なことをインスペクタで知らせる (0.2.0-alpha)

verified:
- C: 2026-08-23 — evidence: status=PASS; kind=runtime; command=Unity.exe -batchmode
  -nographics -runTests -testPlatform EditMode (avatar-dev-mini); scope=0.3.0-alpha
  (targetLibraries) — 単体 12 (新規 5: 出し分け / 混在 / 受け皿なし / 不正参照 / 重複指定)
  + 結合 7 (APL 実物 1.2.42。複数警告の文言を新規則へ更新した 1 件を含む) + VRC SDK 同梱 7;
  counts=**26 / 26 PASS / 0 FAIL**。既存テストの挙動互換は「受け皿複数」文言の
  意図的変更 1 件を除き無修正で維持
- C: 2026-08-23 — evidence: status=PASS; kind=runtime; command=Unity.exe -batchmode
  -runTests -testPlatform EditMode (avatar-dev-mini); environment=Windows 11 /
  Unity 2022.3.22f1 / APL 実物なし (同一 FullName のダミー型);
  scope=ApplyTo の分岐 7 件 (正常系 1 / バグ再現 3 / 回帰 3);
  counts=**修正前: 合格 4 / 不合格 3 (バグ 3 件が想定どおり落ちる) → 修正後: 合格 7 / 不合格 0**
  (ラン全体は VRC SDK 同梱テスト 7 件込みで 14/0)
- C: 2026-08-23 — evidence: status=PASS; kind=runtime; command=Unity.exe -batchmode
  -runTests -testPlatform EditMode (avatar-dev-mini); environment=Windows 11 /
  Unity 2022.3.22f1 / **APL 実物 1.2.42**;
  scope=NDMF のビルドを通した結合 2 件 (正常系 = 生成メニューが設置先 SubMenu 配下へ出る /
  対照 = kieAplMenuTarget 無しでは出ず APL 既定のルート直下へ出る);
  counts=**ラン全体 16/0** (結合 2 + 単体 7 + VRC SDK 同梱 7)。
  ログで `[kieAplMenuTarget] ... 'Menu' の下へ移しました` → `AvatarPose: Data Converting...`
  の順序を確認 (BeforePlugin として、APL 本体の変換より前に実物へ介入できている)
- C: 2026-08-19 — evidence: status=PASS; kind=runtime; scope=本番プロジェクトでの設置確認; counts=1 (設置先 = MA Menu Group)

not-run:
- C: none (0.2.2-alpha の実物確認は 2026-08-23 に完了)

## Decisions

- C: 2026-08-23 (0.3.0-alpha) — **指定は設置先側の GameObject 参照リストで持つ**。
  理由: APL のアセンブリを参照しない設計でも GameObject 参照なら型非依存 / 全体像が
  設置先側 (プレビューのある場所) に集まる / 公開契約の追加がフィールド 1 本で済む。
  却下: ライブラリ側の別コンポーネント (設定が散らばる・購入プレハブへのコンポーネント
  追加になる・参照の向きが逆でプレビューに載せにくい) / 名前一致の間接指定 (改名で
  黙って壊れる)
- C: 2026-08-23 (0.3.0-alpha) — 混在規則: 指定あり = 選択制 / 指定なし = 受け皿
  (未指定ライブラリを全部受ける・複数なら従来どおり最初のみ + 警告)。
  **受け皿が無い未指定ライブラリは動かさない** (APL 既定位置・情報ログ)。
  暗黙にどこかへ寄せるより、明示 (空の設置先を置く) を促す。
  不正参照 (APL 無し / アバター外) と重複指定は警告して無視 (先勝ち)。
  null 要素だけは編集途中のノイズなので黙って無視
- C: 2026-08-23 (0.3.0-alpha) — 後方互換: フィールド未設定 = 空 = 受け皿 = 従来挙動。
  0.2.x のシリアライズ済みデータはフィールドを持たないため既定値で素通りする

- C: APL 本体へ手を入れない。MA Menu Install Target が効かない経路を埋めるだけにする
- C: 設置先の既定は MA Menu Group。コンポーネントは設置先と同一オブジェクトへ置く
- C: 2026-08-23 — 設置先が複数のときは階層順で最初の 1 つ + 警告 (エラーで止めない。
  どの設置先が採用されたかがログに出れば、ユーザーが自分で直せる)
- C: 2026-08-23 — 動かせないライブラリ (ルート付き / 循環) はスキップ + 警告で、
  残りは動かす (全滅させない)
- C: 2026-08-23 — APL 更新時の追従点検 4 点を `AGENTS.md` に明文化。プラグイン型の
  消失は実装が警告する

## Next

- **1.0.0 を 2026-08-23 にリリース済み** (main@77790f0)。Actions の `Build Release` と
  vpm-listing の `Build Repo Listing` まで実行し、
  https://kie610.github.io/vpm-listing/index.json に 1.0.0 が載っていることを確認。
  正式版 (prerelease ではない) なので、既定の設定の利用者にも見える。
  1.0.0-beta の内容から差分は無い (版番号と CHANGELOG のみ)
- APL 側の更新があったときは AGENTS.md「APL 更新時の追従点検」を通す

## Paths

- C: `Editor/AplMenuTargetPlugin.cs` — 設置先の差し替え (テスト用入口 ApplyTo)
- C: `Runtime/AplMenuTarget.cs` — 利用者が置くコンポーネント
- C: `../../avatar-dev-mini/Assets/Tests/Editor/` — 単体テスト (ダミー型・別リポジトリ)
- C: `../../avatar-dev-mini/Assets/Tests/Integration/Editor/` — APL 実物を通す結合テスト
  (別リポジトリ。APL は avatar-packages/Packages の実体を file: 共有)
- C: `../../avatar-dev` — 実アバター・実機が要る検証用。**headless では回さない**
  (`jp.lilxyzw.editortoolbox` がログを暴走させる。詳細は avatar-dev-mini/AGENTS.md)

```

## 2026-09-13 親による最終検品

- C: `python C:/Users/Kie/.codex/skills/agent-handoff/scripts/validate_handoff.py --root D:/GitHub_WorkSpace/VRC/kie-packages/com.kie.kie-apl-menu-target`: exit 0、44 checks、errors=0。
- C: `git diff --check` はexit 0。管理資料5ファイルを更新。開始時HEAD `bb1d83f063f2e1d2fd65add178a64d24a71ee496` からHEAD変更なし、今回の子コミットは0件。開始時statusは4件。開始時に保存した全Git差分と照合し、管理資料以外の差分は不変。
- C: 管理資料のMarkdownリンク実在とAGENTS上限を確認した。旧引き継ぎがある対象は更新前原文を保全した。
- C: Unity・VRChat・実機は管理資料のみの変更のため今回未実行。文書検査を製品の合格には数えない。push・公開・remote変更は実施していない。
