using System;

namespace MultiTimerProject
{
    public sealed class InputController : IDisposable
    {
        private readonly ScrollInput _scrollInput;
        private readonly SwitcherAdapter _switcherAdapter;


        public InputController(ScrollInput scrollInput, SwitcherAdapter switcherAdapter)
        {
            _scrollInput = scrollInput;
            _switcherAdapter = switcherAdapter;

            _scrollInput.OnScrollUp += OnScrolledUp;
            _scrollInput.OnScrollDown += OnScrolledDown;
        }

        private void OnScrolledDown()
        {
            _switcherAdapter.OnScrollDown();
        }

        private void OnScrolledUp()
        {
            _switcherAdapter.OnScrollUp();
        }

        public void Dispose()
        {
            _scrollInput.OnScrollUp -= OnScrolledUp;
            _scrollInput.OnScrollDown -= OnScrolledDown;
        }
    }
}