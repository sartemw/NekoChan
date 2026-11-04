using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using _1_Scripts.Hero;
using _1_Scripts.Infrastructure.AssetManagement;
using _1_Scripts.Infrastructure.Logic;
using _1_Scripts.Infrastructure.Logic.EnemySpawners;
using _1_Scripts.Infrastructure.Services.Analytics;
using _1_Scripts.Infrastructure.Services.Audio;
using _1_Scripts.Infrastructure.Services.Input;
using _1_Scripts.Infrastructure.Services.Parallax;
using _1_Scripts.Infrastructure.Services.PersistentProgress;
using _1_Scripts.Infrastructure.Services.Randomizer;
using _1_Scripts.Infrastructure.Services.SaveLoad;
using _1_Scripts.Infrastructure.Services.StaticData;
using _1_Scripts.Infrastructure.States;
using _1_Scripts.Infrastructure.StaticData;
using _1_Scripts.Infrastructure.UI.Elements;
using _1_Scripts.Infrastructure.UI.Services.Windows;
using _Project.CodeBase.Enemy.Base;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Object = UnityEngine.Object;

namespace _1_Scripts.Infrastructure.Factory
{
  public class GameFactory : IGameFactory
  {
    public List<ISavedProgressReader> ProgressReaders { get; } = new List<ISavedProgressReader>();
    public List<ISavedProgress> ProgressWriters { get; set; } = new List<ISavedProgress>();
    public GameObject HeroGameObject { get; set; }

    private readonly IInputService _inputService;
    private readonly IAssetProvider _assets;
    private readonly IStaticDataService _staticData;
    private readonly IRandomService _randomService;
    private readonly IPersistentProgressService _persistentProgressService;
    private readonly IWindowService _windowService;
    private readonly IAnalyticsService _analyticsService;
    private readonly IGameStateMachine _stateMachine;
    private readonly DiContainer _diContainer;
    private readonly ICoroutineRunner _coroutineRunner;
    private readonly IParallaxService _parallaxService;
    private readonly IAudioService _audioService;

    private bool _canCreateInk = true;

    public GameFactory(DiContainer diContainer)
    {
      _diContainer = diContainer;
      _inputService = diContainer.Resolve<IInputService>();
      _assets = diContainer.Resolve<IAssetProvider>();
      _staticData = diContainer.Resolve<IStaticDataService>();;
      _randomService = diContainer.Resolve<IRandomService>();;
      _persistentProgressService = diContainer.Resolve<IPersistentProgressService>();;
      _windowService = diContainer.Resolve<IWindowService>();;
      _analyticsService = diContainer.Resolve<IAnalyticsService>();;
      _stateMachine = diContainer.Resolve<IGameStateMachine>();;
      _coroutineRunner = diContainer.Resolve<ICoroutineRunner>();
      _parallaxService = diContainer.Resolve<IParallaxService>();
      _audioService = diContainer.Resolve<IAudioService>();
    }
    
    public async Task WarmUp()
    {
      await _assets.Load<GameObject>(AssetAddress.Loot);
      await _assets.Load<GameObject>(AssetAddress.EnemySpawner);
      await _assets.Load<GameObject>(AssetAddress.FishSpawner);
    }

    public async Task<GameObject> CreateHero(Vector3 at)
    {
      HeroGameObject = await InstantiateRegisteredAsync(AssetAddress.HeroPath, at);
      HeroStaticData heroStaticData = _staticData.ForHero(HeroTypeId.Cat);
      
      HeroMove heroMove = HeroGameObject.GetComponent<HeroMove>();
      heroMove.Construct(_inputService);
      heroMove.MovementSpeed = heroStaticData.MoveSpeed;
      
      HeroAttack heroAttack = HeroGameObject.GetComponent<HeroAttack>();
      heroAttack.Construct(_inputService);
      heroAttack.AttackDistance = heroStaticData.EffectiveDistance;

      HeroHealth heroHealth = HeroGameObject.GetComponent<HeroHealth>();
      heroHealth.Construct(_stateMachine, _diContainer.Resolve<IAudioService>());

      _parallaxService.Initialize(HeroGameObject.transform);
        
      _inputService.Initialize(HeroGameObject.transform);
      
      return HeroGameObject;
    }

    public async Task CreateLevelTransfer(Vector3 at)
    {
      GameObject prefab = await InstantiateRegisteredAsync(AssetAddress.LevelTransferTrigger, at);
      LevelTransferTrigger levelTransfer = prefab.GetComponent<LevelTransferTrigger>();
      LevelStaticData levelStaticData = _staticData.ForLevel(SceneManager.GetActiveScene().name);

      levelTransfer.TransferTo = levelStaticData.LevelTransfer.TransferTo;
      levelTransfer.Construct(_stateMachine,  _diContainer.Resolve<ISaveLoadService>());
      levelTransfer.GetComponent<BoxCollider2D>().enabled = false;
    }

