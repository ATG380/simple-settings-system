using TMPro;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI
{
    public sealed class DropdonwItem: BaseItem
    {
        [field: SerializeField] public TMP_Dropdown Dropdown { get; private set; }
    }
}