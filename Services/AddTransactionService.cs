using Google.Apis.Sheets.v4;
using MyCredit.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCredit.Services
{
    public class AddTransactionService
    {
        private readonly Google.Apis.Sheets.v4.SheetsService _sheetsService;

        public AddTransactionService(Google.Apis.Sheets.v4.SheetsService sheetsService)
        {
            _sheetsService = sheetsService;
        }

        public async Task AddTransactionAsync(List<Transaction> transactions)
        {
            var range = "Transactions!B:I";

            var values = new List<IList<object>>();
            foreach (var transaction in transactions) 
            {
                values.Add(
                    new List<object>
                {
                    transaction.Id,
                    transaction.Uid,
                    transaction.Description,
                    transaction.Amount,
                    transaction.CardType,
                    transaction.CardNumber,
                    transaction.Date.ToString("yyyy-MM-dd HH:mm:ss"),
                    transaction.Bank,
                    transaction.TransactionType,
                    });
                
            };

            var body = new Google.Apis.Sheets.v4.Data.ValueRange
            {
                Values = values
            };

            var request = _sheetsService.Spreadsheets.Values.Append(
                body,
                "1S1Re6KFhB-IIsCKmN9YnxRgxJ2Yjy_-tf9y4sQ5MHiI",
                range
            );

            request.ValueInputOption =
                Google.Apis.Sheets.v4.SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.USERENTERED;

            await request.ExecuteAsync();
        }

    }
}
