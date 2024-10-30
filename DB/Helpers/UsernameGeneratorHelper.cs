using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DB.Helpers
{
    public class UsernameGeneratorHelper
    {
        public static string GenerateUniqueUsername(string email)
        {
            var usernameBase = email.Split('@')[0].ToLower();
            usernameBase = Regex.Replace(usernameBase, "[^a-z0-9]", "");
            usernameBase = usernameBase.Length > 10 ? usernameBase.Substring(0, 10) : usernameBase;

            string uniquePart = Guid.NewGuid().ToString("N").Substring(0, 8);

            string uniqueUsername = $"{usernameBase}_{uniquePart}";

            return uniqueUsername;
        }
    }
}
