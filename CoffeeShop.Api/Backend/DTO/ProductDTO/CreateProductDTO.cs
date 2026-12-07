using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Api.DTOs.ProductDTO;

public record class CreateProductDTO
(
    [Required(ErrorMessage ="Nazwa produktu jest wymagana")]
    string Name,
    [Required(ErrorMessage ="Opis produktu jest wymagany")]
    string Description,
    [Range(0d, double.MaxValue, MinimumIsExclusive = true, ErrorMessage = "Cena musi być większa od zera")]
    decimal Price,
    string? ImageUrl,
    [Range(0, int.MaxValue, ErrorMessage = "Nie może być ujemnej ilości produktów")]
    int StockQuantity,
    bool IsAvailable
);