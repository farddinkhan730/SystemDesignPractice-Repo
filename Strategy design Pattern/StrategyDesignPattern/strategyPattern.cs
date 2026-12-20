
// Strategy Design Pattern
// The Strategy Design Pattern defines a family of algorithms, encapsulates each one, and makes them interchangeable.
// Strategy lets the algorithm vary independently from clients that use it.
// In this example, we will implement a notification system that can send notifications via different channels (Email, Push, SMS) using the Strategy Design Pattern.

// Strategy interface
public interface INotificationStrategy{

    void Notification(string message);
}


// Concrete Strategy classes
    class EmailNotificationConcrete :INotificationStrategy
    {
        public void Notification(string message)
        {
            Console.WriteLine("Email Notification: " + message);
        }
    }
// Concrete Strategy classes
    class PushNotificationConcrete : INotificationStrategy
    {
        public void Notification(string message)
        {
            Console.WriteLine("Push Notification: " + message);
        }
    }
// Concrete Strategy classes
    class SMSNotificationConcrete : INotificationStrategy
    {
        public void Notification(string message)
        {
            Console.WriteLine("SMS Notification: " + message);
        }
    }

//Context link btween client and strategy
class NotificationSystemContext
{
    INotificationStrategy _notificationStrategy;

    NotificationSystemContext(INotificationStrategy notificationStrategy)
    {
        _notificationStrategy = notificationStrategy;
    }

    public void Notify(string message)
    {
        _notificationStrategy.Notification(message);
    }

}
//Client
public class StrategyPattern
{
    public static void Main(string[] args)
    {
        NotificationSystemContext notificationSystem = new NotificationSystemContext(new EmailNotificationConcrete());
        notificationSystem.Notify("Hello via Email!");
    }
}