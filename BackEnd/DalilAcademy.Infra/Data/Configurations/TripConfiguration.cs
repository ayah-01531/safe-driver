using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Data.Configurations
{
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.HasOne(t => t.Driver)
                   .WithMany(u => u.Trips)
                   .HasForeignKey(t => t.DriverId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(t => t.Vehicle)
                   .WithMany(v => v.Trips)
                   .HasForeignKey(t => t.VehicleId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
