using UnityEngine;

namespace MultiTimerProject
{
    public sealed class CurrentStrengthCalculator : IModeCalculator
    {
        public float Calculate(float resistance, float power)
        {
            return Mathf.Sqrt(power / resistance);
        }
    }
}
