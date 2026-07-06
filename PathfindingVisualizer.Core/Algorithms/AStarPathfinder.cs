using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PathfindingVisualizer.Core.Interfaces;
using PathfindingVisualizer.Core.Models;

namespace PathfindingVisualizer.Core.Algorithms
{
    public class AStarPathfinder : IPathfinder
    {
        public IEnumerable<SearchStep> FindPath(Grid grid, bool allowDiagonal)
        {
            var cameFrom = new Dictionary<Position, Position>();
            Dictionary<Position, int> _costSoFar = new Dictionary<Position, int>();
            _costSoFar[grid.Start] = 0;
            PriorityQueue<Position, int> priorityQueue = new PriorityQueue<Position, int>();

            priorityQueue.Enqueue(grid.Start, priority: Heuristic(grid.Start, grid.Finish));

            while (priorityQueue.Count > 0)
            {
                priorityQueue.TryDequeue(out var curr, out var priority);

                if (priority != _costSoFar[curr] + Heuristic(curr, grid.Finish))
                {
                    continue;
                }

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
                    var newCost = _costSoFar[curr] + neighbor.Weight;

                    if (!_costSoFar.TryGetValue(neighbor.Position, out int existingCost) || newCost < existingCost)
                    {
                        _costSoFar[neighbor.Position] = newCost;
                        cameFrom[neighbor.Position] = curr;
                        priorityQueue.Enqueue(neighbor.Position, newCost+Heuristic(neighbor.Position, grid.Finish));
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
