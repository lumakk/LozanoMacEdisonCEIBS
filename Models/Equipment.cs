using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryMvcApp.Models;

public class Equipment
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Asset Tag")]
    public string AssetTag { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    [Display(Name = "Item Name")]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string Brand { get; set; } = string.Empty;

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Unit Cost (PHP)")]
    [Range(0, 500000)]
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitCost { get; set; }

    [Display(Name = "Total Quantity")]
    [Range(1, 500)]
    public int TotalQuantity { get; set; }

    [Display(Name = "Available Stock")]
    [Range(0, 500)]
    public int AvailableStock { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date Acquired")]
    public DateTime DateAcquired { get; set; } = DateTime.Today;

    [Display(Name = "Status")]
    public bool IsOperational { get; set; } = true;

    public Category? Category { get; set; }

    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
