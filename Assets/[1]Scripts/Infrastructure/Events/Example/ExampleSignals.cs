using UnityEngine;

namespace _1_Scripts.Infrastructure.Events.Example
{
    public class GreenClickSignal : IEventSignal { }
    public class RedClickSignal : IEventSignal { }
    public class MoveClickSignal : IEventSignal
    {
        public Vector3 direction;
    }
}