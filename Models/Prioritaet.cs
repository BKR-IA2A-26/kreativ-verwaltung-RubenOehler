using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Prioritaet
{
    public byte PrioritaetId { get; set; }

    public string Name { get; set; } = null!;

    public byte Reihenfolge { get; set; }

    public virtual ICollection<Backlogeintrag> Backlogeintrags { get; set; } = new List<Backlogeintrag>();
}
