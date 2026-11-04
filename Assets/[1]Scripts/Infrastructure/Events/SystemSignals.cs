using Ami.BroAudio;

namespace _1_Scripts.Infrastructure.Events
{
    public class ShowCurtainSignal : IEventSignal {}
    public class ClipFinishSignal : IEventSignal {}
    public class BootstrapFinishedSignal : IEventSignal {}
    public class ClickCollectStaticDataSignal : IEventSignal {}

    public class PlaySoundSignal : IEventSignal
    {
        public SoundID Sound;
    }
    
}