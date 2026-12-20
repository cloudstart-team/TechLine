using System;

namespace TechLine.Sim
{
    public sealed class Simulation
    {
        private const int MaxTicksPerUpdate = 8;

        private double _accumulator;

        public SimulationWorld World { get; }

        public int TickRate { get; }

        public double TickInterval
        {
            get { return 1.0 / TickRate; }
        }

        public long TotalTicks { get; private set; }

        public Simulation(int tickRate = 60)
        {
            if (tickRate <= 0)
                throw new ArgumentOutOfRangeException(nameof(tickRate));
            TickRate = tickRate;
            World = new SimulationWorld();
        }

        public void Update(double deltaSeconds)
        {
            if (deltaSeconds <= 0)
                return;

            _accumulator += deltaSeconds;
            int steps = 0;
            while (_accumulator >= TickInterval && steps < MaxTicksPerUpdate)
            {
                World.Tick();
                TotalTicks++;
                _accumulator -= TickInterval;
                steps++;
            }

            if (steps == MaxTicksPerUpdate)
                _accumulator = 0.0;
        }

        public void AdvanceTicks(int count)
        {
            for (int i = 0; i < count; i++)
            {
                World.Tick();
                TotalTicks++;
            }
        }
    }
}
