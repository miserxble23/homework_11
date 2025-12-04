using Enums;
using System;
using System.Collections.Generic;
namespace BankTransactionsWithIndexer
{
    public class BankTransaction1
    {
        public DateTime TransactionDate1 { get; }
        public decimal Amount1 { get; }
        public BankTransaction1(decimal amount1)
        {
            TransactionDate1 = DateTime.Now;
            Amount1 = amount1;
        }
    }
    public class BankAccount1
    {
        private decimal balance1;
        private List<BankTransaction1> transactions1 = new List<BankTransaction1>(); // Изменили Queue на List для индексатора
        public string AccountNumber1 { get; }
        public AccType AccountType1 { get; }
        public string AccountHolder1 { get; set; }
        public BankAccount1(string accountNumber1, AccType accountType1, string accountHolder1, decimal initialBalance1)
        {
            AccountNumber1 = accountNumber1;
            AccountType1 = accountType1;
            AccountHolder1 = accountHolder1;
            balance1 = initialBalance1;

            Console.WriteLine($"Создан счет {AccountNumber1} для {AccountHolder1}. Тип: {accountType1}, начальный баланс: {balance1} руб.");
        }
        public decimal Balance1
        {
            get { return balance1; }
        }
        public BankTransaction1 this[int index1] //"this" означает, что это индексатор для текущего объекта
        {
            get
            {
                if (index1 >= 0 && index1 < transactions1.Count)
                {
                    return transactions1[index1];
                }
                else
                {
                    throw new IndexOutOfRangeException($"Индекс {index1} выходит за пределы диапазона");
                }
            }
        }
        public int TransactionCount1
        {
            get { return transactions1.Count; }
        }
        public void Deposit1(decimal amount1)
        {
            if (amount1 <= 0)
            {
                Console.WriteLine("Сумма должна быть положительной");
                return;
            }
            balance1 += amount1;
            transactions1.Add(new BankTransaction1(amount1));
            Console.WriteLine($"Пополнение: +{amount1} руб. Новый баланс: {balance1} руб.");
        }
        public void Withdraw1(decimal amount1)
        {
            if (amount1 <= 0)
            {
                Console.WriteLine("Сумма снятия должна быть положительной!");
                return;
            }
            if (amount1 > balance1)
            {
                Console.WriteLine("Недостаточно средств на счете!");
                return;
            }
            balance1 -= amount1;
            transactions1.Add(new BankTransaction1(-amount1));
            Console.WriteLine($"Снятие: -{amount1} руб. Новый баланс: {balance1} руб.");
        }
        public IEnumerable<BankTransaction1> GetAllTransactions1()
        {
            return transactions1;
        }
    }
}
