using BankTransactions;
using Enums;
using System;
using System.Collections.Generic;

namespace BankTransactionWithAttribute
{
    public class BankAccount
    {
        private decimal balance;
        private Queue<BankTransaction> transactions = new Queue<BankTransaction>();
        public string AccountNumber { get; }
        public AccType AccountType { get; }
        public string AccountHolder { get; set; }
        // НОВЫЙ АТРИБУТ: Информация о разработчике
        public DeveloperInfo Info { get; } = new DeveloperInfo();
        public BankAccount(string accountNumber, AccType accountType, string accountHolder, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            AccountType = accountType;
            AccountHolder = accountHolder;
            balance = initialBalance;
            // Инициализация информации о разработчике значениями по умолчанию
            Info.DeveloperName = "Неизвестный разработчик";
            Info.OrganizationName = "Неизвестная организация";
            Console.WriteLine($"Создан счет {AccountNumber} для {AccountHolder}. Тип: {accountType}, начальный баланс: {balance} руб.");
            Console.WriteLine($"Разработчик: {Info.DeveloperName}, Организация: {Info.OrganizationName}");
        }
        // ВЛОЖЕННЫЙ КЛАСС для хранения информации о разработчике
        public class DeveloperInfo
        {
            public string DeveloperName { get; set; }
            public string OrganizationName { get; set; }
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
