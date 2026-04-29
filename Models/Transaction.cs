using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCredit.Models
{
    public class Transaction
    {
        public string Id { get; set; }
        public Guid Uid { get; set; }
        public required string Description { get; set; }
        public required decimal Amount { get; set; }
        public string? CardType{ get; set; }
        public string? CardNumber { get; set; }
        public DateTime Date {  get; set; }
        public required string Bank { get; set; }
        public required string TransactionType { get; set; }

    }
}
