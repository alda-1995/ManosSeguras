using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface IEmailSender
    {
        Task<(bool result, string message)> SendEmailAsync(string email, string subject, string message);
    }
}