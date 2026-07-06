using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PathfindingVisualizer.Core.Models
{
    public class Cell
    {
        public Position Position { get; }
        public CellType CellType { get; set; } = CellType.Empty;
        public VisualizationState VisualizationState { get; set; } = VisualizationState.None;
        public int Weight { get; set; } = 1;

        public Cell(Position position)
        {
            Position = position;
        }
    }
}
