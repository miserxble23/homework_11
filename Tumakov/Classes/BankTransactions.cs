using System;
using System.Collections.Generic;
using Enums;
namespace BankTransactions
{ 
    public class BankTransaction
    {
        public DateTime TransactionDate { get; }
        public decimal Amount { get; }
        public BankTransaction(decimal amount)
        {
            TransactionDate= DateTime.Now; 
            Amount= amount;
        }
    }
    public class BankAccount
    {
        private decimal balance;
        private Queue<BankTransaction> transactions=new Queue<BankTransaction>();
        public string AccountNumber { get; }
        public AccType AccountType { get; }
        public string AccountHolder { get; set; }
        public BankAccount(string accountNumber, AccType accountType,string accountHolder,decimal initialBalance)
        {
            AccountNumber= accountNumber;
            AccountType= accountType;
            AccountHolder = accountHolder;
            balance= initialBalance;
            Console.WriteLine($"Создан счет {AccountNumber} для {AccountHolder}. Тип: {accountType}, начальный баланс: {balance} руб.");
        }
        public decimal Balance
        {
            get { return balance; }
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма должна быть положительной");
                return;
            }
            balance += amount;
            transactions.Enqueue(new BankTransaction(amount));
            Console.WriteLine($"Пополнение: +{amount} руб. Новый баланс: {balance} руб.");
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма снятия должна быть положительной!");
                return;
            }
            if (amount > balance)
            {
                Console.WriteLine("Недостаточно средств на счете!");
                return;
            }
            balance -= amount;
            transactions.Enqueue(new BankTransaction(-amount));
            Console.WriteLine($"Снятие: -{amount} руб. Новый баланс: {balance} руб.");
        }
    }
}
