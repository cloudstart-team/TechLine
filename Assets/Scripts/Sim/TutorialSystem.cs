namespace TechLine.Sim
{
    public sealed class TutorialSystem
    {
        private static readonly string[] Hints =
        {
            "第 1 步：放置一台采矿机（按 1 或点击配置建筑）",
            "第 2 步：放置至少两条传送带，并让它朝向熔炉",
            "第 3 步：放置一座熔炉，用于把铁矿炼成铁板",
            "第 4 步：放置仓储，并等待铁板产出"
        };

        public int StepIndex { get; private set; }

        public bool IsComplete
        {
            get { return StepIndex >= Hints.Length; }
        }

        public string CurrentHint
        {
            get { return IsComplete ? "教程完成：自动化生产线已跑通" : Hints[StepIndex]; }
        }

        public void Update(SimulationWorld world)
        {
            if (IsComplete || world == null)
                return;

            bool done;
            switch (StepIndex)
            {
                case 0:
                    done = Count<MinerEntity>(world) > 0;
                    break;
                case 1:
                    done = Count<BeltEntity>(world) >= 2;
                    break;
                case 2:
                    done = Count<FurnaceEntity>(world) > 0;
                    break;
                default:
                    done = HasIronPlate(world);
                    break;
            }

            if (done)
                StepIndex++;
        }

        private static int Count<T>(SimulationWorld world) where T : Entity
        {
            int count = 0;
            for (int i = 0; i < world.Entities.Count; i++)
            {
                if (world.Entities[i] is T)
                    count++;
            }
            return count;
        }

        private static bool HasIronPlate(SimulationWorld world)
        {
            for (int i = 0; i < world.Entities.Count; i++)
            {
                if (world.Entities[i] is StorageEntity storage && storage.Items.GetCount("iron_plate") > 0)
                    return true;
            }
            return false;
        }
    }
}
