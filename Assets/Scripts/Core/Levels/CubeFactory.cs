using System;

namespace Blast.Core
{
    public sealed class CubeFactory
    {
        private static readonly int ColorCount = Enum.GetValues(typeof(CubeColor)).Length;

        private readonly IRandom _random;

        public CubeFactory(IRandom random)
        {
            _random = random;
        }

        public Cube CreateRandom() => new Cube((CubeColor)_random.Next(ColorCount));
    }
}