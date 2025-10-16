using UnityEngine;
using UnityEngine.UI;

namespace Eql.Domain.Common.Settings.UI
{
    public sealed class SliderItem: BaseItem
    {
        [field: SerializeField] public Slider Slider { get; private set; }
    }
}