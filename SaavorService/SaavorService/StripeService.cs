using SaavorService.Stripe;
using Stripe;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace SaavorService
{
    public class StripeService
    {
        private readonly Timer _timer;

        public StripeService()
        {
            //_timer = new Timer(600000) { AutoReset = true };
            _timer = new Timer(600000) { AutoReset = true };
            _timer.Elapsed += TimerElapsed;
        }

        private void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            //string filePath = ConfigurationManager.AppSettings["FilePath"];
            StripePaymentGatewayService service = new StripePaymentGatewayService();
            AppDBContext appDBContext = new AppDBContext();
            string message = string.Empty;
            var connectedAccounts = appDBContext.GetAccountList();
            var transactionLog = appDBContext.GetTransactionLog();
            bool storedAccount = true;

            if (connectedAccounts != null && connectedAccounts.Count > 0)
            {
                foreach (var item in connectedAccounts)
                {
                    long totalAvailable = 0;
                    long totalPending = 0;
                    bool isTransferred = false;

                    DateTime utcTime = DateTime.UtcNow;
                    TimeZoneInfo timeInfo = TimeZoneInfo.FindSystemTimeZoneById(item.Timezone);
                    DateTime userTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, timeInfo);
                    Balance balances = service.GetBalance(item.StripeAccountId);

                    if (balances != null)
                    {
                        // Check Available Balance
                        if (balances.Available != null)
                        {
                            foreach (var balance in balances.Available)
                            {
                                totalAvailable += balance.Amount;
                            }
                        }
                        //Check Pending Balance
                        if (balances.Pending != null)
                        {
                            foreach (var balance in balances.Pending)
                            {
                                totalPending += balance.Amount;
                            }
                        }

                        if (totalAvailable > 100 && ((userTime.Hour == item.ScheduleTime.Hours && userTime.Minute >= item.ScheduleTime.Minutes) || (userTime.Hour == item.ScheduleTime2.Hours && userTime.Minute >= item.ScheduleTime2.Minutes) || (userTime.Hour == item.ScheduleTime3.Hours && userTime.Minute >= item.ScheduleTime3.Minutes)))
                        {
                            //fetch last two days transactions
                            long transferAmount = 0, transferrableAmount = 100;
                            var transactions = transactionLog.Where(x => x.AccountId == item.AccountId).ToList();
                            if (transactions != null)
                            {
                                foreach (var transaction in transactions)
                                {
                                    var amount = (long)(transaction.TransactionAmount * 100);

                                    transferrableAmount = (5 * amount) / 100;

                                    if (totalAvailable >= transferrableAmount)
                                    {
                                        if (totalAvailable >= amount)
                                        {
                                            transferAmount = amount;
                                            totalPending = 0;
                                        }
                                        else
                                        {
                                            transferAmount = totalAvailable;
                                            totalPending = amount - transferAmount;
                                        }
                                        // var transferdate = userTime.AddDays(-2);
                                        message = service.CreatePayout(item.StripeAccountId, transferAmount);
                                        SaveTransactionLogNew(item, true, transferAmount, totalPending, message, userTime, transaction.TransactionLogId);

                                    }
                                }
                            }
                            //long amountToTransfere = 0;
                            //message = service.CreatePayout(item.StripeAccountId, totalAvailable);
                            //isTransferred = true;


                        }
                        else
                        {
                            message = string.Format("Insufficient balance:${0}", totalAvailable);
                            //if (totalAvailable > 0 || totalPending > 0)
                                SaveTransactionLog(item, false, totalAvailable, totalPending, message, userTime);
                        }

                        TransactionLog accountInfo = new TransactionLog();
                        accountInfo.IsTransferred = isTransferred;
                        accountInfo.ProfileId = 0;// item.ProfileId;
                        accountInfo.AccountId = item.AccountId;
                        accountInfo.UserId = item.UserId;
                        accountInfo.AvailableBalance = Convert.ToDecimal(Convert.ToDecimal(totalAvailable) / 100);
                        accountInfo.PendingBalance = Convert.ToDecimal(Convert.ToDecimal(totalPending) / 100);
                        accountInfo.TransferredAmmount = isTransferred == true ? accountInfo.AvailableBalance : 0;
                        accountInfo.TransactionType = "Stripe";
                        accountInfo.TransactionAmount = accountInfo.AvailableBalance + accountInfo.PendingBalance;
                        accountInfo.Description = message + ": Scheduled Time: " + userTime.ToString();
                        accountInfo.CreateDate = userTime;
                        //if (accountInfo.PendingBalance > 0 || accountInfo.AvailableBalance > 0)
                        storedAccount = appDBContext.SaveTransactionLog(accountInfo);
                    }
                }
            }

            //string[] lines = new string[] { string.Format("********Start********\nStripe Payout Status: {0}\n {1}\n********END*******\n\n", DateTime.Now.ToString(), message) };
            //System.IO.File.AppendAllLines(filePath, lines);
        }

        private void SaveTransactionLogNew(ConnectedAccount item, bool isTransferred, long totalAvailable, long totalPending, string message,
            DateTime userTime, int transactionLogId = 0)
        {
            //Save records
            AppDBContext appDBContext = new AppDBContext();
            TransactionLog accountInfo = new TransactionLog();
            decimal? transferredAmmount = 0, transactionAmount = 0;
            if (isTransferred)
            {
                transferredAmmount = decimal.Divide(totalAvailable, 100);
            }
            else
                transactionAmount = (decimal.Divide(totalAvailable, 100) + decimal.Divide(totalPending, 100));
            accountInfo.TransactionLogId = transactionLogId;
            accountInfo.IsTransferred = isTransferred;
            accountInfo.ProfileId = item.ProfileId;
            accountInfo.AccountId = item.AccountId;
            accountInfo.UserId = item.UserId;
            accountInfo.AvailableBalance = decimal.Divide(totalAvailable, 100);
            accountInfo.PendingBalance = decimal.Divide(totalPending, 100);
            accountInfo.TransferredAmmount = transferredAmmount;
            accountInfo.TransactionType = "Stripe";
            accountInfo.TransactionAmount = Convert.ToDecimal(accountInfo.AvailableBalance + accountInfo.PendingBalance);
            accountInfo.Description = message + ": Scheduled Time: " + userTime.ToString();
            accountInfo.CreateDate = userTime;

            try
            {
                var storedAccount = appDBContext.SaveTransactionLogNew(accountInfo);
            }
            catch (Exception)
            {
            }
        }

        private void SaveTransactionLog(ConnectedAccount item, bool isTransferred, long totalAvailable, long totalPending, string message,
            DateTime userTime)
        {
            //Save records
            AppDBContext appDBContext = new AppDBContext();
            TransactionLog accountInfo = new TransactionLog();
            decimal? transferredAmmount = 0, transactionAmount = 0;
            if (isTransferred)
            {
                transferredAmmount = decimal.Divide(totalAvailable, 100);
            }
            else
                transactionAmount = (decimal.Divide(totalAvailable, 100) + decimal.Divide(totalPending, 100));
            //accountInfo.TransactionLogId = transactionLogId;
            accountInfo.IsTransferred = isTransferred;
            accountInfo.ProfileId = item.ProfileId;
            accountInfo.AccountId = item.AccountId;
            accountInfo.UserId = item.UserId;
            accountInfo.AvailableBalance = decimal.Divide( totalAvailable , 100);
            accountInfo.PendingBalance = decimal.Divide( totalPending , 100);
            accountInfo.TransferredAmmount = transferredAmmount;
            accountInfo.TransactionType = "Stripe";
            accountInfo.TransactionAmount = Convert.ToDecimal( accountInfo.AvailableBalance + accountInfo.PendingBalance);
            accountInfo.Description = message + ": Scheduled Time: " + userTime.ToString();
            accountInfo.CreateDate = userTime;

            try
            {
                var storedAccount = appDBContext.SaveTransactionLog(accountInfo);
            }
            catch (Exception)
            {
            }
        }

        public void Start()
        {
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }
    }
}
