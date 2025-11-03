using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class C_UserBalance
    {
        public static decimal GetBalance(DataEntities de, string userId, int walletType)
        {
            var balance = de.UserBalances.FirstOrDefault(p => p.UserId == userId && p.WalletType == walletType);
            return balance.Balance ?? 0;
        }

        public static UserTransactions Add_UserBalance(DataEntities de, string userId, string userIdInccured, int? typeTransaction, int? walletType,
        decimal? amount, decimal? fee, string code, DateTime? datecreate, bool? status = true, bool? confirmPayment = true, int? typeCommission = null,
        string tx = null, string note = null, bool firewall = true, bool batchInsert = false, AspNetUsers user = null, string adminId = null)
        {
            if (amount == 0 && typeTransaction != Enum_TransactionType.NapTien) return null;
            var date = datecreate ?? DateTime.Now;
            var newDate = new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second);
            {
                Guid id = CreateTransactionId(firewall, typeTransaction, newDate, userId, userIdInccured, walletType, typeCommission, tx, note, code, amount);

                if (typeTransaction == Enum_TransactionType.HoaHong)
                {
                    if (user == null)
                        user = de.AspNetUsers.Single(p => p.Id == userId);

                    DataEntities.SetUserCommission(user.Id, amount);
                }

                try
                {
                    var netpay = (amount - fee);
                    var item = new UserTransactions()
                    {
                        Id = id,
                        UserId = userId,
                        UserIdIncurred = userIdInccured,
                        TransactionType = typeTransaction,
                        WalletType = walletType,
                        CommissionType = typeCommission,
                        Amount = amount,
                        Fee = fee,
                        Code = code,
                        DateCreate = newDate,
                        Note = note,
                        Status = status,
                        IsConfirm = confirmPayment,
                        NetPay = netpay,
                        Tx = tx,
                        AdminId = adminId
                    };

                    if (!batchInsert)
                        de.UserTransactions.Add(item);

                    return item;
                }
                catch (Exception ex)
                {
                    //_ = Task.Run(() => Tool.SendTelegram("Error add user balance\nType: " + Enum_TransactionType.Label[typeTransaction ?? 0] + "\nCode:\n" + code + "\n" + ex.Message + "\n" + ex.InnerException?.Message + "\n" + ex.InnerException?.InnerException?.Message, "error"));
                    return null;
                }
            }
        }
        private static Guid CreateTransactionId(bool firewall, int? typeTransaction, DateTime newDate, string userId, string userIdInccured, int? walletType, int? typeCommission, string tx, string note, string code, decimal? amount)
        {
            if (!firewall)
                return Guid.NewGuid();

            string input = typeTransaction == Enum_TransactionType.NapTien && !string.IsNullOrEmpty(tx)
                ? $"{amount}{tx}"
                : $"{newDate.Ticks}{userId}{userIdInccured}{walletType}{typeTransaction}{typeCommission}{tx}{note}{(typeTransaction == Enum_TransactionType.HoaHong ? code : "")}";

            using (var md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(Encoding.Default.GetBytes(input));
                return new Guid(hash);
            }
        }
    }
}
