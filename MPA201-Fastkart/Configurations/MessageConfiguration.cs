using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MPA201_Fastkart.Models;

namespace MPA201_Fastkart.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.Property(m => m.Content)
            .IsRequired()
            .HasMaxLength(1000);

        builder.HasOne(m => m.Chat)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ChatId);
        builder.HasOne(m => m.AppUser)
            .WithMany(au => au.Messages)
            .HasForeignKey(m => m.AppUserId);
    }
}