# Agent handoff v1

updated: 2026-09-13
repo: D:/GitHub_WorkSpace/VRC/kie-packages/com.kie.kie-apl-menu-target (origin = github.com/Kie610/kie-apl-menu-target)
work_branch: main
upstream: origin/main@12ea6daff3f06e72b2c96848a51766ff8af58307 (1.0.0 リリース済み・VPM listing へ配信済み)
base: main@b8406bb（既存の比較基準。live HEAD は main@bb1d83f063f2e1d2fd65add178a64d24a71ee496）
goal: AvatarPoseLibrary のメニューを、コンポーネントを動かさずに好きな場所へ設置する

## State

complete:
- C: 2026-12-141.0.1 で、MA に辿られない入れ物（Menu Group の targetObject / Menu Item の menuSource_otherObjectChildren による転送先あり、有効な Menu Installer までつながらない、EditorOnly の中）の設置先は警告して使わないようにした。APL は生成メニューを Installer なしで入れ物の子に置く（DataConvertPlugin.BuildRuntimeMenu 177-190 行、APL 1.2.44）ため、従来はこれらの設置先でメニューが警告なしに消えていた。kieKoiMenuTarget の独立レビューで同じ判定の穴として見つかった
- C: 0.3.0-alpha（ローカル）。`AplMenuTarget` の `targetLibraries` によるライブラリごとの設置先指定を実装済み。指定した設置先は選択制、空は受け皿（従来挙動）。受け皿が複数なら従来どおり最初のみ + 警告。不正な参照・重複指定は警告、受け皿の無い未指定ライブラリは動かさず情報ログを出す。インスペクタのプレビューは BuildPlan（ビルドと同じ計画関数）を共有して追従する
- C: 0.2.2-alpha（ローカル）。ルート付き APL / 設置先が APL の子孫 / 設置先が複数の 3 件を「壊れず・黙らず」へ。APL プラグイン型の消失検知を追加。EditMode テスト 7 件を avatar-dev-mini へ新設
- C: 0.2.1-alpha 公開済み。既定の設置先を MA Menu Group とし、同一オブジェクトが必須であることを明記した
- C: 設置先が不正であることをインスペクタで知らせる（0.2.0-alpha で追加）

verified:
- C: 2026-12-14 — evidence: status=PASS; kind=unit; command=Unity.exe -batchmode -projectPath avatar-dev-mini -runTests -testPlatform EditMode; environment=Unity 2022.3.22f1 / MA 1.19.5 / NDMF 1.15.3 / APL 1.2.44; scope=avatar-dev-mini の EditMode 全件（新ケース「回帰_辿られない入れ物は警告して動かさない」3 件を含む）; counts=passed=66, failed=0, skipped=0, not-run=0。対照: 追加判定を外すと新 3 件だけが失敗（passed=63, failed=3）
- C: 2026-09-13 — evidence: status=PASS; kind=compile; command=python C:/Users/Kie/.codex/skills/agent-handoff/scripts/validate_handoff.py --root D:/GitHub_WorkSpace/VRC/kie-packages/com.kie.kie-apl-menu-target; environment=Windows PowerShell / Python; scope=handoff v1 schema と AGENTS.md / CLAUDE.md の companion validation; counts=passed=1, failed=0, skipped=0, not-run=0

not-run:
- U: U3 2026-08-23 の修正後のラン全体 14/0 は、原文の counts が現行形式ではないため、passed/failed/skipped/not-run の内訳を確定できない。再検証未実施
- U: U4 2026-08-23 の結合ラン全体 16/0 は、原文の counts が現行形式ではないため、passed/failed/skipped/not-run の内訳を確定できない。再検証未実施
- C: none (0.3.0-alpha の実物確認は 2026-08-23 に完了)
- U: U1 2026-08-23 の 0.3.0-alpha 一括テスト記録は、environment フィールドが原文に無いため、現行 evidence へ移せない。再検証未実施
- U: U2 2026-08-19 の本番プロジェクト設置確認は、environment の具体値が原文に無いため、現行 evidence へ移せない。再検証未実施
- A: Unity Play / Av3Emulator Non Local Clone は文書のみの変更であるため対象外とし、未実行

- U: U5 バックアップ保存先が未指定のため、今回は未実施。親AGENTSの対象表に従い、保存先や外部権限を推測で追加しない。

## Decisions

