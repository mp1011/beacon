namespace Beacon.Core.Tests.Models.Actors;

public class EnemyKindsTests
{
    [Fact]
    public void NamesTheAnimationEachKindsEnemiesAreCreatedIn()
    {
        Assert.Equal(
            expected: new OrcTemplate().Create().Sprite.Animation,
            actual: EnemyKinds.StartAnimation(EnemyKinds.Orc)
        );
        Assert.Equal(
            expected: new JawBatTemplate().Create().Sprite.Animation,
            actual: EnemyKinds.StartAnimation(EnemyKinds.JawBat)
        );
        Assert.Equal(
            expected: new ScittertoothTemplate().Create().Sprite.Animation,
            actual: EnemyKinds.StartAnimation(EnemyKinds.Scittertooth)
        );
    }
}
