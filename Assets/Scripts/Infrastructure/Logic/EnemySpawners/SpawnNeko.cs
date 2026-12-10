using System.Threading.Tasks;
using Infrastructure.Factory;
using Infrastructure.StaticData;
using UnityEngine;

namespace Infrastructure.Logic.EnemySpawners
{
    public class SpawnNeko : MonoBehaviour
    {
        public IGameFactory GameFactory;
        
        public async Task<GameObject> Spawn() => 
            await GameFactory.CreateMonster(MonsterTypeId.Neko, this.transform);
    }
}