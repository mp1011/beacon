namespace Beacon.Web.Tests.Commands.Content;

/// <summary>Loads the enemy types embedded in the web assembly. No browser or raylib call is involved.</summary>
public class LoadEnemyTypesTests
{
    [Fact]
    public void EveryRegisteredTypeGetsATemplateWithItsSheetAndStats()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();

        provider.GetRequiredService<LoadEnemyTypes>().Execute();

        var registry = provider.GetRequiredService<EnemyTypeRegistry>();
        var templates = provider.GetRequiredService<EnemyTemplates>();
        Assert.NotEmpty(registry.Types);
        foreach (var type in registry.Types)
        {
            var template = templates.Find(type.Name);
            Assert.NotEmpty(template.Sheets);
            Assert.Equal(expected: type.ImageFile, actual: template.Sheets[0].Image);
            using var image = provider.GetRequiredService<OpenEmbeddedResource>().Execute(type.ImageFile);
            Assert.True(image.Length > 0);
        }
    }

    [Fact]
    public void ASpawnedEnemyHasItsTypesHealthAndAFittedBox()
    {
        using var provider = new ServiceCollection().AddBeaconCore().AddBeaconWeb().BuildServiceProvider();
        provider.GetRequiredService<LoadEnemyTypes>().Execute();
        var roster = provider.GetRequiredService<EnemyRoster>();

        foreach (var type in provider.GetRequiredService<EnemyTypeRegistry>().Types)
        {
            provider.GetRequiredService<EnemyTemplates>().Find(type.Name).Spawn(
                roster: roster,
                tile: new TileCoordinate(X: 0, Y: 0),
                placeOnTile: new Beacon.Core.Commands.Level.PlaceOnTile()
            );
        }

        Assert.All(
            collection: roster.All,
            action: enemy =>
            {
                Assert.True(enemy.MaxHealth > 0);
                Assert.Equal(expected: enemy.MaxHealth, actual: enemy.Health);
                Assert.True(enemy.Width > 0);
            }
        );
    }
}
