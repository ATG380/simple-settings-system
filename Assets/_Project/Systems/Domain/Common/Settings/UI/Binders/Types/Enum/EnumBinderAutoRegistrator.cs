using System;
using System.Linq;
using Eql.Common.Services.Settings.UI.Binders;
using UnityEngine;

namespace Eql.Domain.Common.Settings.UI.Binders
{
    /// <summary>
    /// Автоматическая регистрация биндеров для всех enum типов
    /// </summary>
    public static class EnumBinderAutoRegistrator
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegisterEnumBinders()
        {
            Debug.Log("[Binders] Starting enum binders auto-registration...");
            var enumSettings = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(asm => 
                {
                    try
                    {
                        return asm.GetTypes();
                    }
                    catch
                    {
                        return new Type[0];
                    }
                })
                .Where(t => !t.IsAbstract && IsEnumSetting(t));
            
            foreach (var settingType in enumSettings)
            {
                var enumType = GetEnumType(settingType);
                if (enumType != null)
                {
                    RegisterBinder(enumType, typeof(DropdownEnumBinder<>));
                    RegisterBinder(enumType, typeof(ToggleGroupEnumBinder<>));
                    RegisterBinder(enumType, typeof(CheckboxGroupEnumBinder<>));
                }
            }
        }

        private static void RegisterBinder(Type enumType, Type binderType)
        {
            var binderGenericType = binderType.MakeGenericType(enumType);
            var binder = Activator.CreateInstance(binderGenericType) as ISettingBinder;
                    
            if (binder != null)
            {
                BinderRegistry.Register(binder);
                Debug.Log($"[Binders] Registered DropdownEnumBinder for {enumType.Name}");
            }
        }

        private static bool IsEnumSetting(Type type)
        {
            var baseType = type.BaseType;
            while (baseType != null)
            {
                if (baseType.IsGenericType &&
                    baseType.GetGenericTypeDefinition() == typeof(EnumSetting<>))
                    return true;
                baseType = baseType.BaseType;
            }
            return false;
        }
        
        private static Type GetEnumType(Type settingType)
        {
            var baseType = settingType.BaseType;
            while (baseType != null)
            {
                if (baseType.IsGenericType &&
                    baseType.GetGenericTypeDefinition() == typeof(EnumSetting<>))
                {
                    return baseType.GetGenericArguments().FirstOrDefault();
                }
                baseType = baseType.BaseType;
            }
            return null;
        }
    }
}