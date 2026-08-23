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

            // 対象ライブラリの指定 (空 = 受け皿 = 従来挙動)
            serializedObject.Update();
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(nameof(AplMenuTarget.targetLibraries)), true);
            bool changed = EditorGUI.EndChangeCheck();
            serializedObject.ApplyModifiedProperties();
            if (changed) _nextRefresh = 0;   // 指定を変えた瞬間にプレビューを追随させる

            if (EditorApplication.timeSinceStartup >= _nextRefresh)
            {
                _nextRefresh = EditorApplication.timeSinceStartup + RefreshInterval;
                _preview = BuildPreview(self, out _previewType);
            }

            EditorGUILayout.HelpBox(_preview ?? "", _previewType);
        }

        /// ビルドしたら何がここへ出るかを、プラグインと同じ規則 (BuildPlan) で先に見せる。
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
            var plan = AplMenuTargetPlugin.BuildPlan(root);

            if (plan.Libraries.Count == 0)
            {
                type = MessageType.Warning;
                return "このアバターに AvatarPoseLibrary がありません。\n" +
                       "APL のコンポーネントを置くと、そのメニューがここへ出ます。";
            }

            bool selection = AplMenuTargetPlugin.HasSelection(self);

            // 受け皿が複数で、これは効かない側 (ビルド時の警告と同じ規則)
            if (!selection && plan.Fallbacks.Count > 1 && plan.ActiveFallback != self)
            {
                type = MessageType.Warning;
                return $"指定なしの kieAplMenuTarget (受け皿) がこのアバターに {plan.Fallbacks.Count} 個あります。\n" +
                       "受け皿として効くのは階層順で最初の " +
                       $"'{AplMenuTargetPlugin.PathOf(plan.ActiveFallback.transform, root.transform)}' だけで、" +
                       "これは無視されます。\n" +
                       "この設置先を使いたい場合は、対象ライブラリをリストで指定してください。";
            }

            var moving = new List<string>();
            var skipped = new List<string>();
            foreach (var lib in plan.Libraries)
            {
                if (!plan.Assignment.TryGetValue(lib, out var assigned) || assigned != self) continue;
                var reason = AplMenuTargetPlugin.SkipReason(lib, self.transform, root.transform);
                if (reason == null) moving.Add(AplMenuTargetPlugin.PathOf(lib, root.transform));
                else skipped.Add($"{AplMenuTargetPlugin.PathOf(lib, root.transform)} — {reason}");
            }

            var text = selection
                ? "この設置先は選択制です (指定したライブラリだけが来ます)。\n\n"
                : "";
            if (moving.Count > 0)
                text += $"ビルドすると、次の AvatarPoseLibrary {moving.Count} 件のメニューがここへ出ます:\n"
                        + string.Join("\n", moving.Select(m => "・" + m));
            else
                text += "ここへ出るライブラリはありません。";
            if (skipped.Count > 0)
            {
                type = MessageType.Warning;
                text += $"\n\nここへ出ないもの {skipped.Count} 件:\n"
                        + string.Join("\n", skipped.Select(m => "・" + m));
            }

            // 指定の不備 (不正参照・重複) はビルド時の警告と同じ文面をそのまま見せる
            var myWarnings = plan.Warnings
                .Where(w => w.Contains($"'{AplMenuTargetPlugin.PathOf(self.transform, root.transform)}'"))
                .ToList();
            if (myWarnings.Count > 0)
            {
                type = MessageType.Warning;
                text += "\n\n" + string.Join("\n", myWarnings.Select(w => "⚠ " + w));
            }

            int elsewhere = plan.Libraries.Count(l =>
                plan.Assignment.TryGetValue(l, out var t) && t != self);
            if (elsewhere > 0)
                text += $"\n\n他の設置先へ出るもの: {elsewhere} 件";
            if (plan.Unplaced.Count > 0)
                text += $"\n\nどの設置先にも出ないもの (APL の既定位置へ): {plan.Unplaced.Count} 件";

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
