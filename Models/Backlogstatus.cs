using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Backlogstatus
{
    public byte StatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Backlogeintrag> Backlogeintrags { get; set; } = new List<Backlogeintrag>();
}
