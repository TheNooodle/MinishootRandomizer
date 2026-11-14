namespace MinishootRandomizer;

public class ShowEventNotificationMessage : IMessage
{
    public MessageQueue MessageQueue => MessageQueue.MainThread;

    private readonly NotificationHUDViewComponent _notificationHUDViewComponent;
    private readonly Event _event;

    public NotificationHUDViewComponent NotificationHUDViewComponent => _notificationHUDViewComponent;
    public Event Event => _event;

    public ShowEventNotificationMessage(NotificationHUDViewComponent notificationHUDViewComponent, Event eventToNotify)
    {
        _notificationHUDViewComponent = notificationHUDViewComponent;
        _event = eventToNotify;
    }
}
