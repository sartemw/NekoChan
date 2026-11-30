using Ami.BroAudio;
using Infrastructure.Events;
using UnityEngine;

namespace Infrastructure.Services.Audio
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