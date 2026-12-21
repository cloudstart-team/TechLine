using TechLine.Data;
using TechLine.Sim;
using UnityEngine;

namespace TechLine.UI
{
    public sealed class SimulationBootstrap : MonoBehaviour
    {
        public static Simulation Current { get; private set; }

        public static ContentDatabase Content { get; private set; }

        public static ResearchSystem Research { get; private set; }

        public static Inventory PlayerInventory { get; private set; }

        public static TutorialSystem Tutorial { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindAnyObjectByType<SimulationBootstrap>() != null)
                return;

            GameObject host = new GameObject("TechLine Simulation");
            DontDestroyOnLoad(host);
            host.AddComponent<SimulationBootstrap>();
        }

        private void Awake()
        {
            Current = new Simulation(60);
            Content = Resources.Load<ContentDatabase>("ContentDatabase");
            Research = new ResearchSystem(Content);
            PlayerInventory = new Inventory(100);
            Tutorial = new TutorialSystem();

            IInputProvider input = new UnityInputProvider();
            Camera camera = Camera.main;

            GameObject buildHost = new GameObject("TechLine Build Controller");
            DontDestroyOnLoad(buildHost);
            BuildController build = buildHost.AddComponent<BuildController>();
            build.Initialize(Current, input, new CameraGridProjection(camera));

            GameObject cameraHost = new GameObject("TechLine Camera Controller");
            DontDestroyOnLoad(cameraHost);
            GridCameraController cameraController = cameraHost.AddComponent<GridCameraController>();
            cameraController.Initialize(camera, input);
        }

        private void Update()
        {
            Current.Update(Time.deltaTime);
            Tutorial.Update(Current.World);
        }
    }
}
