using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DB.Helpers
{
    public static class StringHelper
    {
        public static string TruncateHtmlString(string html, int maxLength)
        {
            if (string.IsNullOrEmpty(html))
            {
                return string.Empty;
            }
            var strippedHtml = Regex.Replace(html, "<.*?>", string.Empty);

            if (strippedHtml.Length <= maxLength)
            {
                return strippedHtml;
            }

            var truncated = strippedHtml.Substring(0, maxLength);
            return truncated;
        }
    }
}
