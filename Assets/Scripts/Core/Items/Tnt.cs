namespace Blast.Core
{
    public sealed class Tnt : SpecialItem
    {
        private const int Radius = 2; // 5x5

        public override ItemKind Kind => ItemKind.Tnt;

        public override IExplosion CreateExplosion() => new AreaExplosion(ExplosionKind.Tnt, Radius);
    }
}