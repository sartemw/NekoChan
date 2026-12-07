namespace GameElements
{
    public interface IWallTeleportContainer
    {
        public WallTeleport LeftWall { get; set; }
        public WallTeleport RightWall { get; set; }
        public WallTeleport UnderFloar { get; set; }
        public void Init(WallTeleport[] walls);
    }
}