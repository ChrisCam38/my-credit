using System.Text.RegularExpressions;
using MyCredit.Models;


namespace MyCredit.Services.Parser
{
    public class LuloBankParser : IParser
    {
        public bool CanParse(string emailBody)
        {
            return emailBody != null;
        }

        public Transaction Parse(string emailBody, string bank, string transactionType)
        {
            var emptyId = "=ROW()-1";
            var description = Regex.Match(emailBody, @"en\s(.+?)\spor");
            var amount = Regex.Match(emailBody, @"\$(\d+)");
            var cardType = Regex.Match(emailBody, @"Origen\s(.+?)\s•");
            var cardNumber = Regex.Match(emailBody, @"tarjeta.*?(\d{4})");
            var date = Regex.Match(emailBody, @"Fecha\s(.+?)\sHora");
            var time = Regex.Match(emailBody, @"Hora\s(.+)\sSi");
            var currentBank = bank;
            var type = transactionType;

            return new Transaction
            {
                Id = emptyId,
                Uid = Guid.NewGuid(),
                Description = description.Success ? description.Groups[1].Value : "UNKNOWN",
                Amount = amount.Success ? decimal.Parse(amount.Groups[1].Value) : 0,
                CardType = cardType.Success ? cardType.Groups[1].Value : "UNKNOWN",
                CardNumber = cardNumber.Success ? cardNumber.Groups[1].Value : "UNKNOWN",
                Date = date.Success ? DateTime.Parse(date.Groups[1].Value + " " + time.Groups[1].Value) : DateTime.Now,
                Bank = currentBank,
                TransactionType = type

            };
        }
    }
}
