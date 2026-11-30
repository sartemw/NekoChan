using Infrastructure.Services.StaticData;

namespace Infrastructure.Services.GameStatus
{
    public class GameStatusService : IGameStatusService
    {
        private IStaticDataService _staticDataService;

        public GameStatusService(IStaticDataService staticDataService)
        {
            _staticDataService = staticDataService;
            
            //EventBus.Subscribe(_onAllFishPickupSignal.SetOnInvoke(LevelCompleted));
        }

        // private void LevelCompleted(AllFishPickupSignal obj)
        // {
        //     if (_staticDataService.ForLevel(SceneManager.GetActiveScene().name).IsBossFight == false)
        //         EventBus.Invoke(new LevelCompletedSignals());
        // }
    }
}