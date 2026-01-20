
using System.ComponentModel.DataAnnotations;

using EMS.Models.Estate;

public class ResidentInvoiceViewModel
{
    public int InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
    public List<UtilityCharge> Utilities { get; set; } = new List<UtilityCharge>();
}
