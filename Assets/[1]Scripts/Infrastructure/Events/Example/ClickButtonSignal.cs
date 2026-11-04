using _1_Scripts.Infrastructure;
using YandexMobileAds.Base;

namespace _Project.CodeBase.Events.Example
{
    public class ClickShowRewardedSignal : IEventSignal
    {
        public Reward Reward;
    }
}