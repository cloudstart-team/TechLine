namespace TechLine.Sim
{
    public sealed class InserterEntity : Entity, IHasItemContainers
    {
        private int _progress;

        public int IntervalTicks { get; }

        public IItemContainer InputContainer
        {
            get { return null; }
        }

        public IItemContainer OutputContainer
        {
            get { return null; }
        }

        public InserterEntity(int intervalTicks = 2)
        {
            IntervalTicks = intervalTicks;
        }

        public override void Tick(SimulationWorld world)
        {
            _progress++;
            if (_progress < IntervalTicks)
                return;
            _progress = 0;

            Entity source = world.GetAt(Position.Offset(Directions.Opposite(Facing)));
            Entity target = world.GetAt(Position.Offset(Facing));
            if (!(source is IHasItemContainers sourceContainers) ||
                !(target is IHasItemContainers targetContainers))
                return;

            IItemContainer output = sourceContainers.OutputContainer;
            IItemContainer input = targetContainers.InputContainer;
            if (output == null || input == null || !output.TryPeek(out string itemId, out int count))
                return;

            world.QueueTransfer(output, input, itemId, count);
        }
    }
}
