using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PathfindingVisualizer.Core.Algorithms;
using PathfindingVisualizer.Core.Interfaces;
using PathfindingVisualizer.Core.Models;
using PathfindingVisualizer.Core.Services;
using PathfindingVisualizer.UI.Services;

namespace PathfindingVisualizer.UI.ViewModels
{
    public partial class GridViewModel : ObservableObject
    {
        private readonly Grid _grid;
        private readonly PathfindingPlayer _player;
        public ObservableCollection<CellViewModel> Cells { get; }
        private readonly Dictionary<Position, CellViewModel> _cellLookup;

        public int Rows => _grid.Rows;
        public int Columns => _grid.Cols;

        [ObservableProperty]
        private DrawMode _selectedMode = DrawMode.Wall;

        [ObservableProperty]
        private int _cellsChecked;

        [ObservableProperty]
        private int _pathLength;

        [ObservableProperty]
        private double _elapsedMilliseconds;

        [ObservableProperty]
        private bool _pathFound;


        public GridViewModel(int rows, int cols)
        {
            _grid = new Grid(rows, cols);
            Cells = new ObservableCollection<CellViewModel>();
            _cellLookup = new Dictionary<Position, CellViewModel>();

            IEnumerable<Cell> temp = _grid.GetAllCells();

            foreach (var cell in temp)
            {
                CellViewModel cellViewModel = new CellViewModel(cell);
                Cells.Add(cellViewModel);
                _cellLookup[cell.Position] = cellViewModel;
            }

            _player = new PathfindingPlayer(ApplyStep);
        }

        [RelayCommand]
        private void SetMode(DrawMode mode)
        {
            SelectedMode = mode;
        }

        [RelayCommand]
        private void CellClick(CellViewModel cell)
        {

            if (SelectedMode == DrawMode.Grass || SelectedMode == DrawMode.Water || SelectedMode == DrawMode.Sand)
            {
                if (cell.Cell.CellType != CellType.Empty)
                {
                    return;
                }

                cell.Cell.Weight = SelectedMode switch
                {
                    DrawMode.Grass => 1,
                    DrawMode.Sand => 3,
                    DrawMode.Water => 5,
                    _ => 1
                };

                cell.NotifyStateChanged();
                return;
            }

            CellType type = SelectedMode switch
            {
                DrawMode.Wall => CellType.Wall,
                DrawMode.Start => CellType.Start,
                DrawMode.Finish => CellType.Finish,
                DrawMode.Erase => CellType.Empty,
                _ => CellType.Empty
            };

            Position? previousSpecialPos = type switch
            {
                CellType.Start => _grid.Start,
                CellType.Finish => _grid.Finish,
                _ => null
            };

            _grid.SetCellType(cell.Cell.Position, type);

            if (SelectedMode == DrawMode.Erase)
            {
                cell.Cell.Weight = 1; 
            }

            cell.NotifyStateChanged();

            if (previousSpecialPos.HasValue && previousSpecialPos.Value != cell.Cell.Position)
            {
                _cellLookup[previousSpecialPos.Value].NotifyStateChanged();
            }
        }

        [RelayCommand]
        private void ClearMap()
        {
            _grid.ClearWalls();
            _grid.ResetVisualization();


            foreach (var cellViewModel in Cells)
            {
                cellViewModel.NotifyStateChanged();
            }
        }

        [RelayCommand]
        private void RunAlgorithm(IPathfinder algorithm)
        {
            _grid.ResetVisualization();
            foreach (var cellViewModel in Cells)
            {
                cellViewModel.NotifyStateChanged();
            }

            var (result, steps) = PathfindingAnalyzer.Run(algorithm, _grid, allowDiagonal: false);
            
            CellsChecked = result.CellsChecked;
            PathLength = result.PathLength;
            ElapsedMilliseconds = result.ElapsedMilliseconds;
            PathFound = result.PathFound;

            _player.Start(steps);
        }

        public void ApplyStep(SearchStep step)
        {
            var curr = _cellLookup[step.Position];


            curr.Cell.VisualizationState = step.Type switch
            {
                StepType.Visited => VisualizationState.Visited,
                StepType.Frontier => VisualizationState.Frontier,
                StepType.Path => VisualizationState.Path,
                _ => VisualizationState.None,
            };

            curr.NotifyStateChanged();

        }

    }

}
