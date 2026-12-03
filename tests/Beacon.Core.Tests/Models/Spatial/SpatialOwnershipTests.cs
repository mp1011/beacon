using Beacon.Core.Models.Spatial;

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
        Assert.All(properties, property => Assert.False(property.CanWrite, $"{property.DeclaringType}.{property.Name} has a setter"));
    }
}
