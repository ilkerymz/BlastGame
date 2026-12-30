using System;

namespace Blast.Core
{
    public interface IRandom
    {
        int Next(int maxExclusive);
    }

    public sealed class SystemRandom : IRandom
    {
        private readonly Random _random;

        public SystemRandom() => _random = new Random();
        public SystemRandom(int seed) => _random = new Random(seed);

        public int Next(int maxExclusive) => _random.Next(maxExclusive);
    }
}