namespace ZooWorld.Core.Randomness
{
    public interface IRandom
    {
        float NextValue();

        IRandom Fork();
    }
}
