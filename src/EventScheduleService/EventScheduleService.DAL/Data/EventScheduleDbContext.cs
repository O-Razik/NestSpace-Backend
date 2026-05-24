using EventScheduleService.ABS.Models;
using EventScheduleService.ABS.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace EventScheduleService.DAL.Data;

public class EventScheduleDbContext : DbContext
{
    public EventScheduleDbContext(
        DbContextOptions<EventScheduleDbContext> options)
        : base(options)
    {
    }
    
    public EventScheduleDbContext()
        : base(new DbContextOptions<EventScheduleDbContext>())
    {
    }
    
    public DbSet<EventCategory> EventCategories { get; set; } = null!;
    
    public DbSet<EventTag> EventTags { get; set; } = null!;
    
    public DbSet<SoloEvent> SoloEvents { get; set; } = null!;
    
    public DbSet<RegularEvent> RegularEvents { get; set; } = null!;
    
    public DbSet<EventModerator> EventModerators { get; set; } = null!;

    public DbSet<SpaceEventSettings> SpaceEventSettings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EventCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.Color).HasMaxLength(50).HasDefaultValue("#22d3ee");
            entity.Property(e => e.Icon).HasMaxLength(100).HasDefaultValue("ri-stack-line");
            entity.HasMany(ec => ec.SoloEvents).WithOne(se => se.Category)
                .HasForeignKey(se => se.CategoryId).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(ec => ec.RegularEvents).WithOne(re => re.Category)
                .HasForeignKey(re => re.CategoryId).OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<EventTag>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Color).HasMaxLength(255);
            entity.HasMany(et => et.SoloEvents).WithMany(se => se.Tags)
                .UsingEntity<Dictionary<string, object>>(
                    "SoloEventEventTag",
                    j => j.HasOne<SoloEvent>().WithMany()
                        .HasForeignKey("SoloEventId").OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<EventTag>().WithMany()
                        .HasForeignKey("EventTagId").OnDelete(DeleteBehavior.Cascade)
                );
            entity.HasMany(et => et.RegularEvents).WithMany(re => re.Tags)
                .UsingEntity<Dictionary<string, object>>(
                    "RegularEventEventTag",
                    j => j.HasOne<RegularEvent>().WithMany()
                        .HasForeignKey("RegularEventId").OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<EventTag>().WithMany()
                        .HasForeignKey("EventTagId").OnDelete(DeleteBehavior.Cascade)
                );
        });
        
        modelBuilder.Entity<SoloEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.StartDate).HasColumnType("timestamp with time zone");
            entity.Property(e => e.EndDate).HasColumnType("timestamp with time zone");
            entity.Property(e => e.IsYearly).HasColumnType("boolean");
            entity.Property(e => e.SubgroupId).HasColumnType("uuid").IsRequired(false);
        });
        
        modelBuilder.HasPostgresEnum<Day>(schema: "public", name: "day");
        modelBuilder.HasPostgresEnum<Frequency>(schema: "public", name: "frequency");

        modelBuilder.Entity<RegularEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.StartTime).HasColumnType("time");
            entity.Property(e => e.Duration).HasColumnType("time");
            entity.Property(e => e.SubgroupId).HasColumnType("uuid").IsRequired(false);
            
            entity.Property(e => e.TimeZone)
                .HasConversion<string>(
                    v => v.ToString(),
                    v => TimeZoneId.Create(v))
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Day)
                .HasColumnType("day")
                .HasConversion<int>()
                .HasConversion<string>()
                .HasConversion<Day>()
                .IsRequired();

            entity.Property(e => e.Frequency)
                .HasColumnType("frequency")
                .HasConversion<int>()
                .HasConversion<string>()
                .HasConversion<Frequency>()
                .IsRequired();
        });
        
        modelBuilder.Entity<EventModerator>(entity =>
        {
            entity.HasKey(e => new { e.SpaceId, e.UserId });
            entity.Property(e => e.SpaceId).HasColumnType("uuid");
            entity.Property(e => e.UserId).HasColumnType("uuid");
        });

        modelBuilder.Entity<SpaceEventSettings>(entity =>
        {
            entity.HasKey(e => e.SpaceId);
            entity.Property(e => e.SpaceId).HasColumnType("uuid");
            entity.Property(e => e.NumeratorWeekStart)
                .HasColumnType("timestamp with time zone")
                .IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}
