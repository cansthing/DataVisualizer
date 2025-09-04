using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Diagnostics;

namespace BRest
{
    internal class Regex
    {
        public static string GetEmailDomain(string email)
        {
            // Regular expression to match the domain part of an email address
            string pattern = @"@(?<anbieter>[\w-]+)\.";

            Match match = System.Text.RegularExpressions.Regex.Match(email, pattern);
            if (match.Success)
                return match.Groups["anbieter"].Value;
            else
                Debug.WriteLine("Kein Anbieter gefunden.");

            return string.Empty; 
        }
        public static string EditPhoneNumber(string phoneNumber)
        {
            string entfernen = "-";
            return System.Text.RegularExpressions.Regex.Replace(phoneNumber, entfernen, "");
        }
    }
}
