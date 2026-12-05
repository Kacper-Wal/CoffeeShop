namespace CoffeeShop.Api.Models;

public class Order
{
    public int Id {get; set;}
    public required string OrderNumber {get; set;}

    public int UserId {get; set;}
    public User User {get; set;} = null!;

    public decimal TotalPrice {get; set;}
    public OrderStatus Status {get; set;} = OrderStatus.Placed;
    public required string PaymentMethod {get; set;}

    public required string RecipientFirstName {get; set;}
    public required string RecipientLastName {get; set;}
    public required string RecipientPhoneNumber {get; set;}
    public required string ShippingAddress {get; set;}
    public required string ShippingCity {get; set;}
    public required string ShippingPostalCode {get; set;}
    public string ShippingCountryCode {get; private set;} = "Poland";
    public string? Notes {get; set;}


    public List<Ordered> OrderItems { get; set; } = new();
}
