using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PathfindingVisualizer.Core.Models
{
    public class Grid
    {
        private readonly Cell[,] _cells;

        public int Rows { get; }
        public int Cols { get; }
        public Position Start { get; private set; }
        public Position Finish { get; private set; }

        private static readonly Position[] OrthogonalDirections =
        {
            new Position(-1, 0), // up
            new Position(1, 0),  // down
            new Position(0, -1), // left
            new Position(0, 1)   // right
        };

        private static readonly Position[] Diagonal =
        {
            new Position(-1, -1), // upLeft
            new Position(-1, 1),  // upRight
            new Position(1, -1), // downLeft
            new Position(1, 1)   // downRight
        };

        public Grid(int row, int cols)
        {
            _cells = new Cell[row, cols];
            Rows = row;
            Cols = cols;
            InitializeGrid(row, cols);
        }

        private void InitializeGrid(int row, int cols)
        {
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    _cells[i, j] = new Cell(new Position(i, j));
                }
            }

            Start = new Position(0, 0);
            _cells[Start.Row, Start.Col].CellType = CellType.Start;

            Finish = new Position(row - 1, cols - 1);
            _cells[Finish.Row, Finish.Col].CellType = CellType.Finish;
        }

        public bool IsInBounds(Position pos)
        {
            return pos.Row >= 0 && pos.Row <= Rows-1 && pos.Col >= 0 && pos.Col <= Cols-1;
        }

        public Cell GetCell(Position pos)
        {
            if (!IsInBounds(pos))
            {
                throw new ArgumentOutOfRangeException(nameof(pos), $"Position {pos} is out of grid bounds.");
            }
            return _cells[pos.Row, pos.Col];
        }

        public void SetCellType(Position pos, CellType type)
        {
            if (pos == Start || pos == Finish)
            {
                return;
            }

            if (type == CellType.Start)
            {
                _cells[Start.Row, Start.Col].CellType = CellType.Empty;
                Start = pos;
            }
            else if (type == CellType.Finish)
            {
                _cells[Finish.Row, Finish.Col].CellType = CellType.Empty;
                Finish = pos;
            }

            GetCell(pos).CellType = type;
        }

        public IEnumerable<Cell> GetNeighbors(Position pos, bool allowDiagonal)
        {
            foreach(Position dir in OrthogonalDirections)
            {
                Position neighborPos = pos + dir;

                if (!IsInBounds(neighborPos))
                    continue;

                Cell neighborCell = GetCell(neighborPos);
                if(neighborCell.CellType == CellType.Wall)
                    continue;

                yield return neighborCell;
            }

            if (allowDiagonal)
            {
                foreach(Position dir in Diagonal)
                {
                    Position neighborPos = pos+dir;

                    if (!IsInBounds(neighborPos))
                        continue;

                    Cell neighborCell = GetCell(neighborPos);
                    if (neighborCell.CellType == CellType.Wall)
                        continue;

                    Position ortho1 = pos + new Position(dir.Row, 0); 
                    Position ortho2 = pos + new Position(0, dir.Col);

                    if ((IsInBounds(ortho1) && GetCell(ortho1).CellType == CellType.Wall)
                        && IsInBounds(ortho2) && GetCell(ortho2).CellType == CellType.Wall)
                    {
                        continue;
                    }

                    yield return neighborCell;
                }
            }
        }

        public IEnumerable<Cell> GetAllCells()
        {
            foreach (var cell in _cells)
                yield return cell;
        }

        public void ResetVisualization()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    _cells[i, j].VisualizationState = VisualizationState.None;
                }
            }
        }

        public void ClearWalls()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    if (_cells[i, j].CellType == CellType.Wall)
                    {
                        _cells[i, j].CellType = CellType.Empty;
                    }
                }
            }
        }
    }
}
