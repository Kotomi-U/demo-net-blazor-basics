using Bunit;
using Xunit;
using BlazingPizza.Shared;
using BlazingPizza;

namespace BlazingPizzaSite.Tests;

public class OrderReviewTests : TestContext
{
    [Fact]
    public void RendersPizzaDetails()
    {
        // Arrange
        var order = new Order();
        order.Pizzas.Add(new Pizza
        {
            Size = 12,
            Special = new PizzaSpecial { Name = "Test Special", BasePrice = 10, Description = "Yum", ImageUrl = "" }
        });

        // Act
        var cut = RenderComponent<OrderReview>(parameters => parameters.Add(p => p.Order, order));

        // Assert
        cut.Markup.Contains("Test Special");
        cut.Markup.Contains("12");
    }
}
