using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR03.UsersClasses
{
    public class StringPair
    {
        public string EmailAdress { get; set; } 
        public string Name { get; set; }        

        public StringPair(string emailAdress, string name)
        {
            EmailAdress = String.IsNullOrWhiteSpace(emailAdress) ?
            throw new Exception("Нельзя вставлять пробелы или пустое значение!") :
            emailAdress;

            Name = String.IsNullOrWhiteSpace(name) ?
            throw new Exception("Нельзя вставлять пробелы или пустое значение!") :
            name;
        }
    }

    public class InfoEmailSending
    {
        public InfoEmailSending(string smtpClientAdress,
            StringPair emailAdressFrom,
            string emailPassword,
            StringPair emailAdressTo,
            string subject, 
            string body)
        {
            SmtpClientAdress = String.IsNullOrWhiteSpace(smtpClientAdress) ? 
            throw new Exception("Нельзя вставлять пробелы или пустое значение!") : 
            smtpClientAdress;

            EmailPassword = String.IsNullOrWhiteSpace(emailPassword) ? 
            throw new Exception("Нельзя вставлять пробелы или пустое значение!") : 
            emailPassword;

            Subject = subject ?? throw new ArgumentException(nameof(subject));
            
            Body = body ?? throw new ArgumentException(nameof (body));

            EmailAdressFrom = emailAdressFrom ?? throw new ArgumentException(nameof(emailAdressFrom));
            
            EmailAdressTo = emailAdressTo ?? throw new ArgumentException(nameof(emailAdressTo));
        }

        public string SmtpClientAdress { get; set; }
        public string EmailPassword { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public StringPair EmailAdressFrom { get; set; }
        public StringPair EmailAdressTo { get; set; }
    }
}
