using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MPA201_Fastkart.Models;

namespace MPA201_Fastkart.Configurations;

public class AppUserChatConfiguration : IEntityTypeConfiguration<AppUserChat>
{
    public void Configure(EntityTypeBuilder<AppUserChat> builder)
    {
        //builder.HasKey(auc => new { auc.AppUserId, auc.ChatId });
        builder.HasIndex(auc => new { auc.AppUserId, auc.ChatId }).IsUnique();

        builder.HasOne(auc => auc.AppUser)
            .WithMany(au => au.AppUserChats)
            .HasForeignKey(auc => auc.AppUserId);
        builder.HasOne(auc => auc.Chat)
            .WithMany(c => c.AppUserChats)
            .HasForeignKey(auc => auc.ChatId);
    }
}
