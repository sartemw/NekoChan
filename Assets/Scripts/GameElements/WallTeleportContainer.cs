using Persons;
using UnityEngine;

namespace GameElements
{
	public class WallTeleportContainer : IWallTeleportContainer

	{
		public WallTeleport LeftWall { get; set; }
		public WallTeleport RightWall { get; set; }
		public WallTeleport UnderFloar { get; set; }

		public void Init(WallTeleport[] walls)
		{
			foreach (var wall in walls)
			{
				if (wall.WallType == WallType.Left)
				{
					LeftWall = wall;
				}
				else if (wall.WallType == WallType.Right)
				{
					RightWall = wall;
				}
				else if (wall.WallType == WallType.Under)
				{
					UnderFloar = wall;
				}
			}

			LeftWall.OppositetWall = RightWall.GetComponent<Collider2D>();
			LeftWall.StepPlayer *= -1;
			RightWall.OppositetWall = LeftWall.GetComponent<Collider2D>();
		}
	}
}
