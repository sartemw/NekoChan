using _1_Scripts.Infrastructure.Services.PersistentConfig;
using Ami.BroAudio;

namespace _1_Scripts.Infrastructure.Services.Audio
{
    public interface IAudioService: IService, ISavedConfig
    {
        public void Init();
        public void PlayLevelMusic(SoundID music);
        public void PlayOpenWindow();
        public void PlayGameMenuOpen();
        public void PlayJump();
        public void PlayPickup();
        public void PlayLoseLevel();
    }
}