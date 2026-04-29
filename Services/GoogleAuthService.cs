using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Sheets.v4;
using Google.Apis.Util.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCredit.Services
{
    internal class GoogleAuthService
    {
        public UserCredential Autenticate()
        {
            //App permissions 
            string[] Scopes = 
            { 
                GmailService.Scope.GmailModify,   //Gmail
                SheetsService.Scope.Spreadsheets  //Google sheets
            };
            //File with credentials
            var stream = new FileStream("credentials.json", FileMode.Open, FileAccess.Read);
            //File with login credentials provided by Google
            string credPath = "token.json";

            //Open autentication in browser to user log in
            var credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                GoogleClientSecrets.FromStream(stream).Secrets,
                Scopes,
                "user",
                CancellationToken.None,
                new FileDataStore(credPath, true)).Result;

            return credential;

        }
    }
}
