using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Store
{
    public ulong StoreId { get; set; }

    public string Name { get; set; } = null!;

    public string? Url { get; set; }

    public virtual ICollection<Backlogeintrag> Backlogeintrags { get; set; } = new List<Backlogeintrag>();

    public virtual ICollection<Spielstore> Spielstores { get; set; } = new List<Spielstore>();
}
