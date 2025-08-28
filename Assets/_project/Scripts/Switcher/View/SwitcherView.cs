using System;
using UnityEngine;

namespace MultiTimerProject
{
    public sealed class SwitcherView : MonoBehaviour
    {
        [SerializeField] private Renderer _backgroundRenderer;

        [SerializeField] private Material _highlightMaterial;
        [SerializeField] private Material _normalMaterial;


        public event Action OnMouseEntered;
        public event Action OnMouseExited;

        private void Awake()
        {
            SetHighlight(false);
        }

        private void OnMouseEnter()
        {
            OnMouseEntered?.Invoke();
        }

        private void OnMouseExit()
        {
            OnMouseExited?.Invoke();
        }

        public void SetHighlight(bool state)
        {
            if (state)
            {
                _backgroundRenderer.material = _highlightMaterial;
            }

            else
            {
                _backgroundRenderer.material = _normalMaterial;
            }
        }

        public void SetRotation(float angle)
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
