using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCredit.Models
{
    public class EmailRule
    {
        public string Bank {  get; set; }
        public string Name { get; set; }
        public string From { get; set; }
        public string Subject { get; set; }
        public string CategoryLabel { get; set; }
        public string StatusLabel { get; set; }

    }
}
