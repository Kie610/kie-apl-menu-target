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
            if (root.GetComponentsInChildren<AplMenuTarget>(true).Length == 0) return;

            var plan = BuildPlan(root);
            foreach (var w in plan.Warnings) Debug.LogWarning($"[kieAplMenuTarget] {w}");
            if (plan.Targets.Count == 0) return;

            if (plan.Libraries.Count == 0)
            {
                Debug.LogWarning("[kieAplMenuTarget] AvatarPoseLibrary が見つかりません。何もしません。");
                return;
            }

            foreach (var n in plan.Notes) Debug.Log($"[kieAplMenuTarget] {n}");

            // APL のプラグイン型が見つからない場合、BeforePlugin の順序保証が空振りしている
            // (APL がプラグインをリネームした等)。移動自体は害が無いので行うが、
            // 効かない可能性を黙らせない
            if (!IsAplPluginTypePresent())
                Debug.LogWarning(
                    "[kieAplMenuTarget] APL のプラグイン型が見つかりません。APL の版が想定と" +
                    "違う可能性があり、実行順の保証が効いていません。メニューが指定先に出ない" +
                    "場合は kieAplMenuTarget の更新を確認してください。");

            var moved = new Dictionary<AplMenuTarget, int>();
            foreach (var lib in plan.Libraries)
            {
                if (!plan.Assignment.TryGetValue(lib, out var target)) continue;
                var skip = SkipReason(lib, target.transform, root.transform);
                if (skip != null)
                {
                    Debug.LogWarning($"[kieAplMenuTarget] {skip}");
                    continue;
                }
                lib.SetParent(target.transform, false);
                moved[target] = moved.TryGetValue(target, out var n) ? n + 1 : 1;
            }

            foreach (var t in plan.Targets)
                if (moved.TryGetValue(t, out var n))
                    Debug.Log($"[kieAplMenuTarget] AvatarPoseLibrary {n} 件を " +
                              $"'{PathOf(t.transform, root.transform)}' の下へ移しました");
        }

        /// <summary>
        /// 割り当て計画。ビルド (ApplyTo) とインスペクタのプレビューが同じ規則を共有する。
        ///
        /// 規則 (0.3.0-alpha):
        /// - `targetLibraries` を指定した設置先は**選択制** — 指定したライブラリだけが来る
        /// - 指定なしの設置先は**受け皿** — どこにも指定されていないライブラリが全部来る (従来挙動)
        /// - 受け皿が複数なら階層順で最初だけが効く (従来の複数警告の継承)
        /// - どこにも指定されず受け皿も無いライブラリは動かさない (APL の既定位置。Notes で知らせる)
        /// </summary>
        internal sealed class Plan
        {
            public readonly List<AplMenuTarget> Targets = new List<AplMenuTarget>();
            public readonly List<AplMenuTarget> Fallbacks = new List<AplMenuTarget>();
            public AplMenuTarget ActiveFallback;
            public List<Transform> Libraries = new List<Transform>();
            public readonly Dictionary<Transform, AplMenuTarget> Assignment =
                new Dictionary<Transform, AplMenuTarget>();
            public readonly List<Transform> Unplaced = new List<Transform>();
            public readonly List<string> Warnings = new List<string>();
            public readonly List<string> Notes = new List<string>();
        }

        internal static Plan BuildPlan(GameObject root)
        {
            var plan = new Plan();
            foreach (var t in root.GetComponentsInChildren<AplMenuTarget>(true))
            {
                if (!IsMenuContainer(t.gameObject))
                    plan.Warnings.Add(
                        $"'{PathOf(t.transform, root.transform)}' はメニューの入れ物ではありません。" +
                        "MA Menu Group か、Children ソースの SubMenu である MA Menu Item へ" +
                        "付けてください。この設置先は使いません。");
                // APL は生成メニューを Installer なしで入れ物の子に置くので、MA に辿られない入れ物ではメニューが消える
                else if (UnreachableReason(t.transform, root.transform) is string why)
                    plan.Warnings.Add($"'{PathOf(t.transform, root.transform)}' は{why}" +
                                      "APL のメニューが消えるため、この設置先は使いません。");
                else plan.Targets.Add(t);
            }
            if (plan.Targets.Count == 0) return plan;

            plan.Libraries = FindLibraries(root);

            // 指定 (選択制) の解決。設置先の階層順に先勝ち
            foreach (var t in plan.Targets)
            {
                if (!HasSelection(t)) { plan.Fallbacks.Add(t); continue; }
                foreach (var go in t.targetLibraries)
                {
                    if (go == null) continue;   // リストの穴は編集途中のノイズなので黙って無視
                    var tr = go.transform;
                    if (!plan.Libraries.Contains(tr))
                    {
                        plan.Warnings.Add(
                            $"'{PathOf(t.transform, root.transform)}' の指定 '{go.name}' に" +
                            " AvatarPoseLibrary がありません (コンポーネントが無いか、この" +
                            "アバターの外)。この指定は無視します。");
                        continue;
                    }
                    if (plan.Assignment.TryGetValue(tr, out var prev))
                    {
                        plan.Warnings.Add(
                            $"'{PathOf(tr, root.transform)}' が複数の設置先から指定されています。" +
                            $"階層順で最初の '{PathOf(prev.transform, root.transform)}' を使い、" +
                            $"'{PathOf(t.transform, root.transform)}' 側の指定は無視します。");
                        continue;
                    }
                    plan.Assignment[tr] = t;
                }
            }

            // 受け皿 (指定なし) は従来どおり最初の 1 つだけが効く
            if (plan.Fallbacks.Count > 1)
                plan.Warnings.Add(
                    $"指定なしの kieAplMenuTarget (受け皿) が複数あります ({plan.Fallbacks.Count} 個)。" +
                    $"階層順で最初の '{PathOf(plan.Fallbacks[0].transform, root.transform)}' を使い、" +
                    "残りは無視します: " +
                    string.Join(", ", plan.Fallbacks.Skip(1)
                        .Select(t => $"'{PathOf(t.transform, root.transform)}'")));
            plan.ActiveFallback = plan.Fallbacks.FirstOrDefault();

            foreach (var lib in plan.Libraries)
            {
                if (plan.Assignment.ContainsKey(lib)) continue;
                if (plan.ActiveFallback != null) plan.Assignment[lib] = plan.ActiveFallback;
                else plan.Unplaced.Add(lib);
            }
            if (plan.Unplaced.Count > 0)
                plan.Notes.Add(
                    $"どの設置先にも指定されていない AvatarPoseLibrary が {plan.Unplaced.Count} 件あり、" +
                    "指定なしの受け皿も無いため、APL の既定位置で展開されます: " +
                    string.Join(", ", plan.Unplaced.Select(l => $"'{PathOf(l, root.transform)}'")));

            return plan;
        }

        /// この設置先が選択制 (対象ライブラリを指定している) か
        internal static bool HasSelection(AplMenuTarget t) =>
            t.targetLibraries != null && t.targetLibraries.Any(x => x != null);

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

        /// 入れ物が MA のメニュー走査で辿られない理由。辿られるなら null。
        internal static string UnreachableReason(Transform container, Transform root)
        {
            for (var x = container; x != null && x != root; x = x.parent)
                if (x.CompareTag("EditorOnly"))
                    return "EditorOnly の中にあり、ビルド時に消えます。";
            if (Redirected(container.gameObject))
                return "転送先 (別のオブジェクトの子を並べる設定) があり、自分の子はメニューに使われません。";
            // shortcut: 他の Install Target 経由でつながる入れ物は見ない (使わないと判定され、APL の既定位置に出るだけ)
            for (var t = container; t != null; t = t.parent)
            {
                var installer = t.GetComponent<ModularAvatarMenuInstaller>();
                if (installer != null && installer.enabled) return null;
                var parent = t.parent;
                if (parent == null || !IsMenuContainer(parent.gameObject) || Redirected(parent.gameObject)) break;
            }
            return "メニューにつながっていません (有効な MA Menu Installer まで入れ物がつながっていない)。";
        }

        /// 自分の子ではなく、別のオブジェクトの子を並べる入れ物か。
        /// Menu Item の転送先は MA の版によって無いので、プロパティ名で読む。
        internal static bool Redirected(GameObject go)
        {
            var group = go.GetComponent<ModularAvatarMenuGroup>();
            if (group != null) return group.targetObject != null && group.targetObject != go;
            var item = go.GetComponent<ModularAvatarMenuItem>();
            if (item == null) return false;
            var other = new UnityEditor.SerializedObject(item).FindProperty("menuSource_otherObjectChildren")?.objectReferenceValue;
            return other != null && other != go;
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
