using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCredit.Services.Parser
{
    public class ParserResolver
    {
        private readonly List<IParser> _parsers;

        public ParserResolver()
        {
            _parsers = new List<IParser>
            {
                new LuloBankParser()
            };
        }

        public IParser Resolve(string emailBody)
        {
            return _parsers.FirstOrDefault(p => p.CanParse(emailBody));
        }
    }
}
