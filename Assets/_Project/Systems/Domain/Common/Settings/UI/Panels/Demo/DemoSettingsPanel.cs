using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Eql.Common.Services.Settings;
using Eql.Service;
using TMPro;
using UnityEngine;
using Zenject;

namespace Eql.Domain.Common.Settings.UI
{
    public sealed class DemoSettingsPanel: MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown m_DropdownCategory;
        [SerializeField] private TMP_Dropdown m_DropdownSubcategory;
        [SerializeField] private RectTransform m_Content;
        
        private IResourceService m_ResourceService;
        private SettingsService m_SettingsService;        
        private ItemFactory m_ItemFactory;
        private SettingCategory[] m_Categories;
        private Dictionary<string, List<ISetting>> m_SettingsBySubCategory = new();
        private List<BaseItem> m_InstancedItems;

        [Inject] 
        private void Construct(SettingsService settingsService, IResourceService resourceService)
        {
            m_SettingsService = settingsService;
            m_ResourceService = resourceService;
            m_ItemFactory = new ItemFactory(m_ResourceService);
            m_Categories = m_SettingsService.Categories.ToArray();
        }

        private void Start()
        {
            InitializeDropdownCategory();
            m_DropdownSubcategory.onValueChanged.AddListener(OnSubcategoryChanged);
        }

        private void InitializeDropdownCategory()
        {
            m_DropdownCategory.ClearOptions();
            foreach (var category in m_Categories)
                m_DropdownCategory.options.Add(new TMP_Dropdown.OptionData(category.ToString()));

            m_DropdownCategory.onValueChanged.AddListener(OnCategoryChanged);
            m_DropdownCategory.value = 0;
            m_DropdownCategory.RefreshShownValue();
            OnCategoryChanged(0);
        }

        private void OnCategoryChanged(int indexCategory)
        {
            var category = m_Categories[indexCategory];
            var settings = m_SettingsService.GetByCategory(category);
            RebuildDropdownSubCategory(settings);
        }

        private void RebuildDropdownSubCategory(IEnumerable<ISetting> settings)
        {
            m_DropdownSubcategory.ClearOptions();
            ReleaseSettingPool();
            ReleaseItems();
            m_SettingsBySubCategory = UnityEngine.Pool.DictionaryPool<string, List<ISetting>>.Get();
            var subCategories = UnityEngine.Pool.HashSetPool<string>.Get();
            foreach (var setting in settings)
            {
                var metadata = SettingMeta.GetMetadata(setting);
                var subcategory = metadata.SubCategory;
                
                if(string.IsNullOrEmpty(subcategory)) 
                    subcategory = metadata.Category.ToString();
              
                if(!m_SettingsBySubCategory.ContainsKey(subcategory))
                    m_SettingsBySubCategory[subcategory] = UnityEngine.Pool.ListPool<ISetting>.Get();
                
                m_SettingsBySubCategory[subcategory].Add(setting);
                subCategories.Add(subcategory);
            }

            foreach (var subCategory in subCategories) 
                m_DropdownSubcategory.options.Add(new TMP_Dropdown.OptionData(subCategory));
            
            UnityEngine.Pool.HashSetPool<string>.Release(subCategories);
            
            m_DropdownSubcategory.value = 0;
            m_DropdownSubcategory.RefreshShownValue();
            OnSubcategoryChanged(0);
        }

        private void ReleaseSettingPool()
        {
            if (m_SettingsBySubCategory != null)
            {
                foreach (var (_, settings) in m_SettingsBySubCategory) 
                    UnityEngine.Pool.ListPool<ISetting>.Release(settings);
                UnityEngine.Pool.DictionaryPool<string, List<ISetting>>.Release(m_SettingsBySubCategory);
                m_SettingsBySubCategory = null;
            }
        }

        private void OnSubcategoryChanged(int _)
        {
            var subcategory = m_DropdownSubcategory.options[m_DropdownSubcategory.value].text;
            if(!m_SettingsBySubCategory.TryGetValue(subcategory, out var settings))
            {
                Debug.LogWarning($"[Settings] Failed to find settings for subcategory {subcategory}");
                return;
            }
            InstantiateItemsAsync(settings).Forget();
        }

        private async UniTask InstantiateItemsAsync(IEnumerable<ISetting> settings)
        {
            ReleaseItems();
            m_InstancedItems = UnityEngine.Pool.ListPool<BaseItem>.Get();
            foreach (var setting in settings)
            {
                var metadata = SettingMeta.GetMetadata(setting);
                var item = await m_ItemFactory.CreateAsync(setting, metadata, m_Content, destroyCancellationToken);
                if(item == null)
                {
                    Debug.LogWarning($"[Settings] Failed to create item for setting {setting.Key}");
                    continue;
                }
                m_InstancedItems.Add(item);
            }
        }

        private void ReleaseItems()
        {
            if(m_InstancedItems == null) return;
            foreach (var item in m_InstancedItems)
            {
                item.Release();
                m_ItemFactory.Release(item);
            }
            UnityEngine.Pool.ListPool<BaseItem>.Release(m_InstancedItems);
            m_InstancedItems = null;
        }
    }
}