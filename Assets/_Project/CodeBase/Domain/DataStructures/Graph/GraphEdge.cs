namespace CodeBase.Domain.DataStructures.Graph
{
    public class GraphEdge<TNodePayload>
    {
        public readonly int weight;
        public readonly IGraphNode<TNodePayload> neighbour;

        public GraphEdge(IGraphNode<TNodePayload> neighbour, int weight)
        {
            this.neighbour = neighbour;
            this.weight = weight;
        }
    }
}