using System;
using System.Collections.Generic;

namespace MultiTimerProject
{
    public sealed class MultimeterSystem
    {
        private readonly float _resistance;
        private readonly float _power;

        private readonly Dictionary<SwitcherMode, IModeCalculator> _calculators;
        private readonly Dictionary<SwitcherMode, float> _values;
        private SwitcherMode _currentMode;

        public SwitcherMode CurrentMode => _currentMode;

        public event Action<SwitcherMode> OnActiveModeChanged;

        public MultimeterSystem(MultimeterConfig config)
        {
            _resistance = config.Resistance;
            _power = config.Power;

            _calculators = new Dictionary<SwitcherMode, IModeCalculator>
            {
                { SwitcherMode.Neutral, new NeutralCalculator() },
                { SwitcherMode.Resistance, new ResistanceCalculator() },
                { SwitcherMode.CurrentStrength, new CurrentStrengthCalculator() },
                { SwitcherMode.VoltageDC, new VoltageDCCalculator() },
                { SwitcherMode.VoltageAC, new VoltageACCalculator() }
            };

            _values = new Dictionary<SwitcherMode, float>();

            foreach (var kvp in _calculators)
            {
                var value = kvp.Value.Calculate(_resistance, _power);
                _values[kvp.Key] = value;
            }
        }

        public void SetActiveMode(SwitcherMode mode)
        {
            if (mode == _currentMode)
                return;

            _currentMode = mode;
            OnActiveModeChanged?.Invoke(mode);
        }


        public float GetValue(SwitcherMode mode)
        {
            return _values[mode];
        }
    }
}
