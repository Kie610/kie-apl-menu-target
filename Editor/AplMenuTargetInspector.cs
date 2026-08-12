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
            if (GUILayout.Button("MA Menu Item を追加して SubMenu(Children) にする"))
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

            if (GUILayout.Button("MA Menu Group を追加する"))
            {
                Undo.AddComponent<ModularAvatarMenuGroup>(go);
            }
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
