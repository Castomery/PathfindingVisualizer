using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PathfindingVisualizer.Core.Interfaces;
using PathfindingVisualizer.Core.Models;

namespace PathfindingVisualizer.Core.Algorithms
{
    public class GreedyBestFirstPathfinder : IPathfinder
    {
        public IEnumerable<SearchStep> FindPath(Grid grid, bool allowDiagonal)
        {
            var cameFrom = new Dictionary<Position, Position>();
            var visited = new HashSet<Position> { grid.Start };
            PriorityQueue<Position, int> priorityQueue = new PriorityQueue<Position, int>();

            priorityQueue.Enqueue(grid.Start, priority: Heuristic(grid.Start, grid.Finish));

            while (priorityQueue.Count > 0)
            {
                var curr = priorityQueue.Dequeue();

                yield return new SearchStep(curr, StepType.Visited);

                if (curr == grid.Finish)
                {
                    foreach (var pathStep in ReconstructPath(cameFrom, grid.Start, grid.Finish))
                    {
                        yield return new SearchStep(pathStep, StepType.Path);
                    }
                    yield break;
                }

                foreach (var neighbor in grid.GetNeighbors(curr, allowDiagonal))
                {
                    if (!visited.Contains(neighbor.Position))
                    {
                        visited.Add(neighbor.Position);
                        cameFrom[neighbor.Position] = curr;
                        priorityQueue.Enqueue(neighbor.Position, Heuristic(neighbor.Position, grid.Finish));
                        yield return new SearchStep(neighbor.Position, StepType.Frontier);
                    }
                }
            }
        }

        private IEnumerable<Position> ReconstructPath(Dictionary<Position, Position> cameFrom, Position start, Position finish)
        {
            List<Position> path = new List<Position>();
            var current = finish;

            while (current != start)
            {
                path.Add(current);
                current = cameFrom[current];
            }

            path.Add(start);
            path.Reverse();
            return path;
        }

        private int Heuristic(Position a, Position b)
        {
            return Math.Abs(a.Row - b.Row) + Math.Abs(a.Col - b.Col);
        }
    }
}
