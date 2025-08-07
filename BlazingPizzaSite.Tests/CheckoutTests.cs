using Bunit;
using Xunit;
using BlazingPizza.Pages;
using BlazingPizza.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BlazingPizzaSite.Tests;

public class CheckoutTests : TestContext
{
    [Fact]
    public void RendersCheckoutForm()
    {
        // Arrange
        var orderState = new OrderState();
        Services.AddSingleton(orderState);

        // Act
        var cut = RenderComponent<Checkout>();

        // Assert
        cut.Markup.Contains("Review order");
        cut.Markup.Contains("Deliver to...");
        cut.Find("button[type=Submit]");
    }

    [Fact]
    public void ShowsValidationErrorWhenAddressInvalid()
    {
        // Arrange
        var orderState = new OrderState();
        orderState.Order.DeliveryAddress.Name = ""; // Invalid
        Services.AddSingleton(orderState);

        var cut = RenderComponent<Checkout>();

        // Simulate field change to trigger validation
        var nameInput = cut.Find("input");
        nameInput.Change("");

        // Assert
        Assert.Contains("Please use a Name bigger than 3 letters.", cut.Markup);
    }
}
