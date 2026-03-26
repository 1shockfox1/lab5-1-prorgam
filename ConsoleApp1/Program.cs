using ConsoleApp1;
using Microsoft.EntityFrameworkCore;

//2 ЗАДАНИЕ
public class BookRepository
{
    private readonly BookContext _context;

    public BookRepository(BookContext context)
    {
        _context = context;
    }

    public List<Book> GetBooksSortedByTitleAndPages()
    {
        return _context.Books
            .OrderBy(b => b.TitleBook)
            .ThenByDescending(b => b.Pages)
            .ToList();
    }

    public List<BookDeliveryInfo> GetBooksWithDeliveryInfo()
    {
        var query = from purchase in _context.Purchases
                    join book in _context.Books on purchase.CodeBook equals book.CodeBook
                    join delivery in _context.Deliveries on purchase.CodeDelivery equals delivery.CodeDelivery
                    select new BookDeliveryInfo
                    {
                        TitleBook = book.TitleBook,
                        Pages = (int)book.Pages,
                        NameDelivery = delivery.NameDelivery
                    };

        return query.ToList();
    }

    // 7 задание
    public void DisplayBooksWithDeliveryInfo(List<BookDeliveryInfo> books)
    {
        Console.WriteLine("Название книги | Страницы | Поставщик");
        Console.WriteLine("----------------------------------------");

        foreach (var item in books)
        {
            Console.WriteLine($"{item.TitleBook,-30} | {item.Pages,-8} | {item.NameDelivery}");
        }
    }


    public class BookDeliveryInfo
    {
        public string TitleBook { get; set; }
        public int Pages { get; set; }
        public string NameDelivery { get; set; }
    }

    //12 заданние

    public List<string> GetPublishingHousesNotInMoscow()
    {
        var publishingHouses = _context.PublishingHouses
            .Where(ph => ph.City != "Москва")
            .Select(ph => ph.Publish)
            .ToList();

        return publishingHouses;
    }

    public void DisplayPublishingHouses(List<string> publishingHouses)
    {
        Console.WriteLine("Названия издательств не из Москвы");
        Console.WriteLine("----------------------------------------");

        foreach (var publish in publishingHouses)
        {
            Console.WriteLine(publish);
        }
    }
}



