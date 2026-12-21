using System.Collections.Generic;

namespace TechLine.Sim
{
    public sealed class SimulationWorld
    {
        private readonly Dictionary<GridPosition, Entity> _cells = new Dictionary<GridPosition, Entity>();
        private readonly List<Entity> _entities = new List<Entity>();
        private readonly List<TransferRequest> _pending = new List<TransferRequest>();
        private int _nextId = 1;

        public int TickCount { get; private set; }

        public int MaxEntities { get; set; } = 5000;

        public int EntityCount
        {
            get { return _entities.Count; }
        }

        public IReadOnlyList<Entity> Entities
        {
            get { return _entities; }
        }

        public bool TryPlace(Entity entity, GridPosition position)
        {
            if (entity == null || _cells.ContainsKey(position) || _entities.Count >= MaxEntities)
                return false;

            entity.Position = position;
            entity.Id = _nextId++;
            _cells[position] = entity;
            _entities.Add(entity);
            return true;
        }

        public Entity GetAt(GridPosition position)
        {
            return _cells.TryGetValue(position, out Entity entity) ? entity : null;
        }

        public T GetAt<T>(GridPosition position) where T : Entity
        {
            return GetAt(position) as T;
        }

        public bool RemoveAt(GridPosition position)
        {
            Entity entity = GetAt(position);
            if (entity == null)
                return false;
            _cells.Remove(position);
            _entities.Remove(entity);
            return true;
        }

        public void QueueTransfer(IItemContainer source, IItemContainer target, string itemId, int count)
        {
            if (source == null || target == null || count <= 0)
                return;
            _pending.Add(new TransferRequest(source, target, itemId, count));
        }

        public void Tick()
        {
            TickCount++;
            _pending.Clear();

            Entity[] snapshot = _entities.ToArray();
            for (int i = 0; i < snapshot.Length; i++)
                snapshot[i].Tick(this);

            for (int i = 0; i < _pending.Count; i++)
            {
                TransferRequest request = _pending[i];
                int taken = request.Source.Extract(request.ItemId, request.Count);
                if (taken <= 0)
                    continue;
                int inserted = request.Target.Insert(request.ItemId, taken);
                if (inserted < taken)
                    request.Source.Insert(request.ItemId, taken - inserted);
            }
            _pending.Clear();
        }

        private readonly struct TransferRequest
        {
            public readonly IItemContainer Source;
            public readonly IItemContainer Target;
            public readonly string ItemId;
            public readonly int Count;

            public TransferRequest(IItemContainer source, IItemContainer target, string itemId, int count)
            {
                Source = source;
                Target = target;
                ItemId = itemId;
                Count = count;
            }
        }
    }
}
