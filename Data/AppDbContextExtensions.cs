using Microsoft.EntityFrameworkCore;
using spielbacklog_Oehler_Ruben.Models;

namespace spielbacklog_Oehler_Ruben.Data;

public partial class AppDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Spiel>(entity =>
        {
            entity.Property(e => e.BildUrl).HasMaxLength(500);
        });
    }
}
