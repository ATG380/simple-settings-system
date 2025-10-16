using Eql.Common.Services.Settings;
using Eql.Common.Services.Settings.UI;
using Eql.Common.Services.Settings.UI.Binders;
using Eql.Domain.Common.Settings.UI.Binders;
using TMPro;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI
{
    public abstract class BaseItem : MonoBehaviour, ISettingUIElement
    {
        [SerializeField] private TextMeshProUGUI m_Label;
        public GameObject GameObject => gameObject;
        protected ISetting m_Setting { get; private set; }
        protected Metadata m_Metadata { get; private set; }
        protected ISettingBinder m_Binder { get; private set; }

        public void Initialize(ISetting setting, Metadata metadata)
        {
            m_Setting = setting;
            m_Metadata = metadata;
            Bind();
            Setup();
            OnInitialize();
        }

        private void Bind()
        {
            m_Binder = BinderRegistry.FindBinder(m_Setting, this);

            if (m_Binder != null)
            {
                m_Binder.Bind(m_Setting, this);
            }
            else
            {
                Debug.LogWarning($"[SettingUIItem] No binder found for {m_Setting.Key}");
            }
        }

        private void Unbind()
        {
            if (m_Binder == null) return;
            m_Binder.Unbind();
            m_Binder = null;
        }

        public void Release()
        {
            Unbind();
            OnRelease();
            m_Setting = null;
            m_Metadata = null;
        }



        protected virtual void Setup()
        {
            if (m_Label == null || string.IsNullOrEmpty(m_Metadata?.DisplayName)) return;
            m_Label.text = m_Metadata.DisplayName;
        }

        protected virtual void OnInitialize() { }
        protected virtual void OnRelease() { }
    }
}