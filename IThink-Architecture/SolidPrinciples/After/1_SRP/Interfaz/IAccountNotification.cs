namespace IThink_Architecture.SolidPrinciples.After._1_SRP
{
    public interface IAccountNotification
    {
        /// <summary>Sends a notification email to the specified recipient.</summary>
        /// <param name="recipient">Email address of the recipient.</param>
        /// <param name="subject">Email subject line.</param>
        /// <param name="body">Email body content.</param>
        void SendNotificationEmail(string recipient, string subject, string body);
    }
}
