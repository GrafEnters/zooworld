using System;

namespace ZooWorld.Core.Randomness
{
    public sealed class SeededRandom : IRandom
    {
        private const int StepsExactInFloat = 1 << 24;

        private readonly Random _random;

        public SeededRandom(int seed)
        {
            _random = new Random(seed);
        }

        public float NextValue()
        {
            return _random.Next(StepsExactInFloat) / (float)StepsExactInFloat;
        }

        public IRandom Fork()
        {
            return new SeededRandom(_random.Next());
        }
    }
}
