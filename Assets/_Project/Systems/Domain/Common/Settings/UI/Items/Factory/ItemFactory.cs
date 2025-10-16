using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Eql.Common.Services.Settings;
using Eql.Service;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI
{
    public sealed class ItemFactory
    {
        private readonly IResourceService m_ResourceProvider;
        private readonly Dictionary<UIPreference, string> m_UIPreferenceByPath = new()
        {
            { UIPreference.SliderStepper, "settings/items/slider stepper item.prefab" },
            { UIPreference.Dropdown, "settings/items/dropdonw item.prefab" },
            { UIPreference.InputField, "settings/items/input field item.prefab" },
            { UIPreference.ToggleGroup, "settings/items/toggle group item.prefab" },
            { UIPreference.CheckboxGroup, "settings/items/checkbox group item.prefab" },
            { UIPreference.Button, "settings/items/button item.prefab" },
        };
        
        public ItemFactory(IResourceService resourceProvider)
        {
            m_ResourceProvider = resourceProvider;
        }
        
        public async UniTask<BaseItem> CreateAsync(ISetting setting, Metadata metadata, 
            RectTransform parent, CancellationToken token = default)
        {
            if (token.IsCancellationRequested) return null;
            if (m_UIPreferenceByPath.TryGetValue(metadata.UIPreference, out var path))
            {
                var prefab = await m_ResourceProvider.LoadAssetAsync<BaseItem>(path);
                if (token.IsCancellationRequested) return null;
                //it could be your pool
                var clone = Object.Instantiate(prefab, parent);
              
                clone.Initialize(setting, metadata);
                return clone;
            }
            Debug.LogWarning($"[ItemFactory] No prefab found for {metadata.UIPreference}");
            return null;
        }
        
        public void Release(BaseItem item)
        {
            if (item == null) return;
            //it could be your pool
            Object.Destroy(item.gameObject);
        }
    }
}