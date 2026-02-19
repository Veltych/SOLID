namespace SOLID_Fundamentals  //DIP
{
    using System;
    public interface IMessageService
    {
        void Send(string recipient, string message);
    }
    public class EmailService : IMessageService
    {
        public void Send(string recipient, string message)
        {
            Console.WriteLine($"Sending email to {recipient}: {message}");
        }
    }
    public class SmsService : IMessageService
    {
        public void Send(string phoneNumber, string message)
        {
            Console.WriteLine($"Sending SMS to {phoneNumber}: {message}");
        }
    }
    public class OrderService
    {
        private readonly IMessageService _emailService;
        private readonly IMessageService _smsService;
        public OrderService(IMessageService emailService, IMessageService smsService)
        {
            _emailService = emailService;
            _smsService = smsService;
        }
        public void PlaceOrder(Order order)
        {
            _emailService.Send(order.CustomerEmail, "Your order has been placed");
            _smsService.Send(order.CustomerPhone, "Your order has been placed");
        }
    }
    public class NotificationService
    {
        private readonly IMessageService _messageService;

        public NotificationService(IMessageService messageService)
        {
            _messageService = messageService;
        }
        public void SendPromotion(string email, string promotion)
        {
            _messageService.Send(email, promotion);
        }
    }
}
