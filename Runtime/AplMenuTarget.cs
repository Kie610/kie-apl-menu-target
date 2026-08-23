using System.Collections.Generic;
using UnityEngine;
using VRC.SDKBase;

namespace Kie.AplMenuTarget
{
    /// <summary>
    /// AvatarPoseLibrary のメニューをここへ展開する、という目印。
    /// メニューの入れ物（MA Menu Group、または Children ソースの SubMenu である
    /// MA Menu Item）へ付ける。
    ///
    /// <see cref="targetLibraries"/> が空なら「どこにも指定されていない全ライブラリの
    /// 受け皿」(従来挙動)。指定すると選択制になり、指定したライブラリだけが来る。
    /// </summary>
    [AddComponentMenu("Kie/kieAplMenuTarget")]
    [DisallowMultipleComponent]
    public class AplMenuTarget : MonoBehaviour, IEditorOnly
    {
        [Tooltip("ここへ出す AvatarPoseLibrary を限定する。" +
                 "空のままなら、どこにも指定されていないすべてのライブラリがここへ出る (従来どおり)。" +
                 "指定するときは AvatarPoseLibrary が付いたオブジェクトを入れる。")]
        public List<GameObject> targetLibraries = new List<GameObject>();
    }
}
