using TMPro;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI
{
    public sealed class InputFieldItem: BaseItem
    {
        [field: SerializeField] public TMP_InputField InputField { get; private set; }
    }
}