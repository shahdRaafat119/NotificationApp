using System;

namespace NotificationLab
{
    public interface INotificationService
    {
        void SendNotification(string recipient, string message);
    }
    public class EmailNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Email sent to {recipient}: {message}");
        }
    }
    public class SmsNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"SMS sent to {recipient}: {message}");
        }
    }
    public class PushNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Push notification sent to {recipient}: {message}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("shahd@email.com", "Welcome to Clinico!");
            smsService.SendNotification("01278909106", "Your appointment is confirmed.");
            pushService.SendNotification("ShahdApp", "You have a new message.");

            Console.ReadLine();
        }
    }
}