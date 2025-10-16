using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Eql.Service
{
    public interface IResourceService
    {
        UniTask<T> LoadAssetAsync<T>(string path, bool releaseOnSceneChange = true) where T : Object;
    }
}