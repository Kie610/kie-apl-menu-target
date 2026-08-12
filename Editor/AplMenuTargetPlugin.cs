// AvatarPoseLibrary(HhotateA)が生成するメニューの設置先を変えるプラグイン。
//
// == なぜ MA Menu Install Target が効かないか ==
// APL は ModularAvatarMenuInstaller を「ビルド中に」AddComponent する
// (DataConvertPlugin.BuildRuntimeMenu)。MA Menu Install Target は既存の
// Installer を参照する方式なので、編集時には参照先が存在しない。
// さらに APL は生成ツリー内の Installer を無条件でアバタールートへ移動するため、
// 階層で位置を指定しても捨てられる。
//
// == なぜ出力ではなく入力を動かすか ==
// APL には元から位置指定の経路がある。AvatarPoseLibrary コンポーネントの「親」が
// MA Menu Group か Children ソースの SubMenu Menu Item なら、生成メニューを
// その親の中へ(コンポーネントの次の兄弟として)置く。
// こちらはその条件を満たすようコンポーネントを付け替えるだけ。生成物の形に
// 依存しないので、APL がメニューの作り方を変えても壊れにくい。
using System.Collections.Generic;
using System.Linq;
using nadena.dev.modular_avatar.core;
using nadena.dev.ndmf;
using UnityEngine;
using VRC.SDK3.Avatars.ScriptableObjects;

[assembly: ExportsPlugin(typeof(Kie.AplMenuTarget.AplMenuTargetPlugin))]

namespace Kie.AplMenuTarget
{
    public class AplMenuTargetPlugin : Plugin<AplMenuTargetPlugin>
    {
        public override string QualifiedName => "com.kie.kie-apl-menu-target";
        public override string DisplayName => "kieAplMenuTarget";

        /// APL は QualifiedName を上書きしていないので、NDMF 既定の型 FullName になる。
        private const string AplPlugin = "com.hhotatea.avatar_pose_library.editor.DataConvertPlugin";

        /// APL のアセンブリは参照しない(未導入の環境でもコンパイルできるように)。
        private const string AplComponent = "com.hhotatea.avatar_pose_library.component.AvatarPoseLibrary";

        protected override void Configure()
        {
            InPhase(BuildPhase.Generating)
                .BeforePlugin(AplPlugin)
                .Run("Relocate AvatarPoseLibrary menu", Apply);
        }

        private static void Apply(BuildContext ctx)
        {
            var root = ctx.AvatarRootObject;
            var target = root.GetComponentInChildren<AplMenuTarget>(true);
            if (target == null) return;

            if (!IsMenuContainer(target.gameObject))
            {
                Debug.LogWarning(
                    $"[kieAplMenuTarget] '{PathOf(target.transform, root.transform)}' はメニューの入れ物では" +
                    "ありません。MA Menu Group か、Children ソースの SubMenu である MA Menu Item へ" +
                    "付けてください。メニューは移動しません。");
                return;
            }

            var libs = FindLibraries(root);
            if (libs.Count == 0)
            {
                Debug.LogWarning("[kieAplMenuTarget] AvatarPoseLibrary が見つかりません。何もしません。");
                return;
            }

            foreach (var lib in libs) lib.SetParent(target.transform, false);

            Debug.Log($"[kieAplMenuTarget] AvatarPoseLibrary {libs.Count} 件を " +
                      $"'{PathOf(target.transform, root.transform)}' の下へ移しました");
        }

        /// APL が親を見て判定する条件と同じもの (DataConvertPlugin.IsItemRoot)。
        private static bool IsMenuContainer(GameObject go)
        {
            if (go.GetComponent<ModularAvatarMenuGroup>() != null) return true;

            var item = go.GetComponent<ModularAvatarMenuItem>();
            return item != null
                   && item.Control != null
                   && item.Control.type == VRCExpressionsMenu.Control.ControlType.SubMenu
                   && item.MenuSource == SubmenuSource.Children;
        }

        private static List<Transform> FindLibraries(GameObject root)
        {
            return root.GetComponentsInChildren<MonoBehaviour>(true)
                .Where(m => m != null && m.GetType().FullName == AplComponent)
                .Select(m => m.transform)
                .Distinct()
                .ToList();
        }

        private static string PathOf(Transform t, Transform root)
        {
            var parts = new List<string>();
            while (t != null && t != root) { parts.Insert(0, t.name); t = t.parent; }
            return string.Join("/", parts);
        }
    }
}
