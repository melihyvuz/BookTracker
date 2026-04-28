using BookTracker.Data;
using BookTracker.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Services;

public class BookService
{
    private readonly AppDbContext _context;

    public BookService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _context.Books
            .Include(b => b.BorrowRecords)
            .ToListAsync();
    }

    public async Task<(bool isUpdated, string message)> AddBookAsync(Book book)
    {
        if (!string.IsNullOrWhiteSpace(book.ISBN))
        {
            var existingByIsbn = await _context.Books
                .FirstOrDefaultAsync(b => b.ISBN == book.ISBN);

            if (existingByIsbn != null)
            {
                existingByIsbn.Stock += book.Stock;
                await _context.SaveChangesAsync();
                return (true, $"'{existingByIsbn.Title}' zaten mevcut — stok {book.Stock} adet artırıldı.");
            }
        }

        var existingByTitle = await _context.Books
            .FirstOrDefaultAsync(b =>
                b.Title.ToLower() == book.Title.ToLower() &&
                b.Author.ToLower() == book.Author.ToLower());

        if (existingByTitle != null)
        {
            existingByTitle.Stock += book.Stock;
            await _context.SaveChangesAsync();
            return (true, $"'{existingByTitle.Title}' zaten mevcut — stok {book.Stock} adet artırıldı.");
        }

        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return (false, "Kitap başarıyla eklendi.");
    }

    public async Task UpdateBookAsync(Book book)
    {
        var existing = await _context.Books.FindAsync(book.Id);
        if (existing == null) return;

        existing.Title  = book.Title;
        existing.Author = book.Author;
        existing.ISBN   = book.ISBN;
        existing.Stock  = book.Stock;
        existing.Price  = book.Price;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book != null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<decimal> GetTotalLibraryValueAsync()
    {
        return await _context.Books
            .SumAsync(b => b.Stock * b.Price);
    }
}
