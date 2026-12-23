// Question 1: Notification Factory

// Design a notification system supporting:
// - Email
// - SMS
// - WhatsApp
// Each notification should have a Send() method.

// Create separate factories for each notification type.

internal interface INotification
{
    public void send(string message);
}

internal class EmailNotification : INotification
{
    public void send(string message)
    {
        Console.WriteLine("Email Notification: " + message);
    }
}

internal class SMSNotification : INotification
{
    public void send(string message)
    {
        Console.WriteLine("SMS Notification: " + message);
    }
}

internal class WhatsAppNotification : INotification
{
    public void send(string message)
    {
        Console.WriteLine("WhatsApp Notification: " + message);
    }
}

internal interface INotificationFactory
{
    public INotification createNotification();
}

internal class EmailNotificationFactory : INotificationFactory
{
    public INotification CreateNotification()
    {
        return new EmailNotification();
    }
}

internal class SMSNotificationFactory : INotificationFactory
{
    public INotification CreateNotification()
    {
        return new SMSNotification();
    }
}

internal class WhatsAppNotificationFactory : INotificationFactory
{
    public INotification CreateNotification()
    {
        return new WhatsAppNotification();
    }
}

internal class NotificationClient
{
    private readonly INotification _notification;

    public NotificationClient(INotificationFactory factory)
    {
        _notification = factory.CreateNotification();
    }

    public void ExecuteNotification(string message)
    {
        _notification.send(message);
    }

}

class PracticeQuestion1
{
    public static void Main(string[] args)
    {
        INotificationFactory emailFactory = new EmailNotificationFactory();
        NotificationClient emailClient = new NotificationClient(emailFactory);
        emailClient.ExecuteNotification("Hello via Email!");

        INotificationFactory smsFactory = new SMSNotificationFactory();
        NotificationClient smsClient = new NotificationClient(smsFactory);
        smsClient.ExecuteNotification("Hello via SMS!");

        INotificationFactory whatsappFactory = new WhatsAppNotificationFactory();
        NotificationClient whatsappClient = new NotificationClient(whatsappFactory);
        whatsappClient.ExecuteNotification("Hello via WhatsApp!");  
    }
}