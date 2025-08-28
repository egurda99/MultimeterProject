using System;
using UnityEngine;

namespace MultiTimerProject
{
    [Serializable]
    public sealed class SwitcherAngleHolder
    {
        [SerializeField] private SwitcherMode _switcherMode;
        [SerializeField] private float _angle;

        public SwitcherMode SwitcherMode => _switcherMode;

        public float Angle => _angle;
    }
}
