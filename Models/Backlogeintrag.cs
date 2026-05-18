using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Backlogeintrag
{
    public ulong BacklogEintragId { get; set; }

    public ulong BenutzerId { get; set; }

    public ulong SpielId { get; set; }

    public ulong? PlattformId { get; set; }

    public ulong? StoreId { get; set; }

    public byte StatusId { get; set; }

    public byte? PrioritaetId { get; set; }

    public byte? Bewertung { get; set; }

    public string? Notizen { get; set; }

    public DateTime AngelegtAm { get; set; }

    public DateTime AktualisiertAm { get; set; }

    public virtual Benutzer Benutzer { get; set; } = null!;

    public virtual Plattform? Plattform { get; set; }

    public virtual Prioritaet? Prioritaet { get; set; }

    public virtual Spiel Spiel { get; set; } = null!;

    public virtual ICollection<Spielsession> Spielsessions { get; set; } = new List<Spielsession>();

    public virtual Backlogstatus Status { get; set; } = null!;

    public virtual Store? Store { get; set; }
}
