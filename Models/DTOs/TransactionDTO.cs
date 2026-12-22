using System.ComponentModel.DataAnnotations;

namespace app_bank.Models.DTOs;

public class TransactionDTO
{
    [Required, MaxLength(255)]
    public required string ToAccount { get; set; }

    [Required, Range(0.01, 99999999)]
    public decimal Amount { get; set; }

    public string? Description { get; set; }

    [Required, DataType(DataType.Password), MaxLength(6)]
    public required string Pin { get; set; }
}
