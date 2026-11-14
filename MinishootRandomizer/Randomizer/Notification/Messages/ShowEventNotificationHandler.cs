using System;

namespace MinishootRandomizer;

public class ShowEventNotificationHandler : IMessageHandler
{
    public void Handle(IMessage message)
    {
        if (!(message is ShowEventNotificationMessage))
        {
            throw new ArgumentException("Message is not of type ShowEventNotificationMessage");
        }

        ShowEventNotificationMessage notificationMessage = (ShowEventNotificationMessage)message;
        notificationMessage.NotificationHUDViewComponent.NotifyEventCompletion(notificationMessage.Event);
    }
}
