using UnityEngine;

namespace MultiTimerProject
{
    [CreateAssetMenu(
        fileName = "SwitcherModeAnglesConfig",
        menuName = "SO/New Config SwitcherModeAngles"
    )]
    public sealed class SwitcherModeAnglesConfig : ScriptableObject
    {
        [SerializeField] private SwitcherAngleHolder[] _switcherAngleHolders;

        public SwitcherAngleHolder[] SwitcherAngleHolders => _switcherAngleHolders;
    }
}