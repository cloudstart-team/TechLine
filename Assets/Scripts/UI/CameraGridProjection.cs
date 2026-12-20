using TechLine.Sim;
using UnityEngine;

namespace TechLine.UI
{
    public sealed class CameraGridProjection : IGridProjection
    {
        private readonly Camera _camera;
        private readonly Transform _cameraTransform;

        public CameraGridProjection(Camera camera)
        {
            _camera = camera;
            _cameraTransform = camera.transform;
        }

        public GridPosition ScreenToGrid(Vector2 screenPosition)
        {
            Vector3 world = _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -_cameraTransform.position.z));
            return new GridPosition(Mathf.RoundToInt(world.x), Mathf.RoundToInt(world.y));
        }
    }
}
