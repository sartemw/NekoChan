using Ami.BroAudio;
using UnityEngine;

namespace _Project.CodeBase.StaticData
{
    [CreateAssetMenu(fileName = "AudioData", menuName = "Static Data/Audio")]
    public class AudioStaticData : ScriptableObject
    {
        public SoundID MainMenu;
        public SoundID Game1;
        public SoundID OpenWindow;
        public SoundID GameMenuOpen;
        public SoundID LoseLevel;
        public SoundID Jump;
        public SoundID Pickup;
        public SoundID TakeDamage;
    }
}