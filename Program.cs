using System.Net.Mail;
using Twilio;


public class OrderService
{
    // private string customerEmail;
    // private string customerPhone;

    public void PlaceOrder(string email, string phone, string body)
    {
        Console.WriteLine("Order CONFIRMED");
        SmtpClient smtp = new SmtpClient();
        smtp.Send("from@email.com", email, "Order", body);
        TwilioClient.Init(phone, body);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        OrderService orderService = new OrderService();

        orderService.PlaceOrder(
            "customer@example.com",
            "+0000",
            "body."
        );
    }
}