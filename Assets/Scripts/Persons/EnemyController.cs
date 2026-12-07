using UnityEngine;

namespace Persons
{
	public class EnemyController : MonoBehaviour {
		private const string Board = "Board";
		private const string Enemy = "Enemy";

		public Transform RespawnPoint;

		private float _directional = 1;

		private void FixedUpdate() =>
			transform.Translate(_directional * Time.deltaTime, 0, 0);

		private void OnTriggerExit2D(Collider2D collision) => 
			RewertsMove(collision, Board);

		private void OnTriggerEnter2D(Collider2D collision) =>
			RewertsMove(collision, Enemy);

		private void RewertsMove(Collider2D collision, string tag)
		{
			if (collision.gameObject.CompareTag(tag)) _directional *= -1;
		}
	}
}
