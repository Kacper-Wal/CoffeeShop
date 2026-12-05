namespace CoffeeShop.Api.Models;

public class User
{
    public int Id {get; set;}
    public required string FirstName {get; set;}
    public required string LastName {get; set;}
    public required string Email {get; set;}
    public required string PasswordHash {get; set;}

    public UserRole Role {get; set;} = UserRole.Customer;
    public bool IsActive {get; set;} = true;

    public string? PhoneNumber {get; set;}
    public string? Address {get; set;}
    public string? City {get; set;}
    public string? PostalCode {get; set;}
    public string Country {get; set;} = "Poland";

    public List<Cart> CartItems { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}
