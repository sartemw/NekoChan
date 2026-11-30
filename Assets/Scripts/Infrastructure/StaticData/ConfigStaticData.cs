using UnityEngine;

namespace Infrastructure.StaticData
{
    [CreateAssetMenu(fileName = "ConfigData", menuName = "Static Data/Config")]
    public class ConfigStaticData : ScriptableObject
    {
        public bool IsDebug = true;
        public bool Sound = true;
        public string Language;
        public SceneLoad StartScene;

        public float GetDeltaSpeed()
        {
            switch (Application.platform)
            {
                case RuntimePlatform.WindowsEditor:
                case RuntimePlatform.WindowsPlayer:
                    Debug.Log("Unity Editor");
                    return 1.0f; // Например, для Windows

                case RuntimePlatform.Android:
                    Debug.Log("android");
                    return 0.55f; // Например, для Android

                case RuntimePlatform.WebGLPlayer:
                    Debug.Log("web");
                    return 1.2f; // Например, для Web

                default:
                    return 1.0f; // Значение по умолчанию
            }
        }
        
        public string GetScene()
        {
            SceneLoad sceneLoad = StartScene;
        
            switch (sceneLoad)
            {
                case SceneLoad.MainMenu:
                    return ScenesName.MainMenu;
                case SceneLoad.Scene01:
                    return ScenesName.Scene01;
                default:
                    return null;
            }
        }
    }
    
    public enum SceneLoad
    {
        MainMenu,
        Scene01
    }
    
    public static class ScenesName
    {
        public const string Initial = "Initial";
        public const string MainMenu = "MainMenu";
        public const string Scene01 = "0-1";
    }
}