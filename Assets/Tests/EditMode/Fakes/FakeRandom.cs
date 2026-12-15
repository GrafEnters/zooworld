using ZooWorld.Core.Randomness;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public sealed class FakeRandom : IRandom
    {
        private readonly float _value;

        public FakeRandom(float value)
        {
            _value = value;
        }

        public float NextValue()
        {
            return _value;
        }

        public IRandom Fork()
        {
            return new FakeRandom(_value);
        }
    }
}
