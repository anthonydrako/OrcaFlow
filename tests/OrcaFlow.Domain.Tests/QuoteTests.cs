using FluentAssertions;
using OrcaFlow.Domain.Entities;
using OrcaFlow.Domain.Enums;
using OrcaFlow.Domain.Exceptions;
using Xunit;

namespace OrcaFlow.Domain.Tests;

public class QuoteTests
{
    private static Quote CreateSampleQuote()
    {
        return Quote.Create(
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(30),
            "ORC-2024-0001",
            "user-1",
            "Test quote notes",
            null
        );
    }

    [Fact]
    public void Create_ValidParams_ShouldCreateDraftQuote()
    {
        var quote = CreateSampleQuote();

        quote.Status.Should().Be(QuoteStatus.Draft);
        quote.Number.Should().Be("ORC-2024-0001");
        quote.Items.Should().BeEmpty();
        quote.ViewToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Create_PastValidUntil_ShouldThrow()
    {
        var action = () => Quote.Create(Guid.NewGuid(), DateTime.UtcNow.AddDays(-1), "X", null, null, null);
        action.Should().Throw<DomainException>().WithMessage("*future*");
    }

    [Fact]
    public void AddItem_ValidItem_ShouldCalculateCorrectly()
    {
        var quote = CreateSampleQuote();
        quote.AddItem(Guid.NewGuid(), "Product A", 100m, 2m, "un", 10m);

        quote.Items.Should().HaveCount(1);
        quote.Subtotal.Should().Be(180m); // 100 * 2 * 0.9
    }

    [Fact]
    public void Send_WithItems_ShouldChangeSentStatus()
    {
        var quote = CreateSampleQuote();
        quote.AddItem(Guid.NewGuid(), "Product", 50m, 1m, "un");
        quote.Send();

        quote.Status.Should().Be(QuoteStatus.Sent);
        quote.SentAt.Should().NotBeNull();
    }

    [Fact]
    public void Send_WithNoItems_ShouldThrow()
    {
        var quote = CreateSampleQuote();
        var action = () => quote.Send();
        action.Should().Throw<DomainException>().WithMessage("*no items*");
    }

    [Fact]
    public void Win_SentQuote_ShouldMarkAsWon()
    {
        var quote = CreateSampleQuote();
        quote.AddItem(Guid.NewGuid(), "Product", 50m, 1m, "un");
        quote.Send();
        quote.Win("Great price");

        quote.Status.Should().Be(QuoteStatus.Won);
        quote.ClosedAt.Should().NotBeNull();
        quote.CloseReason.Should().Be("Great price");
    }

    [Fact]
    public void Lose_SentQuote_ShouldMarkAsLost()
    {
        var quote = CreateSampleQuote();
        quote.AddItem(Guid.NewGuid(), "Product", 50m, 1m, "un");
        quote.Send();
        quote.Lose("Too expensive");

        quote.Status.Should().Be(QuoteStatus.Lost);
        quote.ClosedAt.Should().NotBeNull();
    }

    [Fact]
    public void AddItem_ToClosedQuote_ShouldThrow()
    {
        var quote = CreateSampleQuote();
        quote.AddItem(Guid.NewGuid(), "Product", 50m, 1m, "un");
        quote.Send();
        quote.Win();

        var action = () => quote.AddItem(Guid.NewGuid(), "New", 10m, 1m, "un");
        action.Should().Throw<DomainException>().WithMessage("*closed*");
    }

    [Fact]
    public void ApplyDiscount_ValidValues_ShouldReduceTotal()
    {
        var quote = CreateSampleQuote();
        quote.AddItem(Guid.NewGuid(), "Product", 100m, 1m, "un");
        quote.ApplyDiscount(10m, 0m); // 10% off

        quote.Total.Should().Be(90m);
    }

    [Fact]
    public void ApplyDiscount_InvalidPercent_ShouldThrow()
    {
        var quote = CreateSampleQuote();
        var action = () => quote.ApplyDiscount(150m);
        action.Should().Throw<DomainException>().WithMessage("*100*");
    }
}

public class ClientTests
{
    [Fact]
    public void Create_ValidParams_ShouldCreateClient()
    {
        var client = Client.Create("João Silva", "joao@email.com", "Empresa X");
        client.Name.Should().Be("João Silva");
        client.Email.Value.Should().Be("joao@email.com");
        client.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_InvalidEmail_ShouldThrow()
    {
        var action = () => Client.Create("João", "email-invalido");
        action.Should().Throw<DomainException>().WithMessage("*not a valid email*");
    }

    [Fact]
    public void Create_EmptyName_ShouldThrow()
    {
        var action = () => Client.Create("", "joao@email.com");
        action.Should().Throw<DomainException>();
    }
}

public class ProductTests
{
    [Fact]
    public void Create_ValidParams_ShouldCreateProduct()
    {
        var product = Product.Create("Software License", 299.99m, unit: "un", category: "Software");
        product.Name.Should().Be("Software License");
        product.UnitPrice.Should().Be(299.99m);
        product.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_NegativePrice_ShouldThrow()
    {
        var action = () => Product.Create("Product", -10m);
        action.Should().Throw<DomainException>().WithMessage("*negative*");
    }
}
