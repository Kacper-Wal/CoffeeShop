using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Api.DTOs.CartDTO;

public record class CreateCartDTO
(
    [Range(1, int.MaxValue, ErrorMessage = "ID produktu musi być większe od zera")]
    int ProductId,
    [Range(1, int.MaxValue, ErrorMessage = "Dodaj co najmniej jedną sztukę")]
    int Quantity
);