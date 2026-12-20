using TechLine.Sim;
using UnityEngine;

namespace TechLine.UI
{
    public sealed class GridDebugOverlay : MonoBehaviour
    {
        private const float CellSize = 46f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindAnyObjectByType<GridDebugOverlay>() != null)
                return;

            GameObject host = new GameObject("TechLine Grid Debug");
            DontDestroyOnLoad(host);
            host.AddComponent<GridDebugOverlay>();
        }

        private void OnGUI()
        {
            Simulation simulation = SimulationBootstrap.Current;
            if (simulation == null || Camera.main == null)
                return;

            for (int i = 0; i < simulation.World.Entities.Count; i++)
            {
                Entity entity = simulation.World.Entities[i];
                Vector3 screen = Camera.main.WorldToScreenPoint(new Vector3(entity.Position.X, entity.Position.Y, 0f));
                if (screen.z < 0f)
                    continue;

                string name = entity.GetType().Name.Replace("Entity", string.Empty);
                Rect rect = new Rect(screen.x - CellSize * 0.5f, Screen.height - screen.y - CellSize * 0.5f, CellSize - 4f, CellSize - 4f);
                GUI.Box(rect, name);
            }
        }
    }
}
