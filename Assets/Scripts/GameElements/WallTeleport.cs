using UnityEngine;

namespace GameElements
{
	public class WallTeleport : MonoBehaviour 
	{
		public WallType WallType;
		public Collider2D OppositetWall;
		public float StepPlayer = 1;
		
		private Vector2 _max;
		
		private void OnTriggerEnter2D(Collider2D collision)
		{
			_max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));

			if (collision.tag == "Player" && (WallType == WallType.Left || WallType == WallType.Right))
			{
				collision.gameObject.transform.position = new Vector2(OppositetWall.transform.position.x + StepPlayer, collision.gameObject.transform.position.y);
			}
			else collision.gameObject.transform.position = new Vector2(collision.gameObject.transform.position.x, _max.y);
		}
	}

	public enum WallType
	{
		Left,
		Right,
		Under
	}
}
