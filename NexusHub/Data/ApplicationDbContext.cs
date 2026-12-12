using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NexusHub.Data.Domain;

namespace NexusHub.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<NexusHub.Data.Domain.UserProfile> UserProfile { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.TaskItem> TaskItem { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.CalendarEvent> CalendarEvent { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.Note> Note { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.Goal> Goal { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.DashboardWidget> DashboardWidget { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.Certificate> Certificate { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.Announcement> Announcement { get; set; } = default!;
        public DbSet<NexusHub.Data.Domain.Bookmark> Bookmark { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UserProfile>()
                .HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<UserProfile>(profile => profile.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TaskItem>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(task => task.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CalendarEvent>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(calendarEvent => calendarEvent.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Note>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(note => note.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Goal>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(goal => goal.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<DashboardWidget>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(widget => widget.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Certificate>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(certificate => certificate.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Announcement>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(announcement => announcement.StaffUserID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Bookmark>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(bookmark => bookmark.UserID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

