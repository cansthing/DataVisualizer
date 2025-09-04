using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BRest.Model
{
    internal class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string  Phone { get; set; }
        public string Email { get; set; }
        public string MailAnbieter { get; set; }
        public string Country { get; set; }
    }
}
