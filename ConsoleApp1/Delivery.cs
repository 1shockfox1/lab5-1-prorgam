using System;
using System.Collections.Generic;

namespace ConsoleApp1;

public partial class Delivery
{
    public int CodeDelivery { get; set; }

    public string? NameDelivery { get; set; }

    public string? NameCompany { get; set; }

    public long? Phone { get; set; }

    public string? Inn { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
