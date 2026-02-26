using Stripe;
using Stripe.Terminal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;

namespace SaavorService.Stripe
{
    public class StripePaymentGatewayService
    {
        public StripePaymentGatewayService()
        {
            string ApiKey = ConfigurationManager.AppSettings["SecretKey"];
            StripeConfiguration.ApiKey = ApiKey;
        }

        #region Payout
        public string CreatePayout(string acountId)
        {
            try
            {
                long totalBalance = 0;
                Balance balance = GetBalance(acountId);
                if (balance != null && balance.Available != null && balance.Available.Count > 0)
                {
                    foreach (var item in balance.Available)
                    {
                        totalBalance += item.Amount;
                    }
                }
                if (totalBalance > 1)
                {
                    var options = new PayoutCreateOptions { Amount = totalBalance, Currency = "usd" };
                    var requestOptions = new RequestOptions();
                    requestOptions.StripeAccount = acountId;
                    var service = new PayoutService();
                    var result = service.Create(options, requestOptions);
                    if (result.FailureCode != null)
                    {
                        return string.Format("{0}", result.FailureMessage, ": {1}", result.Status, result.FailureCode);
                    }
                    else
                    {
                        return string.Format("${0} Amount sent to the connected bank account", result.Amount / 100);
                    }
                }
                else
                {
                    return string.Format("Insufficient balance:${0}", totalBalance);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// Create payout to transfer payment to attached bank account
        /// </summary>
        /// <param name="acountId"></param>
        /// <param name="amount"></param>
        /// <param name="currency"></param>
        /// <returns></returns>
        public string CreatePayout(string acountId, long amount)
        {
            try
            {
                var options = new PayoutCreateOptions { Amount = amount, Currency = "usd" };
                var requestOptions = new RequestOptions();
                requestOptions.StripeAccount = acountId;
                var service = new PayoutService();
                
                var result = service.Create(options, requestOptions);
                if (result.FailureCode != null)
                {
                    string id = result.Id;

                    return string.Format("{0}", result.FailureMessage, ": {1}", result.Status, result.FailureCode);
                }
                else
                {
                    return string.Format("${0} Amount sent to the connected bank account", result.Amount / 100);
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        #endregion

        public string GetPayout(string Id, string acountId)
        {
            try
            {
                var options = new PayoutGetOptions();
                var requestOptions = new RequestOptions();
                requestOptions.StripeAccount = acountId;
                var service = new PayoutService();

                var result = service.Get(Id,options, requestOptions);
                if (result.FailureCode != null)
                {
                    string id = result.Id;

                    return string.Format("{0}", result.FailureMessage, ": {1}", result.Status, result.FailureCode);
                }
                else
                {
                    return string.Format("${0} Amount sent to the connected bank account", result.Amount / 100);
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        #region Balance
        public Balance GetBalance(string accountId)
        {
            try
            {
                var requestOptions = new RequestOptions();
                requestOptions.StripeAccount = accountId;
                var service = new BalanceService();
                return service.Get(requestOptions);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
    }
}
