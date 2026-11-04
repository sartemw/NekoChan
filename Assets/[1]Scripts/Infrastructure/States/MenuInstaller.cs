using _1_Scripts.Infrastructure.Services.Audio;
using Ami.BroAudio;
using UnityEngine;
using Zenject;

namespace _1_Scripts.Infrastructure.States
{
    public class MenuInstaller : MonoInstaller, IInitializable
    {
        [SerializeField] private SoundID _levelMusic;
        
        public override void InstallBindings() => 
            BindInstaller();

        public void Initialize()
        {
            ResolveAudioService();
        }
        
        private void ResolveAudioService()
        {
            IAudioService audioService = Container.Resolve<IAudioService>();
            audioService.PlayLevelMusic(_levelMusic);
        }
        
        private void BindInstaller()
        {
            Container
                .BindInterfacesTo<MenuInstaller>()
                .FromInstance(this)
                .AsSingle();
        }
    }
}