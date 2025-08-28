using UnityEngine;

namespace MultiTimerProject
{
    public sealed class VoltageDCCalculator : IModeCalculator
    {
        public float Calculate(float resistance, float power)
        {
            return Mathf.Sqrt(power * resistance);
        }
    }
}
