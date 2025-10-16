using Eql.Advanced.UI;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI
{
    public sealed class CheckboxGroupItem: BaseItem
    {
        [field: SerializeField] public EqlDynamicToggleGroup Group { get; private set; }
    }
}