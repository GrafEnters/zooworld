using System;

namespace ZooWorld.Core.Randomness
{
    public sealed class SeededRandom : IRandom
    {
        public SeededRandom(int seed) => throw new NotImplementedException();

        public float NextValue() => throw new NotImplementedException();

        public IRandom Fork() => throw new NotImplementedException();
    }
}
