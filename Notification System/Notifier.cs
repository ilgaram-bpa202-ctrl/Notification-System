using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_System
{

    public class Notifier
    {
        public delegate void NotificationHandler(string message);

        public NotificationHandler notification;
        public void SendNotification(string message)
        {

        }
    }

    public class EmailService
    {
        public  void SendEmail(string message)
        {
            Console.WriteLine($"Email göndərildi: {message}");
        }
    } 
    
    public class SMSService
    {
        public void SendSMS(string message)
        {
            Console.WriteLine($"Email göndərildi: {message}");
        }
        
        
    } 
    public class PushNotificationService
    {
        public void SendPush(string message)
        {
            Console.WriteLine($"Email göndərildi: {message}");
        }
    }

}
