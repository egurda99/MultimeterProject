using System;
using Zenject;

namespace MultiTimerProject
{
    public sealed class SwitcherSystem : IInitializable
    {
        private readonly SwitcherAngleHolder[] _holders;
        private int _currentIndex;
        private readonly MultimeterSystem _multimeterSystem;

        private SwitcherMode CurrentMode => _holders[_currentIndex].SwitcherMode;

        private float CurrentAngle => _holders[_currentIndex].Angle;

        public event Action<SwitcherMode, float> OnModeChanged;

        public SwitcherSystem(SwitcherModeAnglesConfig config, MultimeterSystem multimeterSystem)
        {
            _multimeterSystem = multimeterSystem;
            _holders = config.SwitcherAngleHolders;
            _currentIndex = 0;
        }

        public void Initialize()
        {
            NotifyChanged();
        }

        public void Next()
        {
            _currentIndex = (_currentIndex + 1) % _holders.Length;
            NotifyChanged();
        }

        public void Previous()
        {
            _currentIndex = (_currentIndex - 1 + _holders.Length) % _holders.Length;
            NotifyChanged();
        }

        private void NotifyChanged()
        {
            _multimeterSystem.SetActiveMode(CurrentMode);
            OnModeChanged?.Invoke(CurrentMode, CurrentAngle);
        }
    }
}
