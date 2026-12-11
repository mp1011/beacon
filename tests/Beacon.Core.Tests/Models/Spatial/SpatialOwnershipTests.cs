namespace Beacon.Core.Tests.Models.Spatial;

public class SpatialOwnershipTests
{
    [Fact]
    public void AVectorOrTheModelHoldingItCannotBeAssignedWhole()
    {
        Type[] owned = [typeof(IntVector), typeof(SByteVector), typeof(Motion), typeof(Collision)];

        var properties = typeof(IntVector).Assembly.GetTypes()
            .SelectMany(type => type.GetProperties())
            .Where(property => owned.Contains(property.PropertyType))
            .ToList();

        Assert.NotEmpty(properties);
        Assert.All(
            collection: properties,
            action: property => Assert.False(
                condition: property.CanWrite,
                userMessage: $"{property.DeclaringType}.{property.Name} has a setter"
            )
        );
    }
}
