using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PathfindingVisualizer.Core.Models;

namespace PathfindingVisualizer.Core.Interfaces
{
    public interface IPathfinder
    {
        IEnumerable<SearchStep> FindPath(Grid grid, bool allowDiagonal);
    }
}
