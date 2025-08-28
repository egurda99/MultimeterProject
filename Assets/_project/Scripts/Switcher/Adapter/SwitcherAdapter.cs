using System;

namespace MultiTimerProject
{
    public sealed class SwitcherAdapter : IDisposable
    {
        private readonly SwitcherView _switcherView;

        private readonly SwitcherSystem _switcherSystem;
        private bool _isActive;

        public SwitcherAdapter(SwitcherView switcherView, SwitcherSystem switcherSystem)
        {
            _switcherView = switcherView;
            _switcherSystem = switcherSystem;

            _switcherSystem.OnModeChanged += OnModeChanged;

            _switcherView.OnMouseEntered += OnMouseEnter;
            _switcherView.OnMouseExited += OnMouseExit;
        }

        private void OnMouseEnter()
        {
            _isActive = true;
            _switcherView.SetHighlight(true);
        }

        private void OnMouseExit()
        {
            _isActive = false;
            _switcherView.SetHighlight(false);
        }

        public void OnScrollUp()
        {
            if (_isActive)
                _switcherSystem.Next();
        }

        public void OnScrollDown()
        {
            if (_isActive)
                _switcherSystem.Previous();
        }

        private void OnModeChanged(SwitcherMode mode, float angle)
        {
            _switcherView.SetRotation(angle);
        }

        public void Dispose()
        {
            _switcherSystem.OnModeChanged -= OnModeChanged;
            _switcherView.OnMouseEntered -= OnMouseEnter;
            _switcherView.OnMouseExited -= OnMouseExit;
        }
    }
}
