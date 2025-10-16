using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ULCompetencyAssessment
{
    public class Utility_CompetencyAssessment
    {
        public string SendEmail(string from, string to, string subject, string msgBody)
        {
            MailMessage message = new MailMessage(from, to);
            message.Subject = subject;
            message.IsBodyHtml = true;
            message.Body = msgBody; 

            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.EnableSsl = true;

            NetworkCredential NetwerkCred = new NetworkCredential("pallavenkat002@gmail.com", "rthc htsg jdtx ulrv");
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = NetwerkCred;
            smtp.Port = 587;

            try
            {
                smtp.Send(message);

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            return "Success";
        }
    }
}
