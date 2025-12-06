using Microsoft.EntityFrameworkCore;
using SistemNotaris.Api.Abstraction;
using SistemNotaris.Api.Entities;

namespace SistemNotaris.Api;

public sealed class ApplicationDbContext : DbContext,IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions options)
        : base(options)
    {
    }
    public DbSet<TrackingAktaUpdates> TrackingAktaUpdates { get; set; }
    public DbSet<Karyawan> Karyawan { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<TrackingAkta> TrackingAkta { get; set; }
    public DbSet<Akta> Akta { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Update Akta to include Util
        // modelBuilder.Entity<TrackingAktaUpdates>()
        //     .HasOne(t => t.Karyawan)
        //     .WithMany(k => k.TrackingAktaUpdates)
        //     .HasForeignKey(t => t.KaryawanId)
        //     .OnDelete(DeleteBehavior.Cascade);
        // Configure Util to include Akta
        modelBuilder.Entity<TrackingAkta>()
            .HasOne(t => t.Akta)
            .WithOne(a => a.TrackingAkta)
            .HasForeignKey<TrackingAkta>(t => t.AktaId)
            .OnDelete(DeleteBehavior.Cascade);
        // configure key
        modelBuilder.Entity<TrackingAkta>()
            .HasKey(t => t.AktaId);
        // Configure Util to include KaryawanSekarang
        modelBuilder.Entity<TrackingAkta>()
            .HasOne(t => t.KaryawanSekarang)
            .WithMany(k => k.TrackingAkta)
            .HasForeignKey(t => t.KaryawanId)
            .OnDelete(DeleteBehavior.Restrict);
        // Configure TrackingAktaUpdates to include Util
        modelBuilder.Entity<TrackingAktaUpdates>()
            .HasOne(t => t.TrackingAkta)
            .WithMany(t => t.TrackingAktaUpdates)
            .HasForeignKey(t => t.TrackingAktaId)
            .OnDelete(DeleteBehavior.Cascade);
        // Configure TrackingAktaUpdates to include Karyawan
        modelBuilder.Entity<TrackingAktaUpdates>()
            .HasOne(t => t.Karyawan)
            .WithMany(k => k.TrackingAktaUpdates)
            .HasForeignKey(t => t.KaryawanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}