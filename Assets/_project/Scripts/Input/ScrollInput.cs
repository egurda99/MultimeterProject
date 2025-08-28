using System;
using UnityEngine;
using Zenject;

namespace MultiTimerProject
{
    public sealed class ScrollInput : ITickable
    {
        public event Action OnScrollUp;
        public event Action OnScrollDown;

        public void Tick()
        {
            var scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0f)
            {
                OnScrollUp?.Invoke();
            }
            else if (scroll < 0f)
            {
                OnScrollDown?.Invoke();
            }
        }
    }
}
