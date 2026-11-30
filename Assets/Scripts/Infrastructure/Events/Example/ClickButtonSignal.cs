using YandexMobileAds.Base;

namespace Infrastructure.Events.Example
{
    public class ClickShowRewardedSignal : IEventSignal
    {
        public Reward Reward;
    }
}