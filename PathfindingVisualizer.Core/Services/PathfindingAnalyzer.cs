using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PathfindingVisualizer.Core.Interfaces;
using PathfindingVisualizer.Core.Models;

namespace PathfindingVisualizer.Core.Services
{
    public static class PathfindingAnalyzer
    {
        public static (PathfindingResult Result, List<SearchStep> Steps) Run(IPathfinder algorithm, Grid grid, bool allowDiagonal)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var steps = algorithm.FindPath(grid, allowDiagonal).ToList(); // ОДИН прохід тут
            stopwatch.Stop();

            int cellsChecked = steps.Count(s => s.Type == StepType.Visited);
            int pathLength = steps.Count(s => s.Type == StepType.Path);

            var result = new PathfindingResult(cellsChecked, pathLength, stopwatch.Elapsed.TotalMilliseconds, pathLength > 0);

            return (result, steps);
        }
    }
}
