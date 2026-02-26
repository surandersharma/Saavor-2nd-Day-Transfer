using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaavorService
{
    public class TransactionLog
    {
        public int TransactionLogId { get; set; }
        public string TransactionType { get; set; }
        public Nullable<decimal> TransactionAmount { get; set; }
        public Nullable<decimal> TransferredAmmount { get; set; }
        public Nullable<decimal> AvailableBalance { get; set; }
        public Nullable<decimal> PendingBalance { get; set; }
        public string Description { get; set; }
        public Nullable<int> UserId { get; set; }
        public Nullable<int> ProfileId { get; set; }
        public bool IsTransferred { get; set; }
        public Nullable<int> AccountId { get; set; }
        public Nullable<DateTime> CreateDate { get; set; }
        public int TotalRecord { get; set; }
        public Nullable<decimal> TotalPendingBalance { get; set; }
        public Nullable<decimal> TotalAvailableBalance { get; set; }
        public Nullable<decimal> TotalTransferredAmmount { get; set; }
    }
}
