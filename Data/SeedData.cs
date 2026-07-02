using Microsoft.EntityFrameworkCore;
using spielbacklog_Oehler_Ruben.Models;

namespace spielbacklog_Oehler_Ruben.Data
{
    public static class SeedData
    {
        public static async Task InitialisiereAsync(AppDbContext context)
        {
            await context.Database.EnsureCreatedAsync();

            // Backlogstatus
            if (!await context.Backlogstatuses.AnyAsync())
            {
                context.Backlogstatuses.AddRange(
                    new Backlogstatus { Name = "Geplant" },
                    new Backlogstatus { Name = "Spielt" },
                    new Backlogstatus { Name = "Pausiert" },
                    new Backlogstatus { Name = "Abgeschlossen" },
                    new Backlogstatus { Name = "Abgebrochen" }
                );
                await context.SaveChangesAsync();
            }

            // Priorität
            if (!await context.Prioritaets.AnyAsync())
            {
                context.Prioritaets.AddRange(
                    new Prioritaet { Name = "Hoch",    Reihenfolge = 1 },
                    new Prioritaet { Name = "Mittel",  Reihenfolge = 2 },
                    new Prioritaet { Name = "Niedrig", Reihenfolge = 3 }
                );
                await context.SaveChangesAsync();
            }

            // Plattformen
            if (!await context.Plattforms.AnyAsync())
            {
                context.Plattforms.AddRange(
                    new Plattform { Name = "PC",              Hersteller = "Diverse" },
                    new Plattform { Name = "PlayStation 5",   Hersteller = "Sony" },
                    new Plattform { Name = "Nintendo Switch",  Hersteller = "Nintendo" },
                    new Plattform { Name = "Xbox Series X",   Hersteller = "Microsoft" },
                    new Plattform { Name = "Mobile",          Hersteller = "Diverse" }
                );
                await context.SaveChangesAsync();
            }

            // Stores
            if (!await context.Stores.AnyAsync())
            {
                context.Stores.AddRange(
                    new Store { Name = "Steam",             Url = "https://store.steampowered.com" },
                    new Store { Name = "Epic Games",        Url = "https://store.epicgames.com" },
                    new Store { Name = "PlayStation Store", Url = "https://store.playstation.com" },
                    new Store { Name = "Nintendo eShop",    Url = "https://www.nintendo.com" },
                    new Store { Name = "Xbox Store",        Url = "https://www.xbox.com" },
                    new Store { Name = "GOG",               Url = "https://www.gog.com" }
                );
                await context.SaveChangesAsync();
            }

            // Standard-Benutzer (falls noch keiner vorhanden)
            if (!await context.Benutzers.AnyAsync())
            {
                context.Benutzers.Add(new Benutzer
                {
                    Benutzername = "Ruben",
                    Email        = "ruben@example.com",
                    PasswortHash = new string('x', 60) // Platzhalter, kein echtes Auth
                });
                await context.SaveChangesAsync();
            }
        }
    }
}
