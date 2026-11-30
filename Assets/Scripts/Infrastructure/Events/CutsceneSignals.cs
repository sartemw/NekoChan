using UnityEngine;

namespace Infrastructure.Events
{
    public class SandInkToBlotSignals : IEventSignal
    {
        public Vector2 At;
        public Transform To;
    }

    public class NextSceneSignal : IEventSignal
    {
        public string Scene;
    }
}