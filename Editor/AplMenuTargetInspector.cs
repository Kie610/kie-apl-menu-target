// 設置先が条件を満たしていないことを、ビルド前に見えるようにする。
//
// 条件はプラグイン側の IsMenuContainer と同じ。ここで黙っていると、
// ベイクしてコンソールを読むまで設定ミスに気づけない
// (実際に本番で 'Menu/Facial&Posing/AvatarPoseLibrary' へ素の GameObject のまま
//  付けられていて、メニューが動かない状態が放置されていた)。
using nadena.dev.modular_avatar.core;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.ScriptableObjects;

namespace Kie.AplMenuTarget.Editor
{
    [CustomEditor(typeof(AplMenuTarget))]
    internal sealed class AplMenuTargetInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            var go = ((AplMenuTarget)target).gameObject;

            if (IsMenuContainer(go))
            {
                if (go.GetComponent<ModularAvatarMenuGroup>() != null
                    && go.GetComponent<ModularAvatarMenuItem>() != null)
                {
                    EditorGUILayout.HelpBox(
                        "MA Menu Group と MA Menu Item が両方付いています。\n" +
                        "Modular Avatar 側で競合するので、どちらか片方にしてください。",
                        MessageType.Warning);
                    return;
                }

                EditorGUILayout.HelpBox(
                    "AvatarPoseLibrary のメニューをここへ設置します。",
                    MessageType.Info);
                return;
            }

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

        /// AplMenuTargetPlugin.IsMenuContainer と同じ条件。
        private static bool IsMenuContainer(GameObject go)
        {
            if (go.GetComponent<ModularAvatarMenuGroup>() != null) return true;

            var item = go.GetComponent<ModularAvatarMenuItem>();
            return item != null
                   && item.Control != null
                   && item.Control.type == VRCExpressionsMenu.Control.ControlType.SubMenu
                   && item.MenuSource == SubmenuSource.Children;
        }
    }
}
