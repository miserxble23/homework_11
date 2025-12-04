using Enums2;
using System;
using System.Collections.Generic;
using System.Diagnostics;
namespace BankTransactionsWtihDebug
{
    public class BankTransaction2
    {
        public DateTime TransactionDate2 { get; }
        public decimal Amount2 { get; }
        public BankTransaction2(decimal amount2)
        {
            TransactionDate2 = DateTime.Now;
            Amount2 = amount2;
        }
    }
    public class BankAccount2
    {
        private decimal balance2;
        private Queue<BankTransaction2> transactions2 = new Queue<BankTransaction2>();
        public string AccountNumber2 { get; }
        public AccType2 AccountType2 { get; }
        public string AccountHolder2 { get; set; }
        public BankAccount2(string accountNumber2, AccType2 accountType2, string accountHolder2, decimal initialBalance2)
        {
            AccountNumber2 = accountNumber2;
            AccountType2 = accountType2;
            AccountHolder2 = accountHolder2;
            balance2 = initialBalance2;
            Console.WriteLine($"Создан счет {AccountNumber2} для {AccountHolder2}. Тип: {accountType2}, начальный баланс: {balance2} руб.");
        }
        public decimal Balance2
        {
            get { return balance2; }
        }
        public void Deposit2(decimal amount2)
        {
            if (amount2 <= 0)
            {
                Console.WriteLine("Сумма должна быть положительной");
                return;
            }
            balance2 += amount2;
            transactions2.Enqueue(new BankTransaction2(amount2));
            Console.WriteLine($"Пополнение: +{amount2} руб. Новый баланс: {balance2} руб.");
        }
        public void Withdraw2(decimal amount2)
        {
            if (amount2 <= 0)
            {
                Console.WriteLine("Сумма снятия должна быть положительной!");
                return;
            }
            if (amount2 > balance2)
            {
                Console.WriteLine("Недостаточно средств на счете!");
                return;
            }
            balance2 -= amount2;
            transactions2.Enqueue(new BankTransaction2(-amount2));
            Console.WriteLine($"Снятие: -{amount2} руб. Новый баланс: {balance2} руб.");
        }
        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen2()
        {
            Console.WriteLine("=== Детали банковского счета ===");
            Console.WriteLine($"Владелец: {AccountHolder2}");
            Console.WriteLine($"Номер счета: {AccountNumber2}");
            Console.WriteLine($"Тип счета: {AccountType2}");
            Console.WriteLine($"Текущий баланс: {balance2} руб.");
            Console.WriteLine($"Количество транзакций: {transactions2.Count}");
        }
    }
}
