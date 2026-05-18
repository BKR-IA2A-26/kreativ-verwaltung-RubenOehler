using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Plattform
{
    public ulong PlattformId { get; set; }

    public string Name { get; set; } = null!;

    public string? Hersteller { get; set; }

    public virtual ICollection<Backlogeintrag> Backlogeintrags { get; set; } = new List<Backlogeintrag>();

    public virtual ICollection<Spiel> Spiels { get; set; } = new List<Spiel>();
}
