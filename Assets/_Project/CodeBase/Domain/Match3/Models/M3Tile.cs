namespace CodeBase.Domain.Match3.Models
{
    public class M3Tile
    {
        public readonly M3Shape shape;

        public M3Tile(M3Shape shape)
        {
            this.shape = shape;
        }
        public bool CheckMatchedWith(M3Tile other) => shape == other.shape;
    }
}