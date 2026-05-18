using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Spiel
{
    public ulong SpielId { get; set; }

    public string Titel { get; set; } = null!;

    public string? Beschreibung { get; set; }

    public short? ReleaseJahr { get; set; }

    public string? Spielmodus { get; set; }

    public virtual ICollection<Backlogeintrag> Backlogeintrags { get; set; } = new List<Backlogeintrag>();

    public virtual ICollection<Spielstore> Spielstores { get; set; } = new List<Spielstore>();

    public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();

    public virtual ICollection<Plattform> Plattforms { get; set; } = new List<Plattform>();
}
