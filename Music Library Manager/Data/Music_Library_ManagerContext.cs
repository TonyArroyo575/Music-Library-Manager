using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Music_Library_Manager.Models;

namespace Music_Library_Manager.Data
{
    public class Music_Library_ManagerContext : DbContext
    {
        public Music_Library_ManagerContext (DbContextOptions<Music_Library_ManagerContext> options)
            : base(options)
        {
        }

        public DbSet<Music_Library_Manager.Models.Artist> Artist { get; set; } = default!;
        public DbSet<Music_Library_Manager.Models.Album> Album { get; set; } = default!;
        public DbSet<Music_Library_Manager.Models.Song> Song { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Artist → Album
            modelBuilder.Entity<Album>()
                .HasOne(a => a.Artist)
                .WithMany(a => a.Albums)
                .HasForeignKey(a => a.ArtistId);

            // Album → Song
            modelBuilder.Entity<Song>()
                .HasOne(s => s.Album)
                .WithMany(a => a.Songs)
                .HasForeignKey(s => s.AlbumId);
        }
    }
}

