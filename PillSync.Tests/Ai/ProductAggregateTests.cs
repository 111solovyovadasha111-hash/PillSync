using FluentAssertions;
using Microsoft.AspNetCore.Routing;
using NUnit.Framework;
using PillSync.Ai;
using PillSync.Ai.Products;
using PillSync.Models;

namespace PillSync.Tests.Ai;

[TestFixture]
public class ProductAggregateTests
{
    private static ProductFinding F(ProductVerdict v) => new("Препарат", v, null, null);

    [Test]
    public void Empty_list_is_unknown()
        => ProductCheckService.Aggregate(new List<ProductFinding>())
            .Should().Be(ProductVerdict.Unknown);

    [TestCase(new[] { ProductVerdict.Forbidden, ProductVerdict.Allowed }, ProductVerdict.Forbidden)]
    [TestCase(new[] { ProductVerdict.Unknown, ProductVerdict.Limited }, ProductVerdict.Unknown)]
    [TestCase(new[] { ProductVerdict.Unknown, ProductVerdict.Allowed }, ProductVerdict.Unknown)]
    [TestCase(new[] { ProductVerdict.Limited, ProductVerdict.Allowed }, ProductVerdict.Limited)]
    [TestCase(new[] { ProductVerdict.Allowed }, ProductVerdict.Allowed)]
    public void Worst_verdict_wins(ProductVerdict[] verdicts, ProductVerdict expected)
        => ProductCheckService.Aggregate(verdicts.Select(F).ToList())
            .Should().Be(expected);
}