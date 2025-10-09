using System.Collections.Generic;
using CodeBase.Domain.DataStructures.Graph;
using CodeBase.Domain.Match3.Models;

namespace CodeBase.Domain.Match3.Services
{
    public class MatchSearchService
    {
        private readonly int _minMatchCount;
        private readonly Graph<M3TileNode<M3Tile>, M3Tile> _grid;
        private readonly M3TileAxis[] _matchDirections;
        private readonly List<M3Tile> _matchesBuffer = new List<M3Tile>();
        private readonly Queue<M3TileNode<M3Tile>> _searchQueue = new Queue<M3TileNode<M3Tile>>();
        private readonly HashSet<IGraphNode<M3Tile>> _nodesVisited = new HashSet<IGraphNode<M3Tile>>();

        public MatchSearchService(Graph<M3TileNode<M3Tile>, M3Tile> grid, M3TileAxis[] matchDirections, int minMatchCount)
        {
            _grid = grid;
            _matchDirections = matchDirections;
            _minMatchCount = minMatchCount;
        }

        public void SearchMatches(List<M3Tile> matches)
        {
            foreach (var tile in _grid.GetAll())
            foreach (var dir in _matchDirections)
                SearchMatchesFor(tile, matches, dir);
        }

        private void SearchMatchesFor(M3TileNode<M3Tile> root, List<M3Tile> matches, M3TileAxis dir)
        {
            int matchCounter = 0;
            _searchQueue.Enqueue(root);
            while (_searchQueue.Count > 0)
            {
                var node = _searchQueue.Dequeue();
                if (!node.value.CheckMatchedWith(root.value))
                {
                    if (matchCounter >= _minMatchCount)
                        matches.AddRange(_matchesBuffer);

                    _matchesBuffer.Clear();
                    matchCounter = 0;
                    continue;
                }
                
                if (_nodesVisited.Add(node) == false) 
                    continue;
                
                matchCounter++;
                _matchesBuffer.Add(node.value);

                List<GraphEdge<M3Tile>> edges = node.GetEdgesBy(dir);
                foreach (var edge in edges)
                {
                    if (!_nodesVisited.Contains(edge.neighbour))
                        _searchQueue.Enqueue((M3TileNode<M3Tile>) edge.neighbour);
                }
            }
            _matchesBuffer.Clear();
            _nodesVisited.Clear();
        }
    }
}