using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Marketplace.Infrastructure.Persistence.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            // Визначаємо первинний ключ
            builder.HasKey(m => m.Id);

            // Визначаємо обов'язковий зовнішній ключ для ChatId
            builder.Property(m => m.ChatId)
                .IsRequired();

            // Визначаємо зв'язок між Message і Chat
            builder.HasOne(m => m.Chat)
                .WithMany(c => c.Messages)  // Chat може мати багато повідомлень
                .HasForeignKey(m => m.ChatId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Messages_Chat_ChatId");  // Видаляти всі повідомлення, якщо видаляється чат

            // Визначаємо обов'язковий зовнішній ключ для SenderId
            builder.Property(m => m.SenderId)
                .IsRequired();

            // Залишаємо лише зв'язок через SenderId без зворотного зв'язку до колекції в User
            builder.HasOne(m => m.Sender)
                .WithMany()  // Немає колекції у User
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);  // Забороняємо видаляти користувача, якщо є пов'язані повідомлення

            // Визначаємо максимальну довжину для тексту повідомлення
            builder.Property(m => m.MessageText)
                .HasMaxLength(100)
                .IsRequired();

            // За замовчуванням IsRead буде false
            builder.Property(m => m.IsRead)
                .HasDefaultValue(false);

            // Визначаємо обов'язкову дату створення
            builder.Property(m => m.CreatedAt)
                .IsRequired();
        }
    }
}
