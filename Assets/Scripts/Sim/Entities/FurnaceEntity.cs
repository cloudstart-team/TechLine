using TechLine.Data;

namespace TechLine.Sim
{
    public sealed class FurnaceEntity : Entity, IHasItemContainers
    {
        public const string InputItemId = "iron_ore";
        public const string OutputItemId = "iron_plate";
        public const int OrePerPlate = 2;

        private int _progress;
        private bool _smelting;

        public ItemSlot Input { get; }

        public ItemSlot Output { get; }

        public RecipeDefinition Recipe { get; }

        public int SmeltTicks
        {
            get { return Recipe.Ticks; }
        }

        public IItemContainer InputContainer
        {
            get { return Input; }
        }

        public IItemContainer OutputContainer
        {
            get { return Output; }
        }

        public FurnaceEntity(int smeltTicks = 4)
            : this(new RecipeDefinition
            {
                Id = "smelt_iron",
                InputItemId = InputItemId,
                InputCount = OrePerPlate,
                OutputItemId = OutputItemId,
                OutputCount = 1,
                Ticks = smeltTicks
            })
        {
        }

        public FurnaceEntity(RecipeDefinition recipe)
        {
            Recipe = recipe;
            Input = new ItemSlot(8);
            Output = new ItemSlot(8);
        }

        public override void Tick(SimulationWorld world)
        {
            if (_smelting)
            {
                _progress++;
                if (_progress < SmeltTicks)
                    return;

                if (Output.CanAccept(Recipe.OutputItemId, Recipe.OutputCount))
                {
                    Output.Insert(Recipe.OutputItemId, Recipe.OutputCount);
                    _smelting = false;
                    _progress = 0;
                }
                return;
            }

            if (Input.Count >= Recipe.InputCount)
            {
                Input.Extract(Recipe.InputItemId, Recipe.InputCount);
                _smelting = true;
                _progress = 0;
            }
        }
    }
}
