using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hero;
using Infrastructure.AssetManagement;
using Infrastructure.Base.example;
using Infrastructure.Logic;
using Infrastructure.Logic.EnemySpawners;
using Infrastructure.Services.Analytics;
using Infrastructure.Services.Audio;
using Infrastructure.Services.Input;
using Infrastructure.Services.Parallax;
using Infrastructure.Services.PersistentProgress;
using Infrastructure.Services.Randomizer;
using Infrastructure.Services.SaveLoad;
using Infrastructure.Services.StaticData;
using Infrastructure.States;
using Infrastructure.StaticData;
using Infrastructure.UI.Elements;
using Infrastructure.UI.Services.Windows;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using Object = UnityEngine.Object;

namespace Infrastructure.Factory
{
  public class GameFactory : IGameFactory
  {
    public List<ISavedProgressReader> ProgressReaders { get; } = new List<ISavedProgressReader>();
    public List<ISavedProgress> ProgressWriters { get; set; } = new List<ISavedProgress>();
    public GameObject HeroGameObject { get; set; }

    private readonly DiContainer _diContainer;
    private readonly IInputService _inputService;
    private readonly IAssetProvider _assets;
    private readonly IStaticDataService _staticData;
    private readonly IPersistentProgressService _persistentProgressService;
    private readonly IWindowService _windowService;
    private readonly IAnalyticsService _analyticsService;
    private IGameStateMachine _stateMachine;
    private readonly IParallaxService _parallaxService;
    
    public List<Transform> NekoSpawnPoits { get; set; }= new List<Transform>();
    public List<Transform> EnemySpawnPoits { get; set; }= new List<Transform>();

    public GameFactory(DiContainer diContainer)
    {
      _diContainer = diContainer;
      _inputService = diContainer.Resolve<IInputService>();
      _assets = diContainer.Resolve<IAssetProvider>();
      _staticData = diContainer.Resolve<IStaticDataService>();;
      _persistentProgressService = diContainer.Resolve<IPersistentProgressService>();;
      _windowService = diContainer.Resolve<IWindowService>();;
      _analyticsService = diContainer.Resolve<IAnalyticsService>();;
      _parallaxService = diContainer.Resolve<IParallaxService>();
    }
    
    public async Task WarmUp()
    {
      _stateMachine = _diContainer.Resolve<IGameStateMachine>();;

      await _assets.Load<GameObject>(AssetAddress.Spawner);
      //await _assets.Load<GameObject>(AssetAddress.HeroPath);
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
      GameObject hud = await InstantiateRegisteredAsync(AssetAddress.Hud);
      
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

    //SetupHero(_staticData.ForHero(HeroTypeId.NekoChan));
    public async Task<GameObject> CreateHero(Vector3 at) => 
      HeroGameObject = await InstantiateRegisteredAsync(AssetAddress.Hero, at);

    public void SetupHero()
    {
      HeroStaticData heroStaticData = _staticData.ForHero(HeroTypeId.NekoChan);
      HeroMove heroMove = HeroGameObject.GetComponent<HeroMove>();
      heroMove.Construct(_inputService, heroStaticData.MoveSpeed, heroStaticData.JumpForce);
      
      // HeroAttack heroAttack = HeroGameObject.GetComponent<HeroAttack>();
      // heroAttack.Construct(_inputService);
      // heroAttack.AttackDistance = heroStaticData.EffectiveDistance;

      HeroHealth heroHealth = HeroGameObject.GetComponent<HeroHealth>();
      heroHealth.Construct(_stateMachine, _diContainer.Resolve<IAudioService>());
      
      heroHealth.Current = heroStaticData.Hp;
      heroHealth.Max = heroStaticData.Hp;

      _parallaxService.Initialize(HeroGameObject.transform);
        
      _inputService.Initialize(HeroGameObject.transform);
    }

    public async Task<GameObject> CreateMonster(MonsterTypeId typeId, Transform parent)
    {
      MonsterStaticData monsterData = _staticData.ForMonster(typeId);

      GameObject prefab = await _assets.Load<GameObject>(monsterData.PrefabReference);
      GameObject monster = Object.Instantiate(prefab, parent.position, Quaternion.identity, Camera.main.transform);

      switch (typeId)
      {
        case MonsterTypeId.GrandMa:
          //monster = CreateGrandMa(monster, monsterData);
          break;
        case MonsterTypeId.NekoSpawner:
          //monster = CreateNekoSpawner(monster, monsterData);
          break;
        case MonsterTypeId.Neko:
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

    private GameObject CreateGrandMa(GameObject monster, MonsterStaticData monsterData)
    {
      Debug.Log("CreateGrandMa");
      return monster;
    }

    private GameObject CreateNekoSpawner(GameObject neko, MonsterStaticData monsterData)
    {
      Debug.Log("CreateNekoSpawner");
      return neko;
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
      GameObject prefab = await _assets.Load<GameObject>(AssetAddress.Spawner);
      
      EnemySpawnPoint spawner = InstantiateRegistered(prefab, at).GetComponent<EnemySpawnPoint>();
      spawner.Construct(this, isCutscene);
      spawner.MonsterTypeId = monsterTypeId;
      spawner.Id = spawnerId;
      
      switch (monsterTypeId)
      {
        case MonsterTypeId.GrandMa:
          EnemySpawnPoits.Add(spawner.transform);
          break;
        case MonsterTypeId.NekoSpawner:
          NekoSpawnPoits.Add(spawner.transform);
          break;
      }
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