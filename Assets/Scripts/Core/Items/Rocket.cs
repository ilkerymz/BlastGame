namespace Blast.Core
{
    public sealed class Rocket : SpecialItem
    {
        public RocketOrientation Orientation { get; }

        public override ItemKind Kind => ItemKind.Rocket;

        public Rocket(RocketOrientation orientation)
        {
            Orientation = orientation;
        }

        public override IExplosion CreateExplosion() => new RocketExplosion(Orientation);
    }
}