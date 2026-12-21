using UnityEngine;

namespace TechLine.UI
{
    public sealed class GridCameraController : MonoBehaviour
    {
        private Camera _camera;
        private IInputProvider _input;

        public float MinOrthographicSize = 3f;
        public float MaxOrthographicSize = 24f;
        public float PanSpeed = 8f;

        public float OrthographicSize
        {
            get { return _camera != null ? _camera.orthographicSize : 0f; }
        }

        public void Initialize(Camera camera, IInputProvider input)
        {
            _camera = camera;
            _input = input;
            if (_camera != null)
            {
                _camera.orthographic = true;
                _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize, MinOrthographicSize, MaxOrthographicSize);
            }
        }

        public void Tick(float deltaTime)
        {
            if (_camera == null || _input == null)
                return;

            Vector2 axis = _input.MoveAxis;
            Vector3 position = _camera.transform.position;
            position.x += axis.x * PanSpeed * deltaTime;
            position.y += axis.y * PanSpeed * deltaTime;
            _camera.transform.position = position;

            float scroll = _input.ScrollDelta;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                float step = Mathf.Sign(scroll) * 1f;
                _camera.orthographicSize = Mathf.Clamp(_camera.orthographicSize - step, MinOrthographicSize, MaxOrthographicSize);
            }
        }

        private void Update()
        {
            Tick(Time.deltaTime);
        }
    }
}
