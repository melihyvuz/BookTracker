namespace BookTracker.Data.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public int Stock { get; set; }
    public decimal Price { get; set; } = 0;
    public DateTime AddedDate { get; set; } = DateTime.Now;

    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
