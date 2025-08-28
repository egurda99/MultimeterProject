using UnityEngine;

namespace MultiTimerProject
{
    [CreateAssetMenu(
        fileName = "MultimeterConfig",
        menuName = "SO/New Config Multimeter"
    )]
    public sealed class MultimeterConfig : ScriptableObject
    {
        [SerializeField] private float _resistance; // R
        [SerializeField] private float _power; // P

        public float Resistance => _resistance;

        public float Power => _power;
    }
}
