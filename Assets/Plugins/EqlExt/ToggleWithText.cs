using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Eql.Advanced.UI
{
    [SerializeField]
    public sealed class ToggleWithText: MonoBehaviour
    {
        [field: SerializeField] public TextMeshProUGUI Text {get; private set;}
        [field: SerializeField] public Toggle Toggle {get; private set;}
    }
}