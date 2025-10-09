using System.Collections.Generic;

namespace CodeBase.Domain.DataStructures.Graph
{
    public class Graph<TGraphNode, TNodePayload> where TGraphNode : IGraphNode<TNodePayload>
    {
        private readonly Dictionary<TNodePayload, TGraphNode> _graph = new();
    
        public TGraphNode this[TNodePayload val] => _graph[val];
    
        public void Connect(TNodePayload first, TNodePayload second, int weight)
        {
            if (_graph.TryGetValue(first, out var node) && _graph.TryGetValue(second, out var neighbour))
            {
                var edge = new GraphEdge<TNodePayload>(neighbour, weight);
                node.Connect(edge);
            }
        }
    
        public void Add(TGraphNode node) => _graph.TryAdd(node.value, node);
    
        public IReadOnlyCollection<TGraphNode> GetAll() => _graph.Values;
    }
}