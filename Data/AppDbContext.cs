using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using spielbacklog_Oehler_Ruben.Models;

namespace spielbacklog_Oehler_Ruben.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Backlogeintrag> Backlogeintrags { get; set; }

    public virtual DbSet<Backlogstatus> Backlogstatuses { get; set; }

    public virtual DbSet<Benutzer> Benutzers { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Plattform> Plattforms { get; set; }

    public virtual DbSet<Prioritaet> Prioritaets { get; set; }

    public virtual DbSet<Spiel> Spiels { get; set; }

    public virtual DbSet<Spielsession> Spielsessions { get; set; }

    public virtual DbSet<Spielstore> Spielstores { get; set; }

    public virtual DbSet<Store> Stores { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;port=3306;database=spielebacklog;user=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.4.3-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Backlogeintrag>(entity =>
        {
            entity.HasKey(e => e.BacklogEintragId).HasName("PRIMARY");

            entity.ToTable("backlogeintrag");

            entity.HasIndex(e => e.PlattformId, "idx_backlog_plattform");

            entity.HasIndex(e => e.PrioritaetId, "idx_backlog_prio");

            entity.HasIndex(e => e.SpielId, "idx_backlog_spiel");

            entity.HasIndex(e => e.StatusId, "idx_backlog_status");

            entity.HasIndex(e => e.StoreId, "idx_backlog_store");

            entity.HasIndex(e => new { e.BenutzerId, e.PrioritaetId }, "idx_backlog_user_prio");

            entity.HasIndex(e => new { e.BenutzerId, e.StatusId }, "idx_backlog_user_status");

            entity.HasIndex(e => new { e.BenutzerId, e.SpielId, e.PlattformId }, "uq_backlog_user_spiel_plattform").IsUnique();

            entity.Property(e => e.BacklogEintragId).HasColumnName("BacklogEintragID");
            entity.Property(e => e.AktualisiertAm)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.AngelegtAm)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.BenutzerId).HasColumnName("BenutzerID");
            entity.Property(e => e.Notizen).HasColumnType("text");
            entity.Property(e => e.PlattformId).HasColumnName("PlattformID");
            entity.Property(e => e.PrioritaetId).HasColumnName("PrioritaetID");
            entity.Property(e => e.SpielId).HasColumnName("SpielID");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.StoreId).HasColumnName("StoreID");

            entity.HasOne(d => d.Benutzer).WithMany(p => p.Backlogeintrags)
                .HasForeignKey(d => d.BenutzerId)
                .HasConstraintName("fk_backlog_benutzer");

            entity.HasOne(d => d.Plattform).WithMany(p => p.Backlogeintrags)
                .HasForeignKey(d => d.PlattformId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_backlog_plattform");

            entity.HasOne(d => d.Prioritaet).WithMany(p => p.Backlogeintrags)
                .HasForeignKey(d => d.PrioritaetId)
                .HasConstraintName("fk_backlog_prio");

            entity.HasOne(d => d.Spiel).WithMany(p => p.Backlogeintrags)
                .HasForeignKey(d => d.SpielId)
                .HasConstraintName("fk_backlog_spiel");

            entity.HasOne(d => d.Status).WithMany(p => p.Backlogeintrags)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_backlog_status");

            entity.HasOne(d => d.Store).WithMany(p => p.Backlogeintrags)
                .HasForeignKey(d => d.StoreId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_backlog_store");
        });

        modelBuilder.Entity<Backlogstatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PRIMARY");

            entity.ToTable("backlogstatus");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.Name).HasMaxLength(20);
        });

        modelBuilder.Entity<Benutzer>(entity =>
        {
            entity.HasKey(e => e.BenutzerId).HasName("PRIMARY");

            entity.ToTable("benutzer");

            entity.HasIndex(e => e.Email, "uq_benutzer_email").IsUnique();

            entity.HasIndex(e => e.Benutzername, "uq_benutzer_name").IsUnique();

            entity.Property(e => e.BenutzerId).HasColumnName("BenutzerID");
            entity.Property(e => e.Benutzername).HasMaxLength(50);
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("EMail");
            entity.Property(e => e.PasswortHash)
                .HasMaxLength(60)
                .IsFixedLength();
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.GenreId).HasName("PRIMARY");

            entity.ToTable("genre");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.GenreId).HasColumnName("GenreID");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Plattform>(entity =>
        {
            entity.HasKey(e => e.PlattformId).HasName("PRIMARY");

            entity.ToTable("plattform");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.PlattformId).HasColumnName("PlattformID");
            entity.Property(e => e.Hersteller).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Prioritaet>(entity =>
        {
            entity.HasKey(e => e.PrioritaetId).HasName("PRIMARY");

            entity.ToTable("prioritaet");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.PrioritaetId).HasColumnName("PrioritaetID");
            entity.Property(e => e.Name).HasMaxLength(10);
        });

        modelBuilder.Entity<Spiel>(entity =>
        {
            entity.HasKey(e => e.SpielId).HasName("PRIMARY");

            entity.ToTable("spiel");

            entity.HasIndex(e => e.Titel, "idx_spiel_titel");

            entity.Property(e => e.SpielId).HasColumnName("SpielID");
            entity.Property(e => e.Beschreibung).HasColumnType("text");
            entity.Property(e => e.ReleaseJahr).HasColumnType("year");
            entity.Property(e => e.Spielmodus).HasMaxLength(50);
            entity.Property(e => e.Titel).HasMaxLength(150);

            entity.HasMany(d => d.Genres).WithMany(p => p.Spiels)
                .UsingEntity<Dictionary<string, object>>(
                    "Spielgenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .HasConstraintName("fk_sg_genre"),
                    l => l.HasOne<Spiel>().WithMany()
                        .HasForeignKey("SpielId")
                        .HasConstraintName("fk_sg_spiel"),
                    j =>
                    {
                        j.HasKey("SpielId", "GenreId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("spielgenre");
                        j.HasIndex(new[] { "GenreId" }, "idx_sg_genre");
                        j.IndexerProperty<ulong>("SpielId").HasColumnName("SpielID");
                        j.IndexerProperty<ulong>("GenreId").HasColumnName("GenreID");
                    });

            entity.HasMany(d => d.Plattforms).WithMany(p => p.Spiels)
                .UsingEntity<Dictionary<string, object>>(
                    "Spielplattform",
                    r => r.HasOne<Plattform>().WithMany()
                        .HasForeignKey("PlattformId")
                        .HasConstraintName("fk_sp_plattform"),
                    l => l.HasOne<Spiel>().WithMany()
                        .HasForeignKey("SpielId")
                        .HasConstraintName("fk_sp_spiel"),
                    j =>
                    {
                        j.HasKey("SpielId", "PlattformId")
                            .HasName("PRIMARY")
                            .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });
                        j.ToTable("spielplattform");
                        j.HasIndex(new[] { "PlattformId" }, "idx_sp_plattform");
                        j.IndexerProperty<ulong>("SpielId").HasColumnName("SpielID");
                        j.IndexerProperty<ulong>("PlattformId").HasColumnName("PlattformID");
                    });
        });

        modelBuilder.Entity<Spielsession>(entity =>
        {
            entity.HasKey(e => e.SessionId).HasName("PRIMARY");

            entity.ToTable("spielsession");

            entity.HasIndex(e => new { e.BacklogEintragId, e.Datum }, "idx_session_backlog");

            entity.HasIndex(e => e.Datum, "idx_session_datum");

            entity.Property(e => e.SessionId).HasColumnName("SessionID");
            entity.Property(e => e.BacklogEintragId).HasColumnName("BacklogEintragID");
            entity.Property(e => e.Kommentar).HasColumnType("text");

            entity.HasOne(d => d.BacklogEintrag).WithMany(p => p.Spielsessions)
                .HasForeignKey(d => d.BacklogEintragId)
                .HasConstraintName("fk_session_backlog");
        });

        modelBuilder.Entity<Spielstore>(entity =>
        {
            entity.HasKey(e => new { e.SpielId, e.StoreId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("spielstore");

            entity.HasIndex(e => e.StoreId, "idx_ss_store");

            entity.Property(e => e.SpielId).HasColumnName("SpielID");
            entity.Property(e => e.StoreId).HasColumnName("StoreID");
            entity.Property(e => e.Preis).HasPrecision(6, 2);
            entity.Property(e => e.Url).HasMaxLength(255);

            entity.HasOne(d => d.Spiel).WithMany(p => p.Spielstores)
                .HasForeignKey(d => d.SpielId)
                .HasConstraintName("fk_ss_spiel");

            entity.HasOne(d => d.Store).WithMany(p => p.Spielstores)
                .HasForeignKey(d => d.StoreId)
                .HasConstraintName("fk_ss_store");
        });

        modelBuilder.Entity<Store>(entity =>
        {
            entity.HasKey(e => e.StoreId).HasName("PRIMARY");

            entity.ToTable("store");

            entity.HasIndex(e => e.Name, "Name").IsUnique();

            entity.Property(e => e.StoreId).HasColumnName("StoreID");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Url).HasMaxLength(200);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
