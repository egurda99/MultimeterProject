using System;

namespace MultiTimerProject
{
    public sealed class WorkModeViewAdapter : IDisposable
    {
        private readonly ValueView _view;

        private readonly MultimeterSystem _system;
        private readonly SwitcherMode _currentMode;


        public WorkModeViewAdapter(ValueView view, MultimeterSystem system, SwitcherMode currentMode)
        {
            _view = view;
            _system = system;
            _currentMode = currentMode;
            _system.OnActiveModeChanged += OnActiveModeChanged;

            OnActiveModeChanged(_system.CurrentMode);
        }

        private void OnActiveModeChanged(SwitcherMode mode)
        {
            if (mode != _currentMode)
            {
                _view.SetValueText(GetUnit(_currentMode) + " " + 0);
            }

            else
            {
                _view.SetValueText(GetUnit(_currentMode) + " " + Format(_system.GetValue(_currentMode)));
            }
        }

        private string Format(float value)
        {
            return value.ToString("F2");
        }

        private string GetUnit(SwitcherMode mode)
        {
            return mode switch
            {
                SwitcherMode.Resistance => "\u03a9",
                SwitcherMode.CurrentStrength => "A",
                SwitcherMode.VoltageDC => "V",
                SwitcherMode.VoltageAC => "~",
                _ => string.Empty
            };
        }

        public void Dispose()
        {
            _system.OnActiveModeChanged -= OnActiveModeChanged;
        }
    }
}
