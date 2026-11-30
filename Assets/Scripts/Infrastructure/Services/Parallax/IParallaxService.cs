using UnityEngine;

namespace Infrastructure.Services.Parallax
{
    public interface IParallaxService : IService
    {
        public void Initialize(Transform heroTransform);
    }
}