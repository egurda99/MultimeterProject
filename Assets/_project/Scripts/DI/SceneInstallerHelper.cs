using MultiTimerProject;
using UnityEngine;

namespace _project.Scripts.DI
{
    public sealed class SceneInstallerHelper : MonoBehaviour
    {
        [SerializeField] private SwitcherAngleHolder[] _switcherAngleHolders;
        [SerializeField] private SwitcherView _switcherView;
        [SerializeField] private MultimeterConfig _multimeterConfig;
        [SerializeField] private ValueView _multimeterView;

        public ValueView MultimeterView => _multimeterView;

        public MultimeterConfig MultimeterConfig => _multimeterConfig;


        public SwitcherView SwitcherView => _switcherView;

        public SwitcherAngleHolder[] SwitcherAngleHolders => _switcherAngleHolders;
    }
}
