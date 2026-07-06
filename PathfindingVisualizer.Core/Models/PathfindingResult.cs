using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PathfindingVisualizer.Core.Models
{
    public record PathfindingResult(int CellsChecked, int PathLength, double ElapsedMilliseconds, bool PathFound);
}
