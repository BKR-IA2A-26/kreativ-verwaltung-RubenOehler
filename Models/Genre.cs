using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Genre
{
    public ulong GenreId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Spiel> Spiels { get; set; } = new List<Spiel>();
}
