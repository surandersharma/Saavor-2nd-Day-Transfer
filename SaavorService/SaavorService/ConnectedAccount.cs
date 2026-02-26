using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaavorService
{
    public class ConnectedAccount
    {
        public int ProfileId { get; set; }
        public int AccountId { get; set; }
        public string StripeAccountId { get; set; }
        public string AccountType { get; set; }
        public string Email { get; set; }
        public string BusinessType { get; set; }
        public string Country { get; set; }
        public bool Enabled { get; set; }
        public DateTime CreatedDate { get; set; }
        public int TotalRecord { get; set; }
        public int UserId { get; set; }
        public string Timezone { get; set; }
        public TimeSpan ScheduleTime { get; set; }
        public TimeSpan ScheduleTime2 { get; set; }
        public TimeSpan ScheduleTime3 { get; set; }
    }
}
