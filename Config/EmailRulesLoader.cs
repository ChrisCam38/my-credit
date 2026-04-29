using MyCredit.Models;
using System.Text.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCredit.Config
{
    public class EmailRulesLoader
    {
        public static List<EmailRule> Load(string path)
        {
            var json = File.ReadAllText(path);

            return JsonSerializer.Deserialize<List<EmailRule>>(json);
        }
    }
}
