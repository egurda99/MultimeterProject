namespace MultiTimerProject
{
    public sealed class VoltageACCalculator : IModeCalculator
    {
        public float Calculate(float resistance, float power)
        {
            return 0.01f;
        }
    }
}