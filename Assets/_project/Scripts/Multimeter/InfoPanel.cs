using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace MultiTimerProject
{
    public sealed class InfoPanel : MonoBehaviour
    {
        [SerializeField] private ValueView _valueViewPrefab;
        [SerializeField] private Transform _container;

        private readonly List<WorkModeViewAdapter> _adapters = new();

        private MultimeterSystem _system;

        [Inject]
        public void Construct(MultimeterSystem system)
        {
            _system = system;
            StartWork();
        }

        private void OnDestroy()
        {
            StopWork();
        }


        private void StartWork()
        {
            foreach (SwitcherMode mode in Enum.GetValues(typeof(SwitcherMode)))
            {
                if (mode == SwitcherMode.Neutral)
                    continue;

                var view = Instantiate(_valueViewPrefab, _container);

                var adapter = new WorkModeViewAdapter(view, _system, mode);
                _adapters.Add(adapter);
            }
        }


        private void StopWork()
        {
            foreach (var adapter in _adapters)
                adapter.Dispose();

            _adapters.Clear();
        }
    }
}
