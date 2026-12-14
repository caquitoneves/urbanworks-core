using UnityEngine;

namespace Urbanworks.Client
{
    // Companheiro do UIDocument. No editor, o live reload do UI Toolkit (disparado,
    // por exemplo, pelo Undo do editor) recria a árvore a partir do UXML e reativa
    // os MonoBehaviours do mesmo objeto. Ao reativar, o HUD é montado de novo.
    [DisallowMultipleComponent]
    internal sealed class HudCompanion : MonoBehaviour
    {
        internal SketchView Owner;
        private void OnEnable()=>Owner?.BindHud();
    }
}
