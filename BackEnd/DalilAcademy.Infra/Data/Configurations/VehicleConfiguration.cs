using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Data.Configurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> builder)
        {
            builder.HasIndex(v => v.PlateNumber).IsUnique(); 
            builder.Property(v => v.PlateNumber).IsRequired().HasMaxLength(50);
            builder.Property(v => v.PlateNumber).IsRequired().HasMaxLength(50);

            builder.Property(v => v.Model).IsRequired().HasMaxLength(100);
        }
    }
}
