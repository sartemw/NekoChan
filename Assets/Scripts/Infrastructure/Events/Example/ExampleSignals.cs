using UnityEngine;

namespace Infrastructure.Events.Example
{
    public class GreenClickSignal : IEventSignal { }
    public class RedClickSignal : IEventSignal { }
    public class MoveClickSignal : IEventSignal
    {
        public Vector3 direction;
    }
}