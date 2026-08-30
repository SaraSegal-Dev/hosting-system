using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using HostingSystem.Core.Models;
using Hosting_System.Core.Models;

namespace HostingSystem.Data;
public class Context : DbContext
{
    public Context(DbContextOptions<Context> options) : base(options)
    {
    }
    public DbSet<User> users { get; set; }
    public DbSet<HostingListing> hostingListings 
    { get; set; }

    public DbSet<Booking> bookings { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    optionsBuilder.UseSqlServer(
    //        "Server=LAPTOP-NHI714PI;Database=Hosting;Trusted_Connection=True;TrustServerCertificate=True",
    //        x => x.UseNetTopologySuite()
    //    );
    //}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.HostingList)
            .WithMany()
            .HasForeignKey(b => b.ListingId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Initiator)
            .WithMany()
            .HasForeignKey(b => b.InitiatorId)
            .OnDelete(DeleteBehavior.Restrict);

        
    }
}
