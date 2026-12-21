using UnityEngine;

namespace TechLine.UI
{
    public interface IInputProvider
    {
        Vector2 PointerScreenPosition { get; }
        bool PrimaryDown { get; }
        bool SecondaryDown { get; }
        bool RotatePressed { get; }
        int HotbarIndex { get; }
        Vector2 MoveAxis { get; }
        float ScrollDelta { get; }
    }
}
