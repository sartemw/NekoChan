using Hero;
using UnityEngine;

namespace Infrastructure.Logic
{
    public class OutOfBorder : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player")) 
                col.GetComponent<HeroHealth>().OutOfBorders();
        }
    }
}