   public async Task<GameObject> CreateHud()
    {
      GameObject hud = await InstantiateRegisteredAsync(AssetAddress.HudPath);
      
      hud.GetComponentInChildren<LootCounter>()
        .Construct(_persistentProgressService.PlayerProgress.WorldData);

      foreach (OpenWindowButton openWindowButton in hud.GetComponentsInChildren<OpenWindowButton>())
        openWindowButton.Init(_windowService, _analyticsService, _diContainer.Resolve<IAudioService>());

      return hud;
    }

    public async Task<LootPiece> CreateLoot()
    {
      GameObject prefab = await _assets.Load<GameObject>(AssetAddress.Loot);
      LootPiece lootPiece = InstantiateRegistered(prefab)
        .GetComponent<LootPiece>();
      
      lootPiece.Construct(_persistentProgressService.PlayerProgress.WorldData);

      return lootPiece;
    }
    
    public async Task<GameObject> CreateMonster(MonsterTypeId typeId, Transform parent)
    {
      MonsterStaticData monsterData = _staticData.ForMonster(typeId);

      GameObject prefab = await _assets.Load<GameObject>(monsterData.PrefabReference);
      GameObject monster = Object.Instantiate(prefab, parent.position, Quaternion.identity, parent);

      switch (typeId)
      {
        case MonsterTypeId.Dog:
          break;
        case MonsterTypeId.Mouse:
          break;
        case MonsterTypeId.Blot:
          break;
        case MonsterTypeId.BlotCutscene:
          break;
        default:
          throw new ArgumentOutOfRangeException(nameof(typeId), typeId, null);
      }
      
      /*IHealth health = monster.GetComponent<IHealth>();
      health.Current = monsterData.Hp;
      health.Max = monsterData.Hp;

      monster.GetComponent<ActorUI>().Construct(health);
      Attack attack = monster.GetComponent<Attack>();
      attack.Construct(HeroGameObject.transform);
      attack.Damage = monsterData.Damage;
      attack.Cleavage = monsterData.Cleavage;
      attack.EffectiveDistance = monsterData.EffectiveDistance;

      monster.GetComponent<AgentMoveToPlayer>()?.Construct(HeroGameObject.transform, monsterData.MoveSpeed);
      monster.GetComponent<RotateToHero>()?.Construct(HeroGameObject.transform);*/
      
      /*LootSpawner lootSpawner = monster.GetComponentInChildren<LootSpawner>();
      lootSpawner.Construct(this, _randomService);
      lootSpawner.SetLootValue(monsterData.MinLootValue, monsterData.MaxLootValue);*/

      return monster;
    }

    public async Task<GameObject> CreateCutsceneMonster(MonsterTypeId typeId, Transform parent)
    {
      MonsterStaticData monsterData = _staticData.ForMonster(typeId);

      GameObject prefab = await _assets.Load<GameObject>(monsterData.PrefabReference);
      GameObject monster = Object.Instantiate(prefab, parent.position, Quaternion.identity, parent);
      
      return monster;
    }

    public async Task CreateEnemySpawner(string spawnerId, Vector3 at, MonsterTypeId monsterTypeId, bool isCutscene = false)
    {
      GameObject prefab = await _assets.Load<GameObject>(AssetAddress.EnemySpawner);
      
      EnemySpawnPoint spawner = InstantiateRegistered(prefab, at).GetComponent<EnemySpawnPoint>();
      spawner.Construct(this, isCutscene);
      spawner.MonsterTypeId = monsterTypeId;
      spawner.Id = spawnerId;
    }

    private void Register(ISavedProgressReader progressReader)
    {
      if (progressReader is ISavedProgress progressWriter)
        ProgressWriters.Add(progressWriter);

      ProgressReaders.Add(progressReader);
    }

    private GameObject InstantiateRegistered(GameObject prefab, Vector2 at)
    {
      GameObject gameObject = _diContainer.InstantiatePrefab(prefab, at, Quaternion.identity, null);
      RegisterProgressWatchers(gameObject);
      
      gameObject.transform.parent = Camera.main.transform;

      return gameObject;
    }

    private GameObject InstantiateRegistered(GameObject prefab)
    {
      GameObject gameObject = _diContainer.InstantiatePrefab(prefab);
      RegisterProgressWatchers(gameObject);

      return gameObject;
    }

    private async Task<GameObject> InstantiateRegisteredAsync(string prefabPath, Vector2 at)
    {
      GameObject gameObject = await _assets.Instantiate(path: prefabPath, at: at);
      RegisterProgressWatchers(gameObject);

      return gameObject;
    }

    private async Task<GameObject> InstantiateRegisteredAsync(string prefabPath)
    {
      GameObject gameObject = await _assets.Instantiate(path: prefabPath);
      RegisterProgressWatchers(gameObject);

      return gameObject;
    }

    private void RegisterProgressWatchers(GameObject gameObject)
    {
      foreach (ISavedProgressReader progressReader in gameObject.GetComponentsInChildren<ISavedProgressReader>())
        Register(progressReader);
    }

    public void Cleanup()
    {
      ProgressReaders.Clear();
      ProgressWriters.Clear();

      _assets.Cleanup();
    }
  }
}