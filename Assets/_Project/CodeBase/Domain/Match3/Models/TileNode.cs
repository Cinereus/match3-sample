using System.Collections.Generic;
using CodeBase.Domain.DataStructures.Graph;

namespace CodeBase.Domain.Match3.Models
{
    public class TileNode<TileParams> : IGraphNode<TileParams>
    {
        public TileParams val { get; }
        public List<GraphEdge<TileParams>> edges => _edges;
        
        private readonly List<GraphEdge<TileParams>> _edges = new List<GraphEdge<TileParams>>();
    
        public TileNode(TileParams val)
        {
            this.val = val;
        }
        
        public void Connect(GraphEdge<TileParams> edge) => _edges.Add(edge);

        public List<GraphEdge<TileParams>> GetEdgesBy(TileAxis axis) =>
            _edges.FindAll(edge => edge.weight == (int)axis);
    }
}