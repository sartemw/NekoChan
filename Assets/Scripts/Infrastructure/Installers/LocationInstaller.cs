using GameElements;
using UnityEngine;
using Zenject;

namespace Infrastructure
{
    public class LocationInstaller : MonoInstaller, IInitializable
    {
        public override void InstallBindings() => 
            BindInstaller();
        
        public void Initialize()
        {
            ResolvePublicContainer();
            ResolveSpawner();
        }

        private void ResolveSpawner()
        {
            ISpawner spawner = Container.Resolve<ISpawner>();
            
            spawner.Init();
        }

        private void ResolvePublicContainer()
        {
            IWallTeleportContainer wallTeleportContainer = Container.Resolve<IWallTeleportContainer>();
            
            WallTeleport[] wallsTeleport = FindObjectsByType<WallTeleport>(FindObjectsSortMode.None);
            wallTeleportContainer.Init(wallsTeleport);
        }

        private void BindInstaller()
        {
            Container
                .BindInterfacesTo<LocationInstaller>()
                .FromInstance(this)
                .AsSingle();
        }
    }
}