namespace CoffeeShop.Api.Models;

public class Ordered
{
    public int Id {get; set;}
    public int OrderId {get; set;}
    public Order Order {get; set;} = null!;
    public int ProductId {get; set;}
    public Product Product {get; set;} = null!;
    public int Quantity {get; set;} = 1;
    public required decimal UnitPrice {get; set;}
}
