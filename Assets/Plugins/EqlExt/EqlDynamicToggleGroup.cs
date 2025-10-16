using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Eql.Advanced.UI
{
    [AddComponentMenu("Eql/UI/DynamicToggleGroup"), ExecuteAlways, DisallowMultipleComponent]
    public sealed class EqlDynamicToggleGroup : UIBehaviour
    {
        [SerializeField] private bool m_AllowSwitchOff = false;
        [SerializeField] private ToggleWithText m_TogglePrefab;
        
        private int d_SelectedIndex = -1;
        private List<Toggle> d_Toggles = new();
        private  List<string> d_Values = new();
        private bool d_IsUpdating = false;
        private Transform m_Transform;
        public readonly UnityEvent<int> onValueChanged = new();
        
        public int Value
        {
            get => d_SelectedIndex;
            set => SetValue(value);
        }
        public bool AllowSwitchOff
        {
            get => m_AllowSwitchOff;
            set
            {
                m_AllowSwitchOff = value;
                ValidateSelection();
            }
        }
        public ToggleWithText TogglePrefab
        {
            get => m_TogglePrefab;
            set => m_TogglePrefab = value;
        }
        public int Count => d_Values.Count;
        public string SelectedText => d_SelectedIndex >= 0 && d_SelectedIndex < d_Values.Count ? d_Values[d_SelectedIndex] : string.Empty;


        protected override void Awake()
        {
            base.Awake();
            m_Transform = transform;
            m_TogglePrefab.gameObject.SetActive(false);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            ValidateSelection();
        }
        
        public void SetValues(IEnumerable<string> values)
        {
            ClearValues();
            
            if (values == null) return;
            
            d_Values.AddRange(values);
            CreateToggles();
            
             if (!m_AllowSwitchOff && d_Values.Count > 0)
            {
                SetValueWithoutNotify(0);
            }
        }
        
        public void ClearValues()
        {
            foreach (var toggle in d_Toggles)
            {
                DestroyToggle(toggle);
            }
            
            d_Toggles.Clear();
            d_Values.Clear();
            d_SelectedIndex = -1;
        }
        
        public void SetValue(int index)
        {
            if (index < -1 || index >= d_Values.Count) return;
            if (index == -1 && !m_AllowSwitchOff && d_Values.Count > 0) return;
            
            var oldValue = d_SelectedIndex;
            SetValueWithoutNotify(index);
            
            if (oldValue != d_SelectedIndex)
            {
                UISystemProfilerApi.AddMarker("EqlDynamicToggleGroup.value", this);
                onValueChanged.Invoke(d_SelectedIndex);
            }
        }
        
        public void SetValueWithoutNotify(int index)
        {
            if (index < -1 || index >= d_Values.Count) return;
            if (index == -1 && !m_AllowSwitchOff && d_Values.Count > 0) return;
            
            d_IsUpdating = true;
            d_SelectedIndex = index;
            
            for (int i = 0; i < d_Toggles.Count; i++)
            {
                d_Toggles[i].SetIsOnWithoutNotify(i == index);
            }
            
            d_IsUpdating = false;
        }
        
        private void CreateToggles()
        {
            if (m_TogglePrefab == null)
            {
                Debug.LogError($"[{name}] Toggle prefab is not assigned!", this);
                return;
            }
            
            for (int i = 0; i < d_Values.Count; i++)
            {
                var toggle = CreateToggle(i);
                d_Toggles.Add(toggle);
            }
        }
        
        private Toggle CreateToggle(int index)
        {
            var toggle = Instantiate(m_TogglePrefab, m_Transform);
            toggle.gameObject.SetActive(true);
            if (toggle.Text != null)
            {
                toggle.Text.text = d_Values[index];
            }
            
            int capturedIndex = index;
            toggle.Toggle.onValueChanged.AddListener(isOn => OnToggleValueChanged(capturedIndex, isOn));
            
            return toggle.Toggle;
        }
        
        private void DestroyToggle(Toggle toggle)
        {
            if (toggle == null) return;
            
            toggle.onValueChanged.RemoveAllListeners();
            
#if UNITY_EDITOR
            if (Application.isPlaying)
                Destroy(toggle.gameObject);
            else
                DestroyImmediate(toggle.gameObject);
#else
            Destroy(toggle.gameObject);
#endif
        }
        
        private void OnToggleValueChanged(int index, bool isOn)
        {
            if (d_IsUpdating) return;
            
            if (isOn)
            {
                // Toggle is turning on
                d_IsUpdating = true;
                
                // Turn off other toggles
                for (int i = 0; i < d_Toggles.Count; i++)
                {
                    if (i != index && d_Toggles[i].isOn)
                    {
                        d_Toggles[i].SetIsOnWithoutNotify(false);
                    }
                }
                
                var oldValue = d_SelectedIndex;
                d_SelectedIndex = index;
                
                d_IsUpdating = false;
                
                if (oldValue != d_SelectedIndex)
                {
                    UISystemProfilerApi.AddMarker("EqlDynamicToggleGroup.value", this);
                    onValueChanged.Invoke(d_SelectedIndex);
                }
            }
            else
            {
                // Toggle is turning off
                if (!m_AllowSwitchOff && d_SelectedIndex == index)
                {
                    // Don't allow turning off if it's the selected one and switching off is not allowed
                    d_IsUpdating = true;
                    d_Toggles[index].SetIsOnWithoutNotify(true);
                    d_IsUpdating = false;
                }
                else if (d_SelectedIndex == index)
                {
                    // Allow deselection
                    var oldValue = d_SelectedIndex;
                    d_SelectedIndex = -1;
                    
                    if (oldValue != d_SelectedIndex)
                    {
                        UISystemProfilerApi.AddMarker("EqlDynamicToggleGroup.value", this);
                        onValueChanged.Invoke(d_SelectedIndex);
                    }
                }
            }
        }
        
        private void ValidateSelection()
        {
            if (!m_AllowSwitchOff && d_SelectedIndex == -1 && d_Values.Count > 0)
            {
                SetValue(0);
            }
        }
        
        
        protected override void OnDestroy()
        {
            ClearValues();
            base.OnDestroy();
        }
        
#if UNITY_EDITOR
        
        protected override void OnValidate()
        {
            base.OnValidate();
            
            if (!Application.isPlaying && d_Values.Count > 0)
            {
                ValidateSelection();
            }
        }
#endif
    }
}
