using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace spielbacklog_Oehler_Ruben.Models.ViewModels
{
    public class SpielHinzufuegenViewModel
    {
        // Spiel-Felder
        [Required(ErrorMessage = "Titel ist Pflichtfeld")]
        [StringLength(150, ErrorMessage = "Titel darf max. 150 Zeichen haben")]
        public string Titel { get; set; } = "";
        public string? Beschreibung { get; set; }
        [StringLength(500, ErrorMessage = "URL darf max. 500 Zeichen haben")]
        public string? BildUrl { get; set; }
        [Range(1970, 2030, ErrorMessage = "Jahr zwischen 1970 und 2030")]
        public short? ReleaseJahr { get; set; }
        public string? Spielmodus { get; set; }

        /// <summary>Genres als Strings (aus Steam oder manuell eingetippt)</summary>
        public List<string> Genres { get; set; } = new();

        // Backlog-Felder
        [Required(ErrorMessage = "Bitte einen Benutzer wählen")]
        public ulong BenutzerId { get; set; }
        public ulong? PlattformId { get; set; }
        public ulong? StoreId { get; set; }
        [Required(ErrorMessage = "Bitte einen Status wählen")]
        public byte StatusId { get; set; } = 1;
        public byte? PrioritaetId { get; set; }
        [Range(1, 10, ErrorMessage = "Bewertung zwischen 1 und 10")]
        public byte? Bewertung { get; set; }
        public string? Notizen { get; set; }

        /// <summary>Hilfsfeld für die View: "steam" oder "manuell"</summary>
        public string Modus { get; set; } = "manuell";
    }
}
