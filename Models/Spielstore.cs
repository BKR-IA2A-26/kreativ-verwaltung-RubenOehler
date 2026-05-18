using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Spielstore
{
    public ulong SpielId { get; set; }

    public ulong StoreId { get; set; }

    public decimal? Preis { get; set; }

    public string? Url { get; set; }

    public virtual Spiel Spiel { get; set; } = null!;

    public virtual Store Store { get; set; } = null!;
}
