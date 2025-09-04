using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Dal.Do;

public partial class serverContext : DbContext
{
    public serverContext(DbContextOptions<serverContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bride> Brides { get; set; }

    public virtual DbSet<Meeting> Meetings { get; set; }

    public virtual DbSet<Practy> Practies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bride>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC079BE617A5");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Cell)
                .HasMaxLength(10)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS")
                .HasColumnName("cell");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        modelBuilder.Entity<Meeting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC077572F0B6");

            entity.ToTable("Meeting");

            entity.Property(e => e.Time).HasColumnType("datetime");

            entity.HasOne(d => d.Brides).WithMany(p => p.Meetings)
                .HasForeignKey(d => d.BridesId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("MeetingBrides");

            entity.HasOne(d => d.Practy).WithMany(p => p.Meetings)
                .HasForeignKey(d => d.PractyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("MeetingPracty");
        });

        modelBuilder.Entity<Practy>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tmp_ms_x__3214EC07FBC2BE88");

            entity.ToTable("Practy");

            entity.Property(e => e.ClassCall)
                .HasMaxLength(10)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
            entity.Property(e => e.ClassName)
                .HasMaxLength(50)
                .UseCollation("SQL_Latin1_General_CP1_CI_AS");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
