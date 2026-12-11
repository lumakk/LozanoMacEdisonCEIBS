using System.ComponentModel.DataAnnotations;

namespace InventoryMvcApp.Models;

public class BorrowRecord
{
    public int Id { get; set; }

    public int BorrowerId { get; set; }

    public int EquipmentId { get; set; }

    [Range(1, 500)]
    public int Quantity { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Borrow Date")]
    public DateTime BorrowDate { get; set; } = DateTime.Now;

    [Display(Name = "Returned")]
    public bool IsReturned { get; set; }

    public Borrower? Borrower { get; set; }

    public Equipment? Equipment { get; set; }
}
