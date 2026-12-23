
// Question: Notification System using Strategy + Factory Method

// Design a notification system supporting:
// - Email
// - SMS
// - WhatsApp
// - Push Notification
// Requirements:
// 1. Each notification must implement INotificationStrategy.
// 2. Each notification must have a Send() method.
// 3. Create an abstract NotificationFactory.
// 4. Create separate concrete factories for each notification.
// 5. Create a NotificationProcessor that accepts the factory through its constructor.
// 6. The processor should send notifications without knowing the concrete notification type.


interface INotificationStrategy
{
    public void Send(string message);
}

class EmailNotification : INotificationStrategy
{
    public void Send(string message)
    {
        Console.WriteLine("Email Notification: " + message);
    }
}


class SMSNotification : INotificationStrategy
{
    public void Send(string message)
    {
        Console.WriteLine("SMS Notification: " + message);
    }
}

class WhatsAppNotification : INotificationStrategy
{
    public void Send(string message)
    {
        Console.WriteLine("WhatsApp Notification: " + message);
    }
}


class PushNotification : INotificationStrategy
{
    public void Send(string message)
    {
        Console.WriteLine("Push Notification: " + message);
    }
}

class TelegramNotification : INotificationStrategy
{
    public void Send(string message)
    {
        Console.WriteLine("Telegram Notification: " + message);
    }
}

interface INotificationFactory
{
    public INotificationStrategy CreateNotification();
}

class EmailNotificationFactory : InotificationFactory
{
    public INotificationStrategy CreateNotification()
    {
        return new EmailNotification();
    }
}


class SMSNotificationFactory : InotificationFactory
{
    public INotificationStrategy CreateNotification()
    {
        return new SMSNotification();
    }
}


class WhatsAppNotificationFactory : InotificationFactory
{
    public INotificationStrategy CreateNotification()
    {
        return new WhatsAppNotification();
    }
}


class PushNotificationFactory : InotificationFactory
{
    public INotificationStrategy CreateNotification()
    {
        return new PushNotification();
    }
}

class TelegramNotificationFactory : InotificationFactory
{
    public INotificationStrategy CreateNotification()
    {
        return new TelegramNotification();
    }
}

class NotificationProcesson
{
    private readonly INotificationStrategy _notification;

    public NotificationProcessor(INotificationFactory factory)
    {
        _notification = factory.CreateNotification();
    }

    public void SendNotification(string message)
    {
        _notification.Send(message);
    }
}
class NotificationCLient
{
    public static void Main(string[] args)
    {
        INotifiationFactory factory = new EmailNotificationFactory();
        NotificationProcessor processor = new NotificationProcessor(factory);
        processor.SendNotification("Hello via Email!");

        factory = new SMSNotificationFactory();
        processor = new NotificationProcessor(factory);
        processor.SendNotification("Hello via SMS!");

        factory = new WhatsAppNotificationFactory();
        processor = new NotificationProcessor(factory);
        processor.SendNotification("Hello via WhatsApp!");

        factory = new PushNotificationFactory();
        processor = new NotificationProcessor(factory);
        processor.SendNotification("Hello via Push Notification!");


        factory = new TelegramNotificationFactory();
        processor = new NotificationProcessor(factory);
        processor.SendNotification("Hello via Telegram!");

        
    }
}