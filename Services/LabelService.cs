using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using System;


namespace MyCredit.Services
{
    public class LabelService
    {

        private readonly GmailService _service;

        public LabelService(GmailService service)
        {
            _service = service;
        }

        public Dictionary<string, string> GetOrCreateLabels(List<string> labelNames)
        {
            //Existing label in mailbox
            var labels = _service.Users.Labels.List("me").Execute().Labels;

            var labelConfig = new Dictionary<string, LabelColor>
            {
                //Green color
                ["Payment"] = new LabelColor
                {
                    TextColor = "#ffffff",
                    BackgroundColor = "#16a765"
                },
                //Red color
                ["Purchase"] = new LabelColor
                {
                    TextColor = "#ffffff",
                    BackgroundColor = "#fb4c2f"
                }
            };

            var result = new Dictionary<string, string>();

            foreach (var labelName in labelNames)
            {
                var existingLabel = labels.FirstOrDefault(l => l.Name == labelName);

                string labelId;

                if (existingLabel != null)
                {
                    labelId = existingLabel.Id;
                }
                else
                {
                    var newLabel = new Label
                    {
                        Name = labelName,
                        Color = labelConfig.ContainsKey(labelName)
                            ? labelConfig[labelName]
                            : new LabelColor
                            {
                                TextColor = "#ffffff",
                                BackgroundColor = "#999999" // Gray by default
                            }
                    };

                    var created = _service.Users.Labels.Create(newLabel, "me").Execute();
                    labelId = created.Id;
                }

                result[labelName] = labelId;
            }

            return result;
        }



    }
}
