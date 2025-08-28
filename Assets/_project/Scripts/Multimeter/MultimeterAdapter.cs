using System;

namespace MultiTimerProject
{
    public sealed class MultimeterAdapter : IDisposable
    {
        private readonly ValueView _valueView;

        private readonly MultimeterSystem _system;

        public MultimeterAdapter(ValueView valueView, MultimeterSystem system)
        {
            _valueView = valueView;
            _system = system;

            _system.OnActiveModeChanged += OnActiveModeChanged;
            OnActiveModeChanged(_system.CurrentMode);
        }

        private void OnActiveModeChanged(SwitcherMode mode)
        {
            var value = Format(_system.GetValue(mode));
            _valueView.SetValueText(value);
        }

        private string Format(float value)
        {
            return value.ToString("F2");
        }

        public void Dispose()
        {
            _system.OnActiveModeChanged -= OnActiveModeChanged;
        }
    }
}
