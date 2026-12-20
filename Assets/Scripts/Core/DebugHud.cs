using UnityEngine;

namespace TechLine.Core
{
    [DisallowMultipleComponent]
    public sealed class DebugHud : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (Object.FindAnyObjectByType<DebugHud>() != null)
                return;

            GameObject host = new GameObject("TechLine Debug HUD");
            DontDestroyOnLoad(host);
            host.AddComponent<DebugHud>();
        }

        private void OnGUI()
        {
            GUI.Label(new Rect(12f, 12f, 480f, 24f), VersionInfo.Summary);
        }
    }
}
