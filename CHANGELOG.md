# Changelog

このファイルの書式は [Keep a Changelog](https://keepachangelog.com/ja/1.1.0/) に従う。

## [0.2.2-alpha]

エッジケースで壊れない・黙らないようにする回。ふだんの使い方 (設置先 1 つ・
ライブラリが子オブジェクト) の挙動は変わらない。

### Fixed

- **AvatarPoseLibrary がアバターのルートに付いていると、ビルド中にエラーが出ていた**
  (ルートを自分の子孫の下へ入れようとして循環)。動かさず、理由を警告で出すようにした
  (そのライブラリは APL の既定位置で展開される)
- **設置先がライブラリの子孫にある場合も同じ循環エラーが出ていた。** 動かさず警告する
- **kieAplMenuTarget が複数あると、2 個目以降が黙って無視されていた。** 階層順で最初の
  1 つを使うのは変わらないが、どれを使いどれを無視したかを警告で出すようにした

### Added

- **APL のプラグイン型が見つからないときに警告を出すようにした。** APL の更新で
  プラグイン名が変わると実行順の保証が黙って外れるため、気づけるようにした
- EditMode の単体テスト 7 件 (DevProjectMini 側・APL 実物なしのダミー型で分岐を検証)

## [0.2.1-alpha]

### Changed

- **既定の入れ物を MA Menu Group にした。** APL はメニュー名欄（スラッシュ区切り）で
  自分の階層を作るため、Menu Item でさらに 1 段足すと二重になる
  （実測: `Facial&Posing > AvatarPoseLibrary > AvatarPoseLibrary > 7カテゴリ`）。
  インスペクタのボタン順を入れ替え、理由を添えた。
- MA Menu Group と MA Menu Item が両方付いている場合に警告するようにした。

### Docs

- `kieAplMenuTarget` は入れ物と**同じ GameObject** に置くことを README に明記。
  子オブジェクトへ置いても効かない（判定はコンポーネント自身のオブジェクトしか見ない）。

## [0.2.0-alpha]

### Added

- **付け先が条件を満たしていないことをインスペクタで知らせるようにした。**
  これまで警告はビルドログにしか出ず、ベイクしてコンソールを読むまで
  設定ミスに気づけなかった。実際に本番のアバターで、素の GameObject へ
  付けたままメニューが動かない状態が放置されていた。
- インスペクタから **MA Menu Item (SubMenu / Children)** または
  **MA Menu Group** をその場で追加できるボタンを追加。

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
