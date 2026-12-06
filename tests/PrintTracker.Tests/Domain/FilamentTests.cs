using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Enums;
using PrintTracker.Domain.Events;
using PrintTracker.Tests.Domain.Builders;

namespace PrintTracker.Tests.Domain;

public class FilamentTests
{
    // Cstr Tests

    [Fact]
    public void Constructor_NewSpool_RemainingEqualsSpoolWeight()
    {
        var filament = new FilamentBuilder().WithSpoolWeight(1000).Build();

        Assert.Equal(1000, filament.RemainingWeightGrams);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyBrand_Throws(string brand)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Filament(brand, "Black", Material.PLA, 1000, 19.99m));
    }

    [Fact]
    public void Constructor_InvalidDiameter_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Filament("eSun", "Black", Material.PLA, 1000, 19.99m, diameterMm: 2.0));
    }

    // Consume Tests

    [Fact]
    public void Consume_ValidAmount_SubtractsFromRemaining()
    {
        var filament = new FilamentBuilder().Build();
        filament.Consume(250);
        Assert.Equal(750, filament.RemainingWeightGrams);
    }

    [Fact]
    public void Consume_ExactlyAllRemaining_LeavesZero()
    {
        var filament = new FilamentBuilder().WithSpoolWeight(500).Build();

        filament.Consume(500);

        Assert.Equal(0, filament.RemainingWeightGrams);
    }

    [Fact]
    public void Consume_MoreThanRemaining_Throws()
    {
        var filament = new FilamentBuilder().Build();
        Assert.Throws<InvalidOperationException>(() => filament.Consume(1001));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Consume_ZeroOrNegative_Throws(double grams)
    {
        var filament = new FilamentBuilder().Build();
        Assert.Throws<ArgumentOutOfRangeException>(() => filament.Consume(grams));
    }

    // Low stock Tests
    [Fact]
    public void Consume_CrossesThreshold_RaisesFilamentRanLowEvent()
    {
        var filament = new FilamentBuilder().WithRemaining(110).Build();

        filament.Consume(20); // 110 → 90

        var domainEvent = Assert.Single(filament.DomainEvents);
        var ranLow = Assert.IsType<FilamentRanLowEvent>(domainEvent);
        Assert.Equal(90, ranLow.RemainingWeightGrams);
    }

    [Fact]
    public void Consume_StaysAboveThreshold_RaisesNoEvent()
    {
        var filament = new FilamentBuilder().WithRemaining(955).Build();

        filament.Consume(20); // 955 → 935

        Assert.Empty(filament.DomainEvents);
    }

    [Fact]
    public void Consume_AlreadyBelowThreshold_RaisesNoNewEvent()
    {
        var filament = new FilamentBuilder().WithRemaining(90).Build();

        filament.Consume(20); // 90 → 70

        Assert.Empty(filament.DomainEvents);
    }
}
