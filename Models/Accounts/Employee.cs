using System.ComponentModel.DataAnnotations;

namespace EMS.Models.Accounts;
public class Employee
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string Name { get; set; }

    [Required, StringLength(50)]
    public string Role { get; set; }

    [Display(Name = "Hire Date")]
    public DateTime HireDate { get; set; }

    [DataType(DataType.Currency)]
    public decimal Salary { get; set; }

    public ICollection<Payment> Payments { get; set; }
}


