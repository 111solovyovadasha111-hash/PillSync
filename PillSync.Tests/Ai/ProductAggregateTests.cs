using PillSync.Ai;
using PillSync.Ai.Dto;
using PillSync.Models;
namespace PillSync.Tests.Ai;

public class ProductAggregateTests
{
    private static ProductFinding F(ProductVerdict v) => new("Препарат", v, null, null);

    [Fact]
    public void Empty_list_is_unknown()
        => Assert.Equal(ProductVerdict.Unknown,
            ProductCheckService.Aggregate(new List<ProductFinding>()));

    [Theory]
    [InlineData(new[] { ProductVerdict.Forbidden, ProductVerdict.Allowed }, ProductVerdict.Forbidden)]
    [InlineData(new[] { ProductVerdict.Unknown, ProductVerdict.Limited }, ProductVerdict.Unknown)]
    [InlineData(new[] { ProductVerdict.Unknown, ProductVerdict.Allowed }, ProductVerdict.Unknown)]
    [InlineData(new[] { ProductVerdict.Limited, ProductVerdict.Allowed }, ProductVerdict.Limited)]
    [InlineData(new[] { ProductVerdict.Allowed }, ProductVerdict.Allowed)]
    public void Worst_verdict_wins(ProductVerdict[] verdicts, ProductVerdict expected)
        => Assert.Equal(expected,
            ProductCheckService.Aggregate(verdicts.Select(F).ToList()));
}