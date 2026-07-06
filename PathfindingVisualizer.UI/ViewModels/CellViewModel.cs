using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using CommunityToolkit.Mvvm.ComponentModel;
using PathfindingVisualizer.Core.Models;

namespace PathfindingVisualizer.UI.ViewModels
{
    public partial class CellViewModel : ObservableObject
    {
        public Cell Cell { get; }

        public CellViewModel(Cell cell)
        {
            Cell = cell;
        }

        public Brush CellBrush => MapToColor(Cell.CellType, Cell.VisualizationState, Cell.Weight);

        private Brush MapToColor(CellType type, VisualizationState state, int weight)
        {
            if (type == CellType.Start) return Brushes.Green;
            if (type == CellType.Finish) return Brushes.Red;
            if (type == CellType.Wall) return Brushes.Black;

            if (state == VisualizationState.Frontier) return Brushes.Yellow;
            if (state == VisualizationState.Visited) return Brushes.Blue;
            if (state == VisualizationState.Path) return Brushes.LightYellow;

            return weight switch
            {
                1 => Brushes.White,      
                3 => Brushes.SandyBrown,  
                5 => Brushes.LightBlue,  
                _ => Brushes.White
            };
        }

        public void NotifyStateChanged()
        {
            OnPropertyChanged(nameof(CellBrush));
        }
    }
}
