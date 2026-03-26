using System;
using System.Collections.Generic;

namespace ConsoleApp1;

public partial class PublishingHouse
{
    public int CodePublish { get; set; }

    public string? Publish { get; set; }

    public string? City { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
