using System.ComponentModel.DataAnnotations;

namespace spielbacklog_Oehler_Ruben.Models.ViewModels
{
    public class BacklogeintragBearbeitenViewModel
    {
        public ulong BacklogEintragId { get; set; }

        // Spielinfos (readonly, nur zur Anzeige)
        public string SpielTitel { get; set; } = "";
        public string? SpielBildUrl { get; set; }
        public short? SpielReleaseJahr { get; set; }

        [Required(ErrorMessage = "Bitte einen Status wählen")]
        public byte StatusId { get; set; }

        public ulong? PlattformId { get; set; }
        public ulong? StoreId { get; set; }
        public byte? PrioritaetId { get; set; }

        [Range(1, 10, ErrorMessage = "Bewertung zwischen 1 und 10")]
        public byte? Bewertung { get; set; }

        public string? Notizen { get; set; }
    }
}
