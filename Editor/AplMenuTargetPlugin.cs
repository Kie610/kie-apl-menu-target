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

        private static void Apply(BuildContext ctx) => ApplyTo(ctx.AvatarRootObject);

        /// 本体。BuildContext を切り離してあるのは EditMode テストから呼ぶため
        /// (InternalsVisibleTo: kieAplMenuTargetTests)。
        internal static void ApplyTo(GameObject root)
        {
            var targets = root.GetComponentsInChildren<AplMenuTarget>(true);
            if (targets.Length == 0) return;
            if (targets.Length > 1)
            {
                // 黙って 2 個目以降を無視しない。どれが効いたかを必ず言う
                Debug.LogWarning(
                    $"[kieAplMenuTarget] kieAplMenuTarget が複数あります ({targets.Length} 個)。" +
                    $"階層順で最初の '{PathOf(targets[0].transform, root.transform)}' を使い、残りは無視します: " +
                    string.Join(", ", targets.Skip(1).Select(t => $"'{PathOf(t.transform, root.transform)}'")));
            }
            var target = targets[0];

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

            // APL のプラグイン型が見つからない場合、BeforePlugin の順序保証が空振りしている
            // (APL がプラグインをリネームした等)。移動自体は害が無いので行うが、
            // 効かない可能性を黙らせない
            if (!IsAplPluginTypePresent())
                Debug.LogWarning(
                    "[kieAplMenuTarget] APL のプラグイン型が見つかりません。APL の版が想定と" +
                    "違う可能性があり、実行順の保証が効いていません。メニューが指定先に出ない" +
                    "場合は kieAplMenuTarget の更新を確認してください。");

            int moved = 0;
            foreach (var lib in libs)
            {
                var skip = SkipReason(lib, target.transform, root.transform);
                if (skip != null)
                {
                    Debug.LogWarning($"[kieAplMenuTarget] {skip}");
                    continue;
                }
                lib.SetParent(target.transform, false);
                moved++;
            }

            if (moved > 0)
                Debug.Log($"[kieAplMenuTarget] AvatarPoseLibrary {moved} 件を " +
                          $"'{PathOf(target.transform, root.transform)}' の下へ移しました");
        }

        /// このライブラリを設置先へ移せない理由。移せるなら null。
        /// ビルド時の警告とインスペクタのプレビューで同じ規則を使うためにここへ置く。
        internal static string SkipReason(Transform lib, Transform target, Transform root)
        {
            // アバタールートは自分の子孫の下へ入れられない (循環)
            if (lib == root)
                return "AvatarPoseLibrary がアバターのルートに付いています。" +
                       "ルートは動かせないため、このライブラリは APL の既定位置で展開されます。" +
                       "位置を指定したい場合はライブラリを子オブジェクトへ移してください。";

            // 設置先がライブラリの子孫 = 親子を入れ替えると循環する
            if (target.IsChildOf(lib))
                return $"設置先 '{PathOf(target, root)}' が AvatarPoseLibrary '{PathOf(lib, root)}' の" +
                       "子孫にあります。循環になるため動かしません。設置先をライブラリの外へ" +
                       "置いてください。";

            return null;
        }

        /// BeforePlugin の相手 (APL のプラグイン型) が実際に存在するか。
        /// NDMF は相手が居ない BeforePlugin を黙って無視するため、こちらで検知する
        private static bool IsAplPluginTypePresent()
        {
            return System.AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a =>
                {
                    try { return a.GetTypes(); }
                    catch { return System.Type.EmptyTypes; }
                })
                .Any(t => t.FullName == AplPlugin);
        }

        /// APL が親を見て判定する条件と同じもの (DataConvertPlugin.IsItemRoot)。
        internal static bool IsMenuContainer(GameObject go)
        {
            if (go.GetComponent<ModularAvatarMenuGroup>() != null) return true;

            var item = go.GetComponent<ModularAvatarMenuItem>();
            return item != null
                   && item.Control != null
                   && item.Control.type == VRCExpressionsMenu.Control.ControlType.SubMenu
                   && item.MenuSource == SubmenuSource.Children;
        }

        internal static List<Transform> FindLibraries(GameObject root)
        {
            return root.GetComponentsInChildren<MonoBehaviour>(true)
                .Where(m => m != null && m.GetType().FullName == AplComponent)
                .Select(m => m.transform)
                .Distinct()
                .ToList();
        }

        internal static string PathOf(Transform t, Transform root)
        {
            var parts = new List<string>();
            while (t != null && t != root) { parts.Insert(0, t.name); t = t.parent; }
            return string.Join("/", parts);
        }
    }
}
