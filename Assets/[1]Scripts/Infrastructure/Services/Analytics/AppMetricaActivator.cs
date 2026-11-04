using Io.AppMetrica;
using UnityEngine;

namespace _1_Scripts.Infrastructure.Services.Analytics
{
    public static class AppMetricaActivator {
        private const string ApiKey = "ad92dbd6-0da2-45fd-aef5-6193e665152a";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Activate() {
            AppMetrica.Activate(new AppMetricaConfig(ApiKey) {
                FirstActivationAsUpdate = !IsFirstLaunch(),
            });
        }
    
        private static bool IsFirstLaunch() {
            AppMetrica.ReportEvent("IsFirstLaunch AppMetricaActivator");
            return true;
        }

        public static void Init() => 
            Activate();
    }
}