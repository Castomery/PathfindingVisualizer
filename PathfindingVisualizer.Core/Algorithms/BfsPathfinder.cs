using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PathfindingVisualizer.Core.Interfaces;
using PathfindingVisualizer.Core.Models;

namespace PathfindingVisualizer.Core.Algorithms
{
    public class BfsPathfinder : IPathfinder
    {
        public IEnumerable<SearchStep> FindPath(Grid grid, bool allowDiagonal)
        {
            var queue = new Queue<Position>();
            var visited = new HashSet<Position>();
            var cameFrom = new Dictionary<Position, Position>();

            queue.Enqueue(grid.Start);
            visited.Add(grid.Start);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return new SearchStep(current, StepType.Visited);

                if(current == grid.Finish)
                {
                    foreach(var pathStep in ReconstructPath(cameFrom, grid.Start, grid.Finish))
                    {
                        yield return new SearchStep(pathStep, StepType.Path);
                    }
                    yield break;
                }

                foreach(var neighbor in grid.GetNeighbors(current, allowDiagonal))
                {
                    if (!visited.Contains(neighbor.Position))
                    {
                        visited.Add(neighbor.Position);
                        cameFrom[neighbor.Position] = current;
                        queue.Enqueue(neighbor.Position);

                        yield return new SearchStep(neighbor.Position, StepType.Frontier);
                    }
                }
            }
        }

        private IEnumerable<Position> ReconstructPath(Dictionary<Position, Position> cameFrom, Position start, Position finish)
        {
            List<Position> path = new List<Position>();
            var current = finish;

            while(current != start)
            {
                path.Add(current);
                current = cameFrom[current];
            }

            path.Add(start);
            path.Reverse();
            return path;
        }
    }
}
