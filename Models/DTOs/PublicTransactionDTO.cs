using app_bank.Models.DTOs.Enums;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace app_bank.Models.DTOs;

public class PublicTransactionDTO
{
    public int Id { get; set; }
    public TransactionType Nature { get; set; }
    public decimal Amount { get; set; }
    public string FormatedAmount => Amount.ToString("C", CultureInfo.GetCultureInfo("en-US"));
    public string Description { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