- C: 2026-08-23（0.3.0-alpha）— 指定は設置先側の GameObject 参照リストで保持する。APL のアセンブリを参照しない設計でも GameObject 参照であれば型非依存となり、全体像が設置先側（プレビューがある場所）に集約され、公開契約の追加がフィールド 1 本で済むためである。ライブラリ側の別コンポーネント（設定が散在する・購入プレハブへのコンポーネント追加になる・参照の向きが逆でプレビューに載せにくい）と名前一致の間接指定（改名で黙って壊れる）は却下
- C: 2026-08-23（0.3.0-alpha）— 混在規則は指定あり = 選択制、指定なし = 受け皿（未指定ライブラリをすべて受け入れる・複数の場合は従来どおり最初のみ + 警告）。受け皿が無い未指定ライブラリは動かさず APL 既定位置・情報ログ。明示（空の設置先を置く）を促す。不正参照（APL 無し / アバター外）と重複指定は警告して無視（先勝ち）。null 要素だけは編集途中のノイズなので、黙って無視
- C: 2026-08-23（0.3.0-alpha）— 後方互換はフィールド未設定 = 空 = 受け皿 = 従来挙動。0.2.x のシリアライズ済みデータはフィールドを持たないため、既定値でそのまま通る
- C: APL 本体には手を加えない。MA Menu Install Target が効かない経路を埋めるだけにする
- C: 設置先の既定は MA Menu Group。コンポーネントは設置先と同じオブジェクトに置く
- C: 2026-08-23 — 設置先が複数ある場合は階層順で最初の 1 つ + 警告（エラーで止めない。どの設置先が採用されたかがログに出れば、ユーザーが自分で修正できる）
- C: 2026-08-23 — 動かせないライブラリ（ルート付き / 循環）はスキップ + 警告とし、それ以外は動かす（全滅させない）
- C: 2026-08-23 — APL 更新時の追従点検 4 点を `AGENTS.md` に明文化した。プラグイン型の消失は実装が警告する

## Next


- 1.0.0 は 2026-08-23 にリリース済み（main@77790f0）。Actions の `Build Release` と vpm-listing の `Build Repo Listing` まで実行し、https://kie610.github.io/vpm-listing/index.json に 1.0.0 が載っていることを確認。正式版（prerelease ではない）なので、既定の設定の利用者にも見える。1.0.0-beta の内容から差分は無い（版番号と CHANGELOG のみ） blocked-by: none
- APL 側で更新があったときは、AGENTS.md の「APL 更新時の追従点検」を通す blocked-by: none
- 現在のコード dirty 4 件を含む作業ツリーを、担当範囲外のため保持する blocked-by: none

## Paths

- C: `Editor/AplMenuTargetPlugin.cs` — 設置先の差し替え（テスト用入口 ApplyTo）
- C: `Runtime/AplMenuTarget.cs` — 利用者が置くコンポーネント
- C: `../../avatar-dev-mini/Assets/Tests/Editor/` — 単体テスト（ダミー型・別リポジトリ）
- C: `../../avatar-dev-mini/Assets/Tests/Integration/Editor/` — APL 実物を介した結合テスト（別リポジトリ。APL は avatar-packages/Packages の実体を file: で共有）
- C: `../../avatar-dev` — 実アバター・実機が必要な検証用。headless では実行しない（`jp.lilxyzw.editortoolbox` がログを暴走させる。詳細は avatar-dev-mini/AGENTS.md）

## Resume protocol

1. `AGENTS.md` の公開契約、APL 更新時の追従点検、検証条件を読む。場面別の検品・worktree・release 手順は `docs/agent-appendix.md` を読む。
2. `git status -sb` と HEAD、upstream、対象テストの live state を確認し、記録との差分を更新する。
3. APL の更新を扱う場合は、AGENTS.md の 4 点を APL ソースと照合し、`avatar-dev-mini` の EditMode と実物を通した結合確認を実行する。文書だけの変更では Unity 検証を実行しない。
4. 規約・公開契約・参照条件は `AGENTS.md`、現在の状態・検証・未解決事項は `HANDOFF.agent.md`、詳細手順と旧状態は `docs/` を、担当境界に応じて更新する。共有状態は証拠を添えて親に返す。完了時は `HANDOFF.agent.md` の `State`（C/A/U と evidence）と `Next`（`blocked-by`）を更新し、`validate_handoff.py --root <repository-root>` と必要な文書検査を再実行する。
