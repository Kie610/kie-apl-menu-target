# Agent handoff v1

updated: 2026-08-19
repo: D:/GitHub_WorkSpace/VRC/Packages/com.kie.kie-apl-menu-target (origin = github.com/Kie610/kie-apl-menu-target)
work_branch: main
upstream: origin/main (同期済み)
base: main@c780163
goal: AvatarPoseLibrary のメニューを、コンポーネントを動かさずに好きな場所へ設置する

## State

complete:
- C: 0.2.1-alpha 公開済み。既定の設置先を MA Menu Group にし、同一オブジェクト必須を明記した回
- C: 設置先が不正なことをインスペクタで知らせる (0.2.0-alpha)

verified:
- C: 2026-08-19 — evidence: status=PASS; kind=runtime; scope=本番プロジェクトでの設置確認; counts=1 (設置先 = MA Menu Group)

not-run:
- C: none

## Decisions

- C: APL 本体へ手を入れない。MA Menu Install Target が効かない経路を埋めるだけにする
- C: 設置先の既定は MA Menu Group。コンポーネントは設置先と同一オブジェクトへ置く

## Next

- 追加の作業予定なし。APL 側の更新があったときに追従を確認する

## Paths

- C: `Editor/AplMenuTargetPlugin.cs` — 設置先の差し替え
- C: `Runtime/AplMenuTarget.cs` — 利用者が置くコンポーネント
- C: `../../DevProject` — Unity 検証プロジェクト
