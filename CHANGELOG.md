# Changelog

このファイルの書式は [Keep a Changelog](https://keepachangelog.com/ja/1.1.0/) に従う。

## [0.1.0-alpha]

初回リリース。

### Added

- `kieAplMenuTarget` コンポーネント。付けた場所へ AvatarPoseLibrary のメニューを
  展開する。`Avatar Pose Library` コンポーネントの置き場所とメニュー位置を切り離す。
- 付け先がメニューの入れ物（MA Menu Group / 子オブジェクトソースの SubMenu Menu Item）
  でない場合は警告を出して何もしない。

### Known limitations

- アバターにつき 1 つだけ。複数の `Avatar Pose Library` があっても全部同じ場所へ入る。
- APL 側の「Target」機能とは併用しない。
