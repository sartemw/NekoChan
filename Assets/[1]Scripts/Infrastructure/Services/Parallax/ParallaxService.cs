using UnityEngine;

namespace _1_Scripts.Infrastructure.Services.Parallax
{
    public class ParallaxService : MonoBehaviour, IParallaxService
    {
        public void Initialize(Transform heroTransform) =>
            FindAnyObjectByType<ParallaxBackground>()?
                .Initialize(heroTransform);
    }
}