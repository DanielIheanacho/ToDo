using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDo.Models.Models;

namespace ToDo.Data.Configurations
{
    internal class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            //UserId Configuration
            builder.HasKey(u => u.UserId);

            //FirstName Configuration
            builder.Property(u => u.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            //LastName Configuration
            builder.Property(u => u.LastName)
                .HasMaxLength(100)
                .IsRequired();

            //Email Configuration
            builder.Property(u => u.Email)
                .HasMaxLength(254)
                .IsRequired();

            builder.HasIndex(u => u.Email)
                .IsUnique();

            //PasswordHash Configuration
            builder.Property(u => u.PasswordHash)
                .HasMaxLength(512)
                .IsRequired();

            //IsActive Configuration
            builder.Property(u => u.IsActive)
                .HasDefaultValue(true);

            //IsProgrammer Configuration
            builder.Property(u => u.IsProgrammer)
                .HasDefaultValue(false);

            //Relationship Configuration
            builder.HasMany(u => u.ToDoItems)
                .WithOne()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
