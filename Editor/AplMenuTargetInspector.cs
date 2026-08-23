// 設置先が条件を満たしていないことと、ビルドで何がどこへ出るかを、ビルド前に見えるようにする。
//
// 判定はプラグイン側 (AplMenuTargetPlugin) のものを共有する。ここで黙っていると、
// ベイクしてコンソールを読むまで設定ミスに気づけない
// (実際に本番で 'Menu/Facial&Posing/AvatarPoseLibrary' へ素の GameObject のまま
//  付けられていて、メニューが動かない状態が放置されていた)。
using System.Collections.Generic;
using System.Linq;
using nadena.dev.modular_avatar.core;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;

namespace Kie.AplMenuTarget.Editor
{
    [CustomEditor(typeof(AplMenuTarget))]
    internal sealed class AplMenuTargetInspector : UnityEditor.Editor
    {
        // ponytail: プレビューは 0.5 秒ごとの再計算で足りる。アバター全体の
        // MonoBehaviour 走査を毎 Repaint 回すと大きいアバターで重くなる。
        // 変更検知が要るようになったら ObjectChangeEvents へ移す
        private const double RefreshInterval = 0.5;
        private double _nextRefresh;
        private string _preview;
        private MessageType _previewType;

        public override void OnInspectorGUI()
        {
            var self = (AplMenuTarget)target;
            var go = self.gameObject;

            if (!AplMenuTargetPlugin.IsMenuContainer(go))
            {
                DrawNotAContainer(go);
                return;
            }

            if (go.GetComponent<ModularAvatarMenuGroup>() != null
                && go.GetComponent<ModularAvatarMenuItem>() != null)
            {
                EditorGUILayout.HelpBox(
                    "MA Menu Group と MA Menu Item が両方付いています。\n" +
                    "Modular Avatar 側で競合するので、どちらか片方にしてください。",
                    MessageType.Warning);
                return;
            }

            if (EditorApplication.timeSinceStartup >= _nextRefresh)
            {
                _nextRefresh = EditorApplication.timeSinceStartup + RefreshInterval;
                _preview = BuildPreview(self, out _previewType);
            }

            EditorGUILayout.HelpBox(_preview ?? "", _previewType);
        }

        /// ビルドしたら何がここへ出るかを、プラグインと同じ規則で先に見せる。
        private static string BuildPreview(AplMenuTarget self, out MessageType type)
        {
            type = MessageType.Info;

            var avatar = self.GetComponentInParent<VRCAvatarDescriptor>();
            if (avatar == null)
            {
                type = MessageType.Warning;
                return "アバター (VRC Avatar Descriptor) の中に置かれていません。\n" +
                       "このままではビルドで何も起きません。";
            }

            var root = avatar.gameObject;
            var targets = root.GetComponentsInChildren<AplMenuTarget>(true);
            if (targets.Length > 1 && targets[0] != self)
            {
                // 複数ある場合に効くのは階層順で最初の 1 つだけ (ビルド時の挙動と同じ)
                type = MessageType.Warning;
                return $"このアバターには kieAplMenuTarget が {targets.Length} 個あります。\n" +
                       $"効くのは階層順で最初の '{AplMenuTargetPlugin.PathOf(targets[0].transform, root.transform)}' " +
                       "だけで、これは無視されます。";
            }

            var libs = AplMenuTargetPlugin.FindLibraries(root);
            if (libs.Count == 0)
            {
                type = MessageType.Warning;
                return "このアバターに AvatarPoseLibrary がありません。\n" +
                       "APL のコンポーネントを置くと、そのメニューがここへ出ます。";
            }

            var moving = new List<string>();
            var skipped = new List<string>();
            foreach (var lib in libs)
            {
                var reason = AplMenuTargetPlugin.SkipReason(lib, self.transform, root.transform);
                if (reason == null) moving.Add(AplMenuTargetPlugin.PathOf(lib, root.transform));
                else skipped.Add($"{AplMenuTargetPlugin.PathOf(lib, root.transform)} — {reason}");
            }

            var text = "";
            if (moving.Count > 0)
                text += $"ビルドすると、次の AvatarPoseLibrary {moving.Count} 件のメニューがここへ出ます:\n"
                        + string.Join("\n", moving.Select(m => "・" + m));
            if (skipped.Count > 0)
            {
                type = MessageType.Warning;
                if (text.Length > 0) text += "\n\n";
                text += $"ここへ出ないもの {skipped.Count} 件:\n"
                        + string.Join("\n", skipped.Select(m => "・" + m));
            }

            if (targets.Length > 1)
            {
                type = MessageType.Warning;
                text += $"\n\nなお kieAplMenuTarget がこのアバターに {targets.Length} 個あります。" +
                        "効くのはこれ (階層順で最初) だけで、残りは無視されます。";
            }

            return text;
        }

        private static void DrawNotAContainer(GameObject go)
        {
            EditorGUILayout.HelpBox(
                "このオブジェクトはメニューの入れ物ではないため、メニューは移動しません。\n\n" +
                "MA Menu Group を付けるか、MA Menu Item を付けて\n" +
                "Type を SubMenu、Menu Source を Children にしてください。",
                MessageType.Error);

            EditorGUILayout.Space();

            // APL はメニュー名欄(スラッシュ区切り)で自分の階層を作るので、ここで段を
            // 足すと二重になる。既定は段を増やさない Menu Group。
            if (GUILayout.Button("MA Menu Group を追加する（推奨・段を増やさない）"))
            {
                Undo.AddComponent<ModularAvatarMenuGroup>(go);
            }

            if (GUILayout.Button("MA Menu Item を追加して SubMenu(子オブジェクト) にする"))
            {
                var item = Undo.AddComponent<ModularAvatarMenuItem>(go);
                item.Control = new VRCExpressionsMenu.Control
                {
                    type = VRCExpressionsMenu.Control.ControlType.SubMenu,
                    name = go.name,
                };
                item.MenuSource = SubmenuSource.Children;
                EditorUtility.SetDirty(item);
            }

            EditorGUILayout.HelpBox(
                "APL はメニュー名欄（スラッシュ区切り）で自分の階層を作ります。\n" +
                "Menu Item はさらに 1 段増やすので、APL 側にも同名の階層があると\n" +
                "二重になります。通常は Menu Group を選んでください。",
                MessageType.None);
        }
    }
}
