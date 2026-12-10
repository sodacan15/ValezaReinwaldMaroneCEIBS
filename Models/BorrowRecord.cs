namespace InventoryMvcApp.Models;

public class BorrowRecord
{
    public int Id { get; set; }

    public int BorrowerId { get; set; }

    public int EquipmentId { get; set; }

    public int Quantity { get; set; }

    public DateTime BorrowDate { get; set; }

    public bool IsReturned { get; set; }

    public Borrower? Borrower { get; set; }

    public Equipment? Equipment { get; set; }
}
