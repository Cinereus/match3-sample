using System.Collections.Generic;

namespace CodeBase.Domain.DataStructures.Graph
{
    public interface IGraphNode<TNodePayload>
    {
        TNodePayload val { get; }
        List<GraphEdge<TNodePayload>> edges { get; }
        void Connect(GraphEdge<TNodePayload> edge);
    }
}