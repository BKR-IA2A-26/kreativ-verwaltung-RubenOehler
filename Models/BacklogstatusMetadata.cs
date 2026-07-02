namespace spielbacklog_Oehler_Ruben.Models;

/// <summary>
/// Erweiterung des scaffolded <see cref="Backlogstatus"/> um UI-Helfer.
/// Zentralisiert das Status→CSS-Klasse-Mapping, das vorher in mehreren Views dupliziert war.
/// </summary>
public partial class Backlogstatus
{
    /// <summary>CSS-Modifier-Klasse für das Status-Badge (Cartridge-Design).</summary>
    public string CssKlasse => Name switch
    {
        "Abgeschlossen" => "status--done",
        "Spielt"        => "status--playing",
        "Geplant"       => "status--planned",
        "Pausiert"      => "status--paused",
        "Abgebrochen"   => "status--cancelled",
        _               => "status--unknown"
    };
}

/// <summary>
/// String-Variante für Stellen, an denen nur der Status-Name (string) vorliegt.
/// </summary>
public static class BacklogstatusHelfer
{
    public static string CssKlasse(string? statusName) => statusName switch
    {
        "Abgeschlossen" => "status--done",
        "Spielt"        => "status--playing",
        "Geplant"       => "status--planned",
        "Pausiert"      => "status--paused",
        "Abgebrochen"   => "status--cancelled",
        _               => "status--unknown"
    };
}
