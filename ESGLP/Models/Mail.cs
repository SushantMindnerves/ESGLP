using System;
using System.Configuration;
using System.Net.Mail;
using System.Net;
using System.IO;
using ESGLP.DAL;

namespace ESGLP.Models
{
    public class Mail
    {
        public static string LDAPPath = ConfigurationManager.AppSettings["LDAPPath"].ToString();
        public static string LDAPUserName = ConfigurationManager.AppSettings["LDAPUser"].ToString();
        public static string LDAPPassword = ConfigurationManager.AppSettings["LDAPPassword"].ToString();
        VideoDal dciDal = new VideoDal();
   
        public bool SendMailWithCertificate(string toEmail, string subject, string bodyHtml, byte[] pdfBytes, string attachmentName, string ccEmail = null)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(Convert.ToString(ConfigurationManager.AppSettings["AppAlertMailID"]), Convert.ToString(ConfigurationManager.AppSettings["AppAlertName"]));
                bool isUAT = Convert.ToBoolean(ConfigurationManager.AppSettings["IsUATActive"]);

                // TO
                if (isUAT)
                {
                    toEmail = Convert.ToString(ConfigurationManager.AppSettings["ToMail"]);
                }
                if (!string.IsNullOrEmpty(toEmail))
                {
                    toEmail = toEmail.Replace(";", ",");
                    string[] mailTo = toEmail.Split(',');
                    foreach (var mailAddr in mailTo)
                    {
                        if (!string.IsNullOrEmpty(mailAddr))
                            mail.To.Add(mailAddr.Trim());
                    }
                }
                // CC
                string ccList = ccEmail;
                //if (isUAT)
                //{
                    ccList = Convert.ToString(ConfigurationManager.AppSettings["CCMail"]);
                    ccList = ccList.Replace(";", ",");
                    string[] mailCc = ccList.Split(',');
                    foreach (var ccAddr in mailCc)
                    {
                        if (!string.IsNullOrEmpty(ccAddr))
                            mail.CC.Add(ccAddr.Trim());
                    }
                //}
                //if (!string.IsNullOrEmpty(ccList))
                //{
                //    ccList = ccList.Replace(";", ",");
                //    string[] mailCc = ccList.Split(',');
                //    foreach (var ccAddr in mailCc)
                //    {
                //        if (!string.IsNullOrEmpty(ccAddr))
                //            mail.CC.Add(ccAddr.Trim());
                //    }
                //}

                // BCC
                string mailBCC = Convert.ToString(ConfigurationManager.AppSettings["BCCMail"]);
                if (!string.IsNullOrEmpty(mailBCC))
                {
                    mailBCC = mailBCC.Replace(";", ",");
                    string[] mailbcc = mailBCC.Split(',');
                    foreach (var bccAddr in mailbcc)
                    {
                        if (!string.IsNullOrEmpty(bccAddr))
                            mail.Bcc.Add(bccAddr.Trim());
                    }
                }

                mail.Subject = subject;
                mail.Body = bodyHtml;
                mail.IsBodyHtml = true;

                // Attach PDF
                if (pdfBytes != null && pdfBytes.Length > 0)
                {
                    Attachment attachment = new Attachment(new MemoryStream(pdfBytes), attachmentName, "application/pdf");
                    mail.Attachments.Add(attachment);
                }

                SmtpClient smtp = new SmtpClient(Convert.ToString(ConfigurationManager.AppSettings["SMTPClient"]));
                smtp.Port = 25;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                smtp.Send(mail);
                smtp.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                // Optionally log ex
                return false;
            }
        }
    }
}