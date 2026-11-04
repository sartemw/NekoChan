using _1_Scripts.Infrastructure.Events;
using Ami.BroAudio;
using UnityEngine;

namespace _1_Scripts.Infrastructure.Services.Audio
{
    public class SoundPlayer : MonoBehaviour
    {
        [SerializeField] private SoundID _soundID;   
        
        public void PlaySound() =>
            EventBus.Invoke(new PlaySoundSignal
                {
                    Sound = _soundID
                }
            );
    }
}