using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PathfindingVisualizer.Core.Models
{
    public readonly record struct Position(int Row, int Col)
    {
        public static Position operator +(Position a, Position b) => new(a.Row + b.Row, a.Col + b.Col);
    }
}
