using System;
using System.Collections.Generic;

namespace ConsoleApp1;

public partial class Author
{
    public int CodeAuthor { get; set; }

    public string? NameAuthor { get; set; }

    public DateOnly? Birthday { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
