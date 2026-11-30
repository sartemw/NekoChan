using Ami.BroAudio;
using Infrastructure.Services.Audio;
using UnityEngine;
using Zenject;

namespace Infrastructure.States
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