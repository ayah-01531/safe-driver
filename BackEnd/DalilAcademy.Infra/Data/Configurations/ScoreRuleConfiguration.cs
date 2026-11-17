using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SafeDrive.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Data.Configurations
{
    public class ScoreRuleConfiguration : IEntityTypeConfiguration<ScoreRule>
    {
        public void Configure(EntityTypeBuilder<ScoreRule> builder)
        {
            builder.HasIndex(sr => sr.EventType).IsUnique();
        }
    }
}
