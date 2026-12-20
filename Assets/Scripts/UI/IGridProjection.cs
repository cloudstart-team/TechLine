using TechLine.Sim;
using UnityEngine;

namespace TechLine.UI
{
    public interface IGridProjection
    {
        GridPosition ScreenToGrid(Vector2 screenPosition);
    }
}
