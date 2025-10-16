using System;
using Cysharp.Threading.Tasks;
using Eql.Service;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Eql.Domain.Common
{
    public sealed class SimpleResourceService: IResourceService
    {
        public async UniTask<T> LoadAssetAsync<T>(string path, bool releaseOnSceneChange = true) where T : Object
        {
            try
            {
                if(path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    path = path.Substring(0, path.Length - 7);
                
                return await Resources.LoadAsync<T>(path) as T;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load asset {path}, error: {e}");
                return null;
            }
        }
    }
}