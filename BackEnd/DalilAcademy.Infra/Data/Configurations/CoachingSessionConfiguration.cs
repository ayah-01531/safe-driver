using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

public class CoachingSessionConfiguration : IEntityTypeConfiguration<CoachingSession>
{
    public void Configure(EntityTypeBuilder<CoachingSession> builder)
    {
        builder.Property(cs => cs.Status).IsConcurrencyToken();

        builder.HasOne(cs => cs.Driver)
               .WithMany(u => u.DriverCoachingSessions)
               .HasForeignKey(cs => cs.DriverId)
               .OnDelete(DeleteBehavior.Restrict); 

        builder.HasOne(cs => cs.Manager)
               .WithMany(u => u.ManagerCoachingSessions)
               .HasForeignKey(cs => cs.ManagerId)
               .OnDelete(DeleteBehavior.Restrict); 

      
        builder.HasMany(cs => cs.DrivingEvents)
               .WithMany(de => de.CoachingSessions)
               .UsingEntity<Dictionary<string, object>>(
                   "CoachingSessionEvent",
                   j => j.HasOne<DrivingEvent>().WithMany().HasForeignKey("DrivingEventId").OnDelete(DeleteBehavior.Cascade),
                   j => j.HasOne<CoachingSession>().WithMany().HasForeignKey("CoachingSessionId").OnDelete(DeleteBehavior.Cascade),
                   j => j.ToTable("CoachingSessionEvent")
               ); 
    }
}

