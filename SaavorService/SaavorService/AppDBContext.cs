using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaavorService
{
    public class AppDBContext
    {

        private readonly string ConnectionString = @"Server=saavorprod.cd7hnwpo010j.us-east-2.rds.amazonaws.com;uid=admin;pwd=S44V0r!2024;database=saavorprod;TrustServerCertificate=True;";
       // private readonly string ConnectionString = @"data source=18.188.221.119; database=saavorlive; User ID=bistrolive; Password=Lpci0@27;";
        public List<ConnectedAccount> GetAccountList()
        {
            List<ConnectedAccount> connectedAccounts = new List<ConnectedAccount>();
            SqlDataReader sdr = ExecuteProcedure("SU_Get_StripeConnectedAccountNew", null);
            while (sdr.Read())
            {
                connectedAccounts.Add(new ConnectedAccount()
                {
                    AccountId = Convert.ToInt32(sdr["AccountId"]),
                    ProfileId = Convert.ToInt32(sdr["ProfileId"]),
                    UserId = Convert.ToInt32(sdr["UserId"]),
                    StripeAccountId = Convert.ToString(sdr["StripeAccountId"]),
                    ScheduleTime = (TimeSpan)sdr["ScheduleTime"],
                    ScheduleTime2 = (TimeSpan)sdr["ScheduleTime2"],
                    ScheduleTime3 = (TimeSpan)sdr["ScheduleTime3"],
                    Timezone = Convert.ToString(sdr["Timezone"]),
                });
            }
            return connectedAccounts;
        }

        public bool SaveTransactionLogNew(TransactionLog transactionLog)
        {
            List<SqlParameter> sqlParameters = new List<SqlParameter>(){
                         new SqlParameter("@TransactionLogId",transactionLog.TransactionLogId),
                         new SqlParameter("@TransactionType",transactionLog.TransactionType),
                         new SqlParameter("@TransactionAmount",transactionLog.TransactionAmount),
                         new SqlParameter("@TransferredAmmount",transactionLog.TransferredAmmount),
                         new SqlParameter("@AvailableBalance",transactionLog.AvailableBalance),
                         new SqlParameter("@PendingBalance",transactionLog.PendingBalance),
                         new SqlParameter("@Description",transactionLog.Description),
                         new SqlParameter("@UserId",transactionLog.UserId),
                         new SqlParameter("@AccountId",transactionLog.AccountId),
                         new SqlParameter("@ProfileId",transactionLog.ProfileId),
                         new SqlParameter("@IsTransferred",transactionLog.IsTransferred),
                         new SqlParameter("@CreateDate",transactionLog.CreateDate),
                         new SqlParameter
                         {
                             ParameterName = "@Result",
                             SqlDbType = System.Data.SqlDbType.Int,
                             Direction = System.Data.ParameterDirection.Output
                         }
            };
            try
            {
                var result = ExecuteProcedure("SU_UpSert_TransactionLogNew", sqlParameters.ToArray());
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public bool SaveTransactionLog(TransactionLog transactionLog)
        {
            List<SqlParameter> sqlParameters = new List<SqlParameter>(){
                         new SqlParameter("@TransactionLogId",transactionLog.TransactionLogId),
                         new SqlParameter("@TransactionType",transactionLog.TransactionType),
                         new SqlParameter("@TransactionAmount",transactionLog.TransactionAmount),
                         new SqlParameter("@TransferredAmmount",transactionLog.TransferredAmmount),
                         new SqlParameter("@AvailableBalance",transactionLog.AvailableBalance),
                         new SqlParameter("@PendingBalance",transactionLog.PendingBalance),
                         new SqlParameter("@Description",transactionLog.Description),
                         new SqlParameter("@UserId",transactionLog.UserId),
                         new SqlParameter("@AccountId",transactionLog.AccountId),
                         new SqlParameter("@ProfileId",transactionLog.ProfileId),
                         new SqlParameter("@IsTransferred",transactionLog.IsTransferred),
                         new SqlParameter("@CreateDate",transactionLog.CreateDate),
                         new SqlParameter
                         {
                             ParameterName = "@Result",
                             SqlDbType = System.Data.SqlDbType.Int,
                             Direction = System.Data.ParameterDirection.Output
                         }
            };
            try
            {
                var result = ExecuteProcedure("SU_UpSert_TransactionLog", sqlParameters.ToArray());
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        
        public SqlDataReader ExecuteProcedure(string proceddureName, SqlParameter[] sqlParameters)
        {
            SqlDataReader sdr = null;
            try
            {
                SqlConnection connection = new SqlConnection(ConnectionString);

                SqlCommand cmd = new SqlCommand(proceddureName, connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                if (sqlParameters != null && sqlParameters.Length > 0)
                {
                    cmd.Parameters.AddRange(sqlParameters);
                }
                connection.Open();
                sdr = cmd.ExecuteReader();
                return sdr;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception Occurred: {ex.Message}");
                return sdr;
            }
        }

        public List<TransactionLog> GetTransactionLog()
        {
            List<TransactionLog> transactionLog = new List<TransactionLog>();
            SqlDataReader sdr = ExecuteProcedure("SU_Get_Pending_TransactionLogNew", null);
            while (sdr.Read())
            {
                transactionLog.Add(new TransactionLog()
                {
                    TransactionLogId = Convert.ToInt32(sdr["TransactionLogId"]),
                    AccountId = Convert.ToInt32(sdr["AccountId"]),
                    ProfileId = Convert.ToInt32(sdr["ProfileId"]),
                    UserId = Convert.ToInt32(sdr["UserId"]),
                    TransactionAmount = Convert.ToDecimal(sdr["TransactionAmount"]),
                    CreateDate = Convert.ToDateTime(sdr["CreateDate"]),
                });
            }
            return transactionLog;
        }

    }
}
