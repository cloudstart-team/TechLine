namespace TechLine.Sim
{
    public enum Direction
    {
        North,
        East,
        South,
        West
    }

    public static class Directions
    {
        public static int OffsetX(Direction direction)
        {
            switch (direction)
            {
                case Direction.East: return 1;
                case Direction.West: return -1;
                default: return 0;
            }
        }

        public static int OffsetY(Direction direction)
        {
            switch (direction)
            {
                case Direction.North: return 1;
                case Direction.South: return -1;
                default: return 0;
            }
        }

        public static Direction Opposite(Direction direction)
        {
            return (Direction)(((int)direction + 2) % 4);
        }

        public static Direction RotateClockwise(Direction direction)
        {
            return (Direction)(((int)direction + 1) % 4);
        }
    }
}
