using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDo.Models.Models;

namespace ToDo.Data.Configurations
{
    internal class StepConfiguration : IEntityTypeConfiguration<Step>
    {
        public void Configure(EntityTypeBuilder<Step> builder)
        {
            //StepId Configuration
            builder.HasKey(s => s.StepId);

            //Title Configuration
            builder.Property(s => s.Title)
                .HasMaxLength(200)
                .IsRequired();
            
            //CompletedAt Configuration

        }
    }
}
