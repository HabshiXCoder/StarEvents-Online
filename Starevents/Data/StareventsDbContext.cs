using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Starevents.Models;

namespace Starevents.Data
{
    public class StareventsDbContext : IdentityDbContext<ApplicationUser>
    {
        public StareventsDbContext(DbContextOptions<StareventsDbContext> options)
            : base(options)
        { }

        // Entity DbSets (initialized for nullability safety)
        public DbSet<Event> Events { get; set; } = default!;
        public DbSet<Venue> Venues { get; set; } = default!;
        public DbSet<Ticket> Tickets { get; set; } = default!;
        public DbSet<Payment> Payments { get; set; } = default!;
        public DbSet<PromoCode> PromoCodes { get; set; } = default!;
        public DbSet<GenericDetail> GenericDetails { get; set; } = default!;
        public DbSet<Category> Categories { get; set; } = default!;
        public DbSet<Report> Reports { get; set; } = default!;
        public DbSet<ContactMessage> ContactMessages { get; set; } = default!; // Added for contact form submissions

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationship configurations
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Venue)
                .WithMany(v => v.Events)
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>()
                .HasOne(e => e.Organizer)
                .WithMany(u => u.OrganizedEvents)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>()
                .HasOne(e => e.Category)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // <-- CHANGED from SetNull to Restrict

            // Here, Ticket.Event is required (NOT nullable)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Event)
                .WithMany(e => e.Tickets)
                .HasForeignKey(t => t.EventId)
                .IsRequired() // Make Event required for Ticket
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.User)
                .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PromoCode>()
                .HasOne(p => p.Organizer)
                .WithMany(u => u.PromoCodes)
                .HasForeignKey(p => p.OrganizerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Decimal precision fixes for EF Core SQL Server
            modelBuilder.Entity<Event>()
                .Property(e => e.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Report>()
                .Property(r => r.TotalRevenue)
                .HasColumnType("decimal(18,2)");

            // ContactMessage configuration (Encapsulation, High Cohesion)
            modelBuilder.Entity<ContactMessage>()
                .Property(c => c.Name)
                .HasMaxLength(60);

            modelBuilder.Entity<ContactMessage>()
                .Property(c => c.Email)
                .HasMaxLength(80);

            modelBuilder.Entity<ContactMessage>()
                .Property(c => c.Subject)
                .HasMaxLength(100);

            modelBuilder.Entity<ContactMessage>()
                .Property(c => c.Message)
                .HasMaxLength(600);

            // Organizer/Role/Organization property configuration
            modelBuilder.Entity<ApplicationUser>()
                .Property(u => u.Role)
                .HasMaxLength(32);

            modelBuilder.Entity<ApplicationUser>()
                .Property(u => u.Organization)
                .HasMaxLength(60);

            // EventDate property configuration
            modelBuilder.Entity<Event>()
                .Property(e => e.EventDate)
                .IsRequired();

            // Add additional configurations as needed for new properties
        }
    }
}