using System.Collections.Generic;
using CodeBase.Domain.DataStructures.Graph;

namespace CodeBase.Domain.Match3.Models
{
    public class M3TileNode<TileParams> : IGraphNode<TileParams>
    {
        public TileParams value { get; }
        public List<GraphEdge<TileParams>> edges => _edges;
        
        private readonly List<GraphEdge<TileParams>> _edges = new List<GraphEdge<TileParams>>();
    
        public M3TileNode(TileParams value)
        {
            this.value = value;
        }
        
        public void Connect(GraphEdge<TileParams> edge) => _edges.Add(edge);

        public List<GraphEdge<TileParams>> GetEdgesBy(M3TileAxis axis) =>
            _edges.FindAll(edge => edge.weight == (int)axis);
    }
}