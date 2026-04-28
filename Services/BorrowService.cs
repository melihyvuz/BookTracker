using BookTracker.Data;
using BookTracker.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Services;

public class BorrowService
{
    private readonly AppDbContext _context;

    public BorrowService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<BorrowRecord>> GetActiveBorrowsAsync()
    {
        return await _context.BorrowRecords
            .Where(r => !r.IsReturned)
            .Include(r => r.Book)
            .ToListAsync();
    }

    public async Task BorrowBookAsync(int bookId, string borrowerName)
    {
        var book = await _context.Books.FindAsync(bookId);
        if (book == null || book.Stock <= 0)
            throw new Exception("Kitap stokta yok!");

        book.Stock--;

        var record = new BorrowRecord
        {
            BookId = bookId,
            BorrowerName = borrowerName,
            BorrowDate = DateTime.Now
        };

        _context.BorrowRecords.Add(record);
        await _context.SaveChangesAsync();
    }

    public async Task ReturnBookAsync(int recordId)
    {
        var record = await _context.BorrowRecords
            .Include(r => r.Book)
            .FirstOrDefaultAsync(r => r.Id == recordId);

        if (record == null) return;

        record.IsReturned = true;
        record.ReturnDate = DateTime.Now;
        record.Book.Stock++;

        await _context.SaveChangesAsync();
    }
}
