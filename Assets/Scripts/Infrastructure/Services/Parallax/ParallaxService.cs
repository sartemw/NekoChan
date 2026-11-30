using UnityEngine;

namespace Infrastructure.Services.Parallax
{
    public class ParallaxService : MonoBehaviour, IParallaxService
    {
        public void Initialize(Transform heroTransform) =>
            FindAnyObjectByType<ParallaxBackground>()?
                .Initialize(heroTransform);
    }
}