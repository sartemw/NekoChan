using _1_Scripts.Hero;
using UnityEngine;

namespace _1_Scripts.Infrastructure.Logic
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