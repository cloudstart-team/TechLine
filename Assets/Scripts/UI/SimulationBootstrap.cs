using TechLine.Sim;
using UnityEngine;

namespace TechLine.UI
{
    public sealed class SimulationBootstrap : MonoBehaviour
    {
        public static Simulation Current { get; private set; }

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

            var miner = new MinerEntity("iron_ore", 2);
            Place(miner, -4, 0, Direction.East);

            for (int x = -3; x <= -1; x++)
                Place(new BeltEntity(1), x, 0, Direction.East);

            Place(new FurnaceEntity(4), 0, 0, Direction.East);
            Place(new InserterEntity(2), 1, 0, Direction.East);
            Place(new StorageEntity(200), 2, 0, Direction.East);
        }

        private void Place(Entity entity, int x, int y, Direction facing)
        {
            entity.Facing = facing;
            Current.World.TryPlace(entity, new GridPosition(x, y));
        }

        private void Update()
        {
            Current.Update(Time.deltaTime);
        }
    }
}
