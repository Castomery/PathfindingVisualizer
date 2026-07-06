using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using PathfindingVisualizer.Core.Models;

namespace PathfindingVisualizer.UI.Services
{
    public class PathfindingPlayer
    {

        private readonly DispatcherTimer _timer;
        private IEnumerator<SearchStep>? _stepEnumerator;
        private readonly Action<SearchStep> _onStep;
        private int _stepsPerTick = 10;

        public PathfindingPlayer(Action<SearchStep> onStep) 
        {
            _onStep = onStep;
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16)
            };
            _timer.Tick += Timer_Tick;
        }

        public void Start(IEnumerable<SearchStep> steps)
        {
            _stepEnumerator = steps.GetEnumerator();
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (_stepEnumerator is null)
            {
                _timer.Stop();
                return;
            }

            for (int i = 0; i < _stepsPerTick; i++)
            {
                if (_stepEnumerator.MoveNext())
                {
                    _onStep?.Invoke(_stepEnumerator.Current);
                }
                else
                {
                    _timer.Stop();
                    return;
                }
            }
        }
    }
}
