using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Data.Configurations
{
    public class DrivingEventConfiguration : IEntityTypeConfiguration<DrivingEvent>
    {
        public void Configure(EntityTypeBuilder<DrivingEvent> builder)
        {
            builder.HasOne(e => e.Trip)
                   .WithMany(t => t.DrivingEvents)
                   .HasForeignKey(e => e.TripId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.ReviewedBy)
                   .WithMany(u => u.ReviewedEvents)
                   .HasForeignKey(e => e.ReviewedById)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}