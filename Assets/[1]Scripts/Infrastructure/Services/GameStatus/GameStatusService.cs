using _1_Scripts.Infrastructure.Events;
using _1_Scripts.Infrastructure.Services.StaticData;
using UnityEngine.SceneManagement;

namespace _1_Scripts.Infrastructure.Services.GameStatus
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