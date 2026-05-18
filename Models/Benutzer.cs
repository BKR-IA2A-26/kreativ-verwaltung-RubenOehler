using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Benutzer
{
    public ulong BenutzerId { get; set; }

    public string Benutzername { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswortHash { get; set; } = null!;

    public virtual ICollection<Backlogeintrag> Backlogeintrags { get; set; } = new List<Backlogeintrag>();
}
