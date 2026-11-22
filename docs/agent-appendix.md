# Agent appendix

## 文書更新

- 規約・公開契約・参照条件は AGENTS.md を更新する。
- 現在の状態・判断・検証・未解決事項は HANDOFF.agent.md を更新する。
- 詳細な手順と旧状態は docs/ を更新する。原文を置換する場合は Obsidian Vault の `記録/kieAplMenuTarget/引き継ぎ履歴/` に保存し、procedure を追記する。
- 共有状態は親セッションに変更パス、証拠、未実行、未解決を返し、親の検品後に統合する。

## 検品

- python C:/Users/Kie/.codex/skills/agent-handoff/scripts/validate_handoff.py --root <repository-root>、git diff --check、AGENTS の行数・LF 正規化後 UTF-8 bytes、リンク実在を実行する。skip と未実行は PASS にしない。
- Unity の実装変更時だけ、../../avatar-dev-mini の EditMode と Non Local Clone 条件を適用する。文書のみの変更では Unity を実行せず、未実行の理由を handoff に残す。

## Git・リリース

- live の branch、HEAD、upstream ref、worktree を確認する。既存の dirty な変更を上書き・削除しない。
- commit は担当範囲の管理資料だけに限り、push、release、公開、remote の変更は明示的な承認なしには行わない。
- 並行作業では専用の worktree/branch を使い、親が統合と統合後の検証を行う。
