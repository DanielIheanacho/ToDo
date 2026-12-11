using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ToDo.Models.Models;

namespace ToDo.Data.Configurations
{
    internal class ToDoItemConfiguration : IEntityTypeConfiguration<ToDoItem>
    {

        public void Configure(EntityTypeBuilder<ToDoItem> builder)
        {
            //ToDoItemId Configuration
            builder.HasKey(t => t.ToDoItemId);

            //Title Configuration
            builder.Property(t => t.Title)
                .HasMaxLength(200)
                .IsRequired();

            //Completed At Configuration

            //DueDate Configuration

            //DueTime Configuration

            //Relationship Configuration
            builder.HasMany(t => t.Steps)
                .WithOne()
                .HasForeignKey(s => s.ToDoItemId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
