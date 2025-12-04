using BankTransactions;
using BankTransactionsWithIndexer;
using Enums;
using Enums2;
using BankTransactionsWtihDebug;
using System;
using Tumakov.Classes;
namespace Tumakov
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //13.1
            Console.WriteLine("13.1");
            BankAccount account = new BankAccount("1",AccType.Sberegatelny,"Сидоров Артем",1000m);
            Console.WriteLine($"Номер счета: {account.AccountNumber}");
            Console.WriteLine($"Тип счета: {account.AccountType}");
            // Изменение держателя счета
            account.AccountHolder = "Петров Ваня";
            Console.WriteLine($"Новый держатель счета: {account.AccountHolder}");
            account.Deposit(500m);
            account.Withdraw(200m);
            Console.WriteLine($"Текущий баланс: {account.Balance} руб.");
            //13.2
            Console.WriteLine("\n13.2");
            var account1 = new BankAccount1("2", AccType.Sberegatelny, "Анна Смирнова", 500m);
            account1.Deposit1(200m);
            account1.Withdraw1(100m);
            account1.Deposit1(300m);
            Console.WriteLine($"\nБаланс: {account1.Balance1} руб.");
            Console.WriteLine($"Транзакций: {account1.TransactionCount1}");
            // Первая транзакция через индексатор
            Console.WriteLine($"Первая операция: {account1[0].Amount1} руб.");
            //Dz 13.1
            Console.WriteLine("\nDz 13.1");
            Console.WriteLine("\n\nДз 1");
            Console.WriteLine();
            Building zdanie1 = new Building(30.7, 10, 100, 5);
            Building zdanie2 = new Building(45.8, 15, 180, 6);
            zdanie1.PechatatInformaciyu();
            Console.WriteLine();
            zdanie2.PechatatInformaciyu();
            Console.WriteLine();
            // Создаем здание через конструктор и заполняем поля через свойства
            Building zdanie3 = new Building();
            zdanie3.Vysota = 25.3;
            zdanie3.Etazhnost = 4;
            zdanie3.KolichestvoKvartir = 30;
            zdanie3.KolichestvoPodyezdov = 2;
            zdanie3.PechatatInformaciyu();
            //Dz 13.2
            Console.WriteLine("\nDz 13.2");
            Console.WriteLine("Не сделал");
            //14.1
            Console.WriteLine("\n14.1");
            var account2 = new BankAccount2("123456", AccType2.Savings, "Иван Кустов", 1000);
            // Использование методов
            account2.Deposit2(500);
            account2.Withdraw2(300);
            account2.DumpToScreen2(); // метод выполнится только если определён символ DEBUG_ACCOUNT
            //14.2
            Console.WriteLine("\n14.2");
            Console.WriteLine("Не сделал");
            //Dz 14.1
            Console.WriteLine("\nDz 14.1");
            BankTransactionWithAttribute.BankAccount account3 =new BankTransactionWithAttribute.BankAccount("2", AccType.Tekushchiy, "Иванова Мария", 5000m);
            // Изменение информации о разработчике
            account3.Info.DeveloperName = "Алексей Петров";
            account3.Info.OrganizationName = "FinTech";

            // Вывод информации о разработчике
            Console.WriteLine($"Информация о разработчике счета {account3.AccountNumber}:");
            Console.WriteLine($"Разработчик: {account3.Info.DeveloperName}");
            Console.WriteLine($"Организация: {account3.Info.OrganizationName}");

            // Тестирование функциональности
            account3.Deposit(1000m);
            account3.Withdraw(2000m);
            Console.WriteLine($"Текущий баланс: {account3.Balance} руб.");
            Console.WriteLine($"Держатель счета: {account3.AccountHolder}");
        }
    }
}
