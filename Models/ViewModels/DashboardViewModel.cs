using spielbacklog_Oehler_Ruben.Models;

namespace spielbacklog_Oehler_Ruben.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int GesamtSpiele    { get; set; }
        public int Abgeschlossen   { get; set; }
        public int AmSpielen       { get; set; }
        public int Geplant         { get; set; }
        public List<Backlogeintrag> AmSpielen_Liste  { get; set; } = new();
        public List<Backlogeintrag> Pausiert_Liste   { get; set; } = new();
        public List<Backlogeintrag> Geplant_Liste    { get; set; } = new();

        public List<StatEintrag> TopGenres      { get; set; } = new();
        public List<StatEintrag> TopPlattformen { get; set; } = new();
    }

    public record StatEintrag(string Name, int Anzahl);
}
