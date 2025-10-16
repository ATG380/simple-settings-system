using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Eql.Domain.Common.Settings.UI
{
    public sealed class ButtonItem: BaseItem
    {
        [field: SerializeField] public Button Button { get; private set; }
        [field: SerializeField] public TextMeshProUGUI ButtonText { get; private set; }
    }
}