using LR3_Васильченко.UsersClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace LR3_Васильченко.UsersClasses
{
    internal class SendingEmail
    {
        private InfoEmailSending InfoEmailSending { get; set; }

        public SendingEmail(InfoEmailSending infoEmailSending)
        {
            InfoEmailSending = infoEmailSending
            ?? throw new ArgumentNullException(nameof(infoEmailSending));
        }

        public void Send()
        {
            try
            {
                SmtpClient mySmtpClient =
                    new SmtpClient(InfoEmailSending.SmptClientAdress);

                mySmtpClient.UseDefaultCredentials = false;
                mySmtpClient.EnableSsl = true;

                NetworkCredential basicAuthenticationInfo = new
                    NetworkCredential(
                    InfoEmailSending.EmailAdressFrom.EmailAdress,
                    InfoEmailSending.EmailPassword);

                mySmtpClient.Credentials = basicAuthenticationInfo;

                MailAddress from = new MailAddress(
                InfoEmailSending.EmailAdressFrom.EmailAdress,
                InfoEmailSending.EmailAdressFrom.Name);
                // Добавляем адрес куда будет отправлнено сообщение
                MailAddress to = new MailAddress(
                InfoEmailSending.EmailAdressTo.EmailAdress,
                InfoEmailSending.EmailAdressTo.Name);

                MailMessage myMail = new MailMessage(from, to);

                MailAddress replyTo =
                    new MailAddress(InfoEmailSending.EmailAdressFrom.EmailAdress);
                myMail.ReplyToList.Add(replyTo);

                //Выбираем кодировку символов в письме
                //B нашем случае UTF8
                Encoding encoding = Encoding.UTF8;

                //Задаём значение Заголовка и его кодировку
                myMail.Subject = InfoEmailSending.Subject;
                myMail.SubjectEncoding = encoding;

                // Задаём значение Сообщения и его кодировку
                myMail.Body = InfoEmailSending.Body;
                myMail.BodyEncoding = encoding;

                // Отправляем письмо
                mySmtpClient.Send(myMail);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}