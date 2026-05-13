using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    public interface INotification
    {
        void Configure(string recipient, string message);
        void Send();
    }

    public class EmailNotification : INotification
    {
        private string _email = "";
        private string _message = "";

        public void Configure(string recipient, string message)
        {
            _email = recipient;
            _message = message;
        }

        public void Send()
        {
            Console.WriteLine("EMAIL уведомление");
            Console.WriteLine($"Email: {_email}");
            Console.WriteLine($"Сообщение: {_message}");
            Console.WriteLine("Email успешно отправлен.\n");
        }
    }

    public class SMSNotification : INotification
    {
        private string _phone = "";
        private string _message = "";

        public void Configure(string recipient, string message)
        {
            _phone = recipient;
            _message = message;
        }

        public void Send()
        {
            Console.WriteLine("SMS уведомление");
            Console.WriteLine($"Телефон: {_phone}");
            Console.WriteLine($"Сообщение: {_message}");
            Console.WriteLine("SMS успешно отправлено.\n");
        }
    }

    public class PushNotification : INotification
    {
        private string _device = "";
        private string _message = "";

        public void Configure(string recipient, string message)
        {
            _device = recipient;
            _message = message;
        }

        public void Send()
        {
            Console.WriteLine("PUSH уведомление");
            Console.WriteLine($"Устройство: {_device}");
            Console.WriteLine($"Сообщение: {_message}");
            Console.WriteLine("Push-уведомление успешно отправлено.\n");
        }
    }

    public enum NotificationType
    {
        Email,
        SMS,
        Push
    }

    public static class NotificationFactory
    {
        public static INotification CreateNotification(NotificationType type)
        {
            switch (type)
            {
                case NotificationType.Email:
                    return new EmailNotification();

                case NotificationType.SMS:
                    return new SMSNotification();

                case NotificationType.Push:
                    return new PushNotification();

                default:
                    throw new Exception("Неизвестный тип уведомления");
            }
        }
    }

    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string DeviceId { get; set; }

        public NotificationType? PreferredType { get; set; }

        public User(
            string name,
            string email,
            string phone,
            string deviceId,
            NotificationType? preferredType)
        {
            Name = name;
            Email = email;
            Phone = phone;
            DeviceId = deviceId;
            PreferredType = preferredType;
        }
    }

    public class NotificationService
    {
        public void SendNotification(
            User user,
            string message,
            bool isUrgent)
        {
            NotificationType selectedType;
            if (isUrgent)
            {
                selectedType = NotificationType.SMS;
            }
            else if (user.PreferredType.HasValue)
            {
                selectedType = user.PreferredType.Value;
            }
            else
            {
                selectedType = NotificationType.Push;
            }

            INotification notification =
                NotificationFactory.CreateNotification(selectedType);

            string recipient = GetRecipient(user, selectedType);

            notification.Configure(recipient, message);

            try
            {
                notification.Send();

                Console.WriteLine("ЛОГ: уведомление доставлено.");
            }
            catch
            {
                Console.WriteLine("Ошибка отправки. Повторная попытка...");
                notification.Send();
            }

            Console.WriteLine();
        }

        private string GetRecipient(User user, NotificationType type)
        {
            switch (type)
            {
                case NotificationType.Email:
                    return user.Email;

                case NotificationType.SMS:
                    return user.Phone;

                case NotificationType.Push:
                    return user.DeviceId;

                default:
                    return "";
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            NotificationService service = new NotificationService();
            User user1 = new User(
                "Anel",
                "anelka@gmail.com",
                "+77078950837",
                "DEVICE-001",
                NotificationType.Email);

            User user2 = new User(
                "Katya",
                "katya_77@gmail.com",
                "+77072720182",
                "DEVICE-002",
                null);

            service.SendNotification(
                user1,
                "Ваш баланс успешно обновлен.",
                false);

            service.SendNotification(
                user1,
                "Подозрительная активность в аккаунте!",
                true);

            service.SendNotification(
                user2,
                "Новое предложение от банка.",
                false);

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}