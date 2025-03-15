using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Marketplace.Domain.Entities;
public class Message : IEntity
{
    public Guid Id { get; private set; }
    public Guid ChatId { get; private set; }
    public Chat Chat { get; private set; }
    public Guid SenderId { get; private set; }
    public User Sender { get; private set; } //Company?
    public string MessageText { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Message() { }
    public Message(
        Guid chatId, 
        Guid senderId, 
        string messageText
        )
    {
        if (chatId == Guid.Empty)
            throw new ArgumentNullException(nameof(chatId));
        if (senderId == Guid.Empty)
            throw new ArgumentNullException(nameof(senderId));
        if (string.IsNullOrWhiteSpace(messageText))
            throw new ArgumentNullException(nameof(messageText));
        if (messageText.Length > 100)
            throw new ArgumentException("Довжина повідомлення не має перевищувати 100 символів.", nameof(messageText));

        //validation

        Id = Guid.NewGuid();
        ChatId = chatId;
        SenderId = senderId;
        MessageText = messageText;
        IsRead = false;
        CreatedAt = DateTime.Now;
    }
    public void Read()
    {
        IsRead = true;
    }
}
