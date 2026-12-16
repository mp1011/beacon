namespace Beacon.Core.Tests.Integration;

/// <summary>A stomp's damage against the Dark Level's defense, for every kind of enemy that can be stomped.</summary>
public class StompDefenseTests
{
    private const int StompDamage = 5;

    private readonly Player _player = new() { StompDamage = StompDamage };

    /// <summary>Has the player come down on a fresh enemy of the kind, and stomps it.</summary>
    private IEnemy Stomp(string kind, float multiplier, int? health = null)
    {
        var damage = TestDamage.Scaled(multiplier);
        if (kind == EnemyKinds.Orc)
        {
            var orc = new Orc { Position = { X = 100, Y = 100 } };
            orc.Health = health ?? orc.MaxHealth;
            ComeDownOn(enemy: orc, depth: 0); // it rests on the orc's head
            new StompEnemy(_player, damageEnemy: damage).Execute(orc);
            return orc;
        }

        var jawBat = new JawBat { Position = { X = 100, Y = 100 } };
        jawBat.Health = health ?? jawBat.MaxHealth;
        ComeDownOn(enemy: jawBat, depth: 1); // its feet have just passed the top
        new StompJawBat(_player, damageEnemy: damage).Execute(jawBat);
        return jawBat;
    }

    private void ComeDownOn(IEnemy enemy, int depth)
    {
        _player.BoxLeft = enemy.BoxCentreX - _player.Width / 2;
        _player.BoxTop = enemy.BoxTop - _player.Height + depth;
        _player.Velocity.Y = 2 * IMovable.SubpixelsPerPixel;
    }

    [Theory]
    [InlineData(EnemyKinds.Orc, 2f, 10)]
    [InlineData(EnemyKinds.Orc, 0.5f, 3)]
    [InlineData(EnemyKinds.Orc, 0f, 0)]
    [InlineData(EnemyKinds.JawBat, 2f, 10)]
    [InlineData(EnemyKinds.JawBat, 0.5f, 3)]
    [InlineData(EnemyKinds.JawBat, 0f, 0)]
    public void AStompsDamageIsScaledWhereTheEnemyStands(string kind, float multiplier, int deducted)
    {
        var enemy = Stomp(kind, multiplier);

        Assert.Equal(expected: enemy.MaxHealth - deducted, actual: enemy.Health);
    }

    [Theory]
    [InlineData(EnemyKinds.Orc)]
    [InlineData(EnemyKinds.JawBat)]
    public void AnAbsorbedStompCannotKillButStillFlashes(string kind)
    {
        var enemy = Stomp(kind, multiplier: 0, health: 1);

        Assert.Equal(
            expected: (1, ActorSprite.HurtFlashSteps),
            actual: (enemy.Health, enemy.Sprite.HurtFlashStepsLeft)
        );
    }
}
