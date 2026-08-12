using UnityEngine;
using VRC.SDKBase;

namespace Kie.AplMenuTarget
{
    /// <summary>
    /// AvatarPoseLibrary のメニューをここへ展開する、という目印。
    /// メニューの入れ物（MA Menu Group、または Children ソースの SubMenu である
    /// MA Menu Item）へ付ける。
    /// </summary>
    [AddComponentMenu("Kie/kieAplMenuTarget")]
    [DisallowMultipleComponent]
    public class AplMenuTarget : MonoBehaviour, IEditorOnly
    {
    }
}
