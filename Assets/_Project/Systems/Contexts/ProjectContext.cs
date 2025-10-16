using Eql.Domain.Common;
using Eql.Domain.Common.Settings;
using UnityEngine;
using Zenject;

namespace Eql.Contexts
{
    [CreateAssetMenu(fileName = "ProjectContext", menuName = "Eql/ProjectContext")]
    public sealed class ProjectContext: ScriptableObjectInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<SimpleResourceService>().AsSingle();
            Container.BindInterfacesAndSelfTo<SettingsService>().AsSingle().NonLazy();
        }
    }
}