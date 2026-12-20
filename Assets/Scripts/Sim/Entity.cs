namespace TechLine.Sim
{
    public abstract class Entity
    {
        public int Id { get; internal set; }

        public GridPosition Position { get; set; }

        public Direction Facing { get; set; }

        public abstract void Tick(SimulationWorld world);
    }
}
