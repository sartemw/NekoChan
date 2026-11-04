using UnityEngine;

namespace _1_Scripts.Infrastructure.Services.Parallax
{
    public interface IParallaxService : IService
    {
        public void Initialize(Transform heroTransform);
    }
}