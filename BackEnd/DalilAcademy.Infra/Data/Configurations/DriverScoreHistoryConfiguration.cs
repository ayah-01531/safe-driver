using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Data.Configurations
{
    public class DriverScoreHistoryConfiguration : IEntityTypeConfiguration<DriverScoreHistory>
    {
        public void Configure(EntityTypeBuilder<DriverScoreHistory> builder)
        {
            builder.ToTable("DriverScoreHistory");
            builder.HasIndex(dsh => new { dsh.DriverId, dsh.Date }).IsUnique();

            builder.HasOne(dsh => dsh.Driver)
                   .WithMany(u => u.ScoreHistories)
                   .HasForeignKey(dsh => dsh.DriverId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
