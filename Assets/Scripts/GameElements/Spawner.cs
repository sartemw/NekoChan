using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Infrastructure;
using Infrastructure.Events;
using Infrastructure.Factory;
using Infrastructure.Logic.EnemySpawners;
using Infrastructure.StaticData;
using Persons;
using UnityEngine;

namespace GameElements
{
	public class Spawner : ISpawner
	{
		private LevelStaticData _levelStaticData;
		private IGameFactory _gameFactory;
		private ICoroutineRunner _coroutineRunner;
		private BaseOnEvent<LoadLevelSignals>  _onLoadLevelSignals  = new BaseOnEvent<LoadLevelSignals>();
		public Spawner(LevelStaticData levelStaticData, IGameFactory factory)
		{
			_levelStaticData = levelStaticData;
			_gameFactory = factory;
		}

		//[Header ("Возможное колличество объектов на сцене")]
		private int _nekoCounts;
		private int _enemyCounts;

		private List<Transform> _nekoSpawnPoits = new List<Transform>();
		private List<Transform> _enemySpawnPoits = new List<Transform>();

		//подъем уровня сложности.
		private int _pickupNekos = 0;

		private int _nekoSpawnPointsCount, _enemySpawnPointsCount;


		//Листы объектов на сцене
		private List<GameObject> _nekoList = new List<GameObject>();
		private List<GameObject> _enemyList = new List<GameObject>();


		//Листы занятых спаун поинтов
		private List<Transform> _nekoUsedSpawnPointsList = new List<Transform>();
		private List<Transform> _enemyUsedSpawnPointsList = new List<Transform>();


		public void Init()
		{
			EventBus.Subscribe(_onLoadLevelSignals.SetOnInvoke(StartSpawn));
		}

		public void StartSpawn(LoadLevelSignals obj)
		{
			_enemyCounts = _levelStaticData.EnemyCounts;
			_nekoCounts = _levelStaticData.NekoCounts;
			
			_enemySpawnPoits = _gameFactory.EnemySpawnPoits;
			_nekoSpawnPoits = _gameFactory.NekoSpawnPoits;
			
			if (_nekoCounts > _nekoSpawnPoits.Count || _enemyCounts > _enemySpawnPoits.Count)
			{
				throw new ArgumentOutOfRangeException("Значение возможных объектов не должно быть больше спаун поинтов");
			}
			_enemySpawnPointsCount = _enemySpawnPoits.Count;
			_nekoSpawnPointsCount = _nekoSpawnPoits.Count;

			SpawnNekoSpawner();
			SpawnEnemy();
		}	

		//Если список котов меньше максимально возможного, то
		//выбираем случайную точку
		//добавляем кота на сцену в этой точке
		//добавляем кота в список котов на сцене
		//добавляем выбранный спаун поинт в список использованных поинтов
		//убираем выбранный спаун поин из списка доступных
		private async void SpawnNekoSpawner()
		{
			while (_nekoList.Count < _nekoCounts)
			{
				Transform usedSpawnPoint = _nekoSpawnPoits[UnityEngine.Random.Range(0, _nekoSpawnPoits.Count)];

				GameObject nekoSpawner = await usedSpawnPoint.GetComponent<EnemySpawnPoint>().Spawn();
				nekoSpawner.GetComponent<SpawnNeko>().GameFactory = _gameFactory;
				
				GameObject neko = await nekoSpawner.GetComponent<SpawnNeko>().Spawn();
				neko.GetComponent<NekoController>().RespawnPoint = usedSpawnPoint;

				_nekoList.Add(nekoSpawner);
				_nekoUsedSpawnPointsList.Add(usedSpawnPoint);				
				_nekoSpawnPoits.Remove(usedSpawnPoint);
				
				await Task.Delay(3000);
			}
		}

		//Аналогичная работа с SpawnNeko
		private async void SpawnEnemy()
		{
			while (_enemyList.Count < _enemyCounts)
			{
				await Task.Delay(3000);
				
				Transform usedSpawnPoint = _enemySpawnPoits[UnityEngine.Random.Range(0, _enemySpawnPoits.Count)];

				GameObject enemy = await usedSpawnPoint.GetComponent<EnemySpawnPoint>().Spawn();

				enemy.GetComponent<EnemyController>().RespawnPoint = usedSpawnPoint;

				_enemyList.Add(enemy);
				_enemyUsedSpawnPointsList.Add(usedSpawnPoint);
				_enemySpawnPoits.Remove(usedSpawnPoint);
			}
		}

		//когда событие произошло, смотри что у нас за obj
		//потом возвращаем точку спауна в доступные
		//и удаляем ее из используемых
		//после удаляем obj из объектов на сцене
		public void NewSpawn(GameObject obj)
		{
			if (obj.GetComponent<NekoController>())
			{
				Transform point = obj.GetComponent<NekoController>().RespawnPoint;
				_nekoSpawnPoits.Add(point);
				_nekoUsedSpawnPointsList.Remove(point);

				_nekoList.Remove(obj);

				//Поднимаем сложность
				_pickupNekos++;
				if (_pickupNekos == 3)
				{
					int startCoroutineCount = 0;
					_pickupNekos = 0;

					if (_nekoCounts < _nekoSpawnPointsCount)
					{
						_nekoCounts += 2;
						if (startCoroutineCount == 0)
						{
							startCoroutineCount++;
							SpawnNekoSpawner();
						}
					}
					if (_enemyCounts < _enemySpawnPointsCount)
						_enemyCounts += 1;
				}
			}

			if (obj.GetComponent<EnemyController>())
			{
				Transform point = obj.GetComponent<EnemyController>().RespawnPoint;
				_enemySpawnPoits.Add(point);
				_enemyUsedSpawnPointsList.Remove(point);

				_enemyList.Remove(obj);
			}
		}
	}

	public interface ISpawner
	{
		public void Init();
	}
}
