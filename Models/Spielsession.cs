using System;
using System.Collections.Generic;

namespace spielbacklog_Oehler_Ruben.Models;

public partial class Spielsession
{
    public ulong SessionId { get; set; }

    public ulong BacklogEintragId { get; set; }

    public DateOnly Datum { get; set; }

    public uint MinutenGespielt { get; set; }

    public string? Kommentar { get; set; }

    public virtual Backlogeintrag BacklogEintrag { get; set; } = null!;
}
