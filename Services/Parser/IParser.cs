using MyCredit.Models;

namespace MyCredit.Services.Parser
{
    public interface IParser
    {
        bool CanParse(string emailBody);

        Transaction Parse(string emailBody, string bank, string transactionType);
    }
}
