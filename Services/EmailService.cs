using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using MyCredit.Config;
using MyCredit.Models;
using MyCredit.Services;
using System.Text;
using System.Text.Json;

namespace MyCredit.Services
{
    public class EmailService
    {
        private readonly GmailService _service;

        public EmailService(GmailService service)
        {
            _service = service;
        }
        //Get All email
        internal List<Email> GetEmails(string query)
        {
            var result = new List<Email>();

            var request = _service.Users.Messages.List("me");
            request.LabelIds = "INBOX";
            request.Q = query;
            request.MaxResults = 30;

            do
            {
                var response = request.Execute();

                if (response.Messages == null)
                    break;

                foreach (var msg in response.Messages)
                {
                    if (result.Count >= request.MaxResults)
                        return result;

                    var fullMessage = _service.Users.Messages.Get("me", msg.Id).Execute();

                    string body = GetEmailBody(fullMessage.Payload);

                    result.Add(new Email
                    {
                        Id = msg.Id,
                        Body = fullMessage.Snippet,
                    });
                }

                // Pagination to get all emails
                request.PageToken = response.NextPageToken;

            } while (!string.IsNullOrEmpty(request.PageToken));

            return result;

        }

        //Get Email Payload
        string GetEmailBody(Google.Apis.Gmail.v1.Data.MessagePart payload)
        {
            if (payload != null && payload.Body.Data != null)
            {
                return DecodeBase64(payload.Body.Data);
            }

            if (payload.Parts != null)
            {
                foreach (var part in payload.Parts)
                {
                    if (part.MimeType == "text/plain" && part.Body?.Data != null)
                    {
                        return DecodeBase64(part.Body.Data);
                    }
                }
            }

            return "";

        }
        //Decode email body
        string DecodeBase64(string input)
        {
            string fixedInput = input.Replace('-', '+').Replace('_', '/');
            byte[] bytes = Convert.FromBase64String(fixedInput);
            return Encoding.UTF8.GetString(bytes);
        }


        //Apply label to batch of emails
        internal async Task ApplyLabelAsync(List<Email> emails, string labelName, Dictionary<string, string> labelIds)
        {
            //Validate if label exist
            if (!labelIds.TryGetValue(labelName, out var labelId))
            {
                Console.WriteLine($"Label '{labelName}' not found");
                return;
            }

            // Extract id of emails
            var messageIds = emails
                .Select(e => e.Id)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
                .ToList();

            if (!messageIds.Any())
            {
                Console.WriteLine("No messages to label");
                return;
            }

            // Label emails in one request
            var batchRequest = new Google.Apis.Gmail.v1.Data.BatchModifyMessagesRequest
            {
                Ids = messageIds,
                AddLabelIds = new List<string> { labelId }
            };

            await _service.Users.Messages
                .BatchModify(batchRequest, "me")
                .ExecuteAsync();
        }


    }
}
