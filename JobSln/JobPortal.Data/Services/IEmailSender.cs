namespace JobPortal.Data.Services
{
    public interface IEmailSender
    {
        void SendEmail(string email, string header, string message);
    }
}