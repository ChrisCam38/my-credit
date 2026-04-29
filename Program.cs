using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using MyCredit.Config;
using MyCredit.Models;
using MyCredit.Services;
using MyCredit.Services.Parser;
using System;


//Autentication in Google
var gooogleAutentication = new GoogleAuthService();
//Autentication credential
var auth = gooogleAutentication.Autenticate();

//Service creation
var googleService = new GoogleClientService();
//Gmail Service - passing the credential
var gService = googleService.createGmailService(auth);
//Sheets Service - passing the credential
var sService = googleService.createSheetsService(auth);


//Service to get and label emails
var mailService = new EmailService(gService);
//Service to post transactions
var sheetsService = new AddTransactionService(sService);

//Rules for query search from JSON file
var rules = EmailRulesLoader.Load("Config/emailRules.json");

//Label creation
var labelService = new LabelService(gService);

var labels = labelService.GetOrCreateLabels(
    new List<string> { "Purchase", "Payment", "Purchase/Processed", "Payment/Processed" }
);

var resolver = new ParserResolver();
var transactions = new List<Transaction>();
//int parsed = 1;
foreach (var rule in rules)
{
    //Console.WriteLine($"Processing {rule.Name}");

    var query = $"from:{rule.From} subject:{rule.Subject} label:{rule.CategoryLabel} -label:{rule.StatusLabel}";

    var emails = mailService.GetEmails(query);
    
    foreach (var email in emails)
    {
        Console.WriteLine(email.Body);

        //Apply label
        await mailService.ApplyLabelAsync(emails, "Purchase/Processed", labels);
        //mailService.ApplyLabel(email, rule.CategoryLabel, labels);

        var parser = resolver.Resolve(email.Body);

        //if (parser == null)
        //{
            //Console.WriteLine("No parser found");
            //continue;
       // }

        var transaction = parser.Parse(email.Body,rule.Bank, rule.CategoryLabel);

        

        transactions.Add(transaction);
        
        //if (transaction != null)
         //parsed++;

        
        //Console.WriteLine($"Parsed transactions: {parsed}");

        //await sheetsService.AddTransactionAsync(transaction);



        //Console.WriteLine($"Id:----------{transaction.Uid}");
        //Console.WriteLine($"Description:-{transaction.Description}");
        //Console.WriteLine($"Amount:------{transaction.Amount}");
        //Console.WriteLine($"Card type:---{transaction.CardType}");
        //Console.WriteLine($"Card number:-{transaction.CardNumber}");
        //Console.WriteLine($"Date:--------{transaction.Date}");
        //Console.WriteLine($"Bank:--------{transaction.Bank}");
        //Console.WriteLine($"Type:--------{transaction.TransactionType}");

    }

    
}
await sheetsService.AddTransactionAsync(transactions);








