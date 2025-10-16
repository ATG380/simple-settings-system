using UnityEngine;

namespace Eql.Domain.Common.Settings
{
    [Metadata("Logout", "logout session", SettingCategory.Term, "", UIPreference.Button, 1, isSavable: false)]
    public class LogoutSetting : CommandSetting
    {
        public override string DisplayText => "Logout";
        public override string Key => "key_logout_session";
        public override bool CanExecute => m_IsSessionRunning;
        
        private bool m_IsSessionRunning = true;
        public override void Execute()
        {
            Logout();
        }

        private void Logout()
        {
            m_IsSessionRunning = false;
            Debug.Log("Logout executed");
        }
    }
}