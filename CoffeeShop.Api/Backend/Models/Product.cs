namespace CoffeeShop.Api.Models;

public class Product
{
    public int Id {get; set;}
    public required string Name {get; set;}
    public required string Description {get; set;}
    public decimal Price {get; set;}
    public string? ImageUrl {get; set;}
    public int StockQuantity {get; set;}
    public bool IsAvailable {get; set;}



    public List<Cart> CartItems { get; set; } = new();
    public List<Ordered> OrderItems { get; set; } = new();
}
