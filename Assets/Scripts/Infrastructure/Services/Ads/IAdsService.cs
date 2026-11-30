namespace Infrastructure.Services.Ads
{
  public interface IAdsService : IService
  {
    bool IsRewardedVideoReady { get; }
    int Reward { get; }
    void Initialize();
    void LoadAd();
  }
}