using Egzamin_s27343.Models;
using Microsoft.EntityFrameworkCore;

namespace Egzamin_s27343.Data;

public class MusicDbContext : DbContext
{
    public MusicDbContext(DbContextOptions<MusicDbContext> options) : base(options)
    {
    }

    public DbSet<Musician> Musicians { get; set; }
    public DbSet<MusicLabel> MusicLabels { get; set; }
    public DbSet<Album> Albums { get; set; }
    public DbSet<Track> Tracks { get; set; }
    public DbSet<MusicianTrack> MusicianTracks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Musician>(entity =>
        {
            entity.ToTable("Musician");
            entity.HasKey(e => e.IdMusician);

            entity.Property(e => e.FirstName)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Nickname)
                .HasMaxLength(20);
        });

        modelBuilder.Entity<MusicLabel>(entity =>
        {
            entity.ToTable("MusicLabel");
            entity.HasKey(e => e.IdMusicLabel);

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsRequired();
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.ToTable("Album");
            entity.HasKey(e => e.IdAlbum);

            entity.Property(e => e.AlbumName)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(e => e.PublishDate)
                .HasColumnType("datetime")
                .IsRequired();

            entity.HasOne(e => e.MusicLabel)
                .WithMany(e => e.Albums)
                .HasForeignKey(e => e.IdMusicLabel)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Track>(entity =>
        {
            entity.ToTable("Track");
            entity.HasKey(e => e.IdTrack);

            entity.Property(e => e.TrackName)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.Duration)
                .IsRequired();

            entity.HasOne(e => e.MusicAlbum)
                .WithMany(e => e.Tracks)
                .HasForeignKey(e => e.IdMusicAlbum)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MusicianTrack>(entity =>
        {
            entity.ToTable("Musician_Track");
            entity.HasKey(e => new { e.IdTrack, e.IdMusician });

            entity.HasOne(e => e.Track)
                .WithMany(e => e.MusicianTracks)
                .HasForeignKey(e => e.IdTrack)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Musician)
                .WithMany(e => e.MusicianTracks)
                .HasForeignKey(e => e.IdMusician)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MusicLabel>().HasData(
            new MusicLabel { IdMusicLabel = 1, Name = "Universal Music" },
            new MusicLabel { IdMusicLabel = 2, Name = "Sony Music" },
            new MusicLabel { IdMusicLabel = 3, Name = "Warner Music" }
        );

        modelBuilder.Entity<Musician>().HasData(
            new Musician { IdMusician = 1, FirstName = "John", LastName = "Doe", Nickname = "JDoe" },
            new Musician { IdMusician = 2, FirstName = "Paul", LastName = "Smith", Nickname = null },
            new Musician { IdMusician = 3, FirstName = "Emma", LastName = "Brown", Nickname = "EB" },
            new Musician { IdMusician = 4, FirstName = "Anna", LastName = "Nowak", Nickname = null }
        );

        modelBuilder.Entity<Album>().HasData(
            new Album { IdAlbum = 1, AlbumName = "Greatest Hits", PublishDate = new DateTime(2022, 5, 15), IdMusicLabel = 1 },
            new Album { IdAlbum = 2, AlbumName = "Summer Vibes", PublishDate = new DateTime(2021, 8, 10), IdMusicLabel = 2 },
            new Album { IdAlbum = 3, AlbumName = "Classics", PublishDate = new DateTime(2020, 11, 20), IdMusicLabel = 3 }
        );

        modelBuilder.Entity<Track>().HasData(
            new Track { IdTrack = 1, TrackName = "Hit Song 1", Duration = 3.45, IdMusicAlbum = 1 },
            new Track { IdTrack = 2, TrackName = "Hit Song 2", Duration = 4.00, IdMusicAlbum = 1 },
            new Track { IdTrack = 3, TrackName = "Vibe Song 1", Duration = 2.50, IdMusicAlbum = 2 },
            new Track { IdTrack = 4, TrackName = "Classic Tune", Duration = 5.20, IdMusicAlbum = 3 },
            new Track { IdTrack = 5, TrackName = "Demo Track", Duration = 2.15, IdMusicAlbum = null }
        );

        modelBuilder.Entity<MusicianTrack>().HasData(
            new MusicianTrack { IdTrack = 1, IdMusician = 1 },
            new MusicianTrack { IdTrack = 2, IdMusician = 2 },
            new MusicianTrack { IdTrack = 3, IdMusician = 3 },
            new MusicianTrack { IdTrack = 4, IdMusician = 1 },
            new MusicianTrack { IdTrack = 5, IdMusician = 4 }
        );
    }
}