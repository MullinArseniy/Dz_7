using Dz_Tumakov_BankType;

namespace Ex_8_1
{
    internal class BankAccount3
    {
        private int accountNumber;
        private decimal balance;
        private BankType accountType;
        private static int nextAccountNumber = 1000;

        private static int GenerateNextAccountNumber()
        {
            return nextAccountNumber++;
        }


        public BankAccount3(decimal balance, BankType type)
        {
            accountNumber = GenerateNextAccountNumber();
            this.balance = balance;
            accountType = type;
        }


        public int AccountNumber
        {
            get { return accountNumber; }
        }

        public decimal Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Баланс не может являться отрицательным");
                }

                balance = value;
            }
        }

        public BankType Type
        {
            get { return accountType; }
            set { accountType = value; }
        }


        public void Deposit(decimal value)
        {
            if (value <= 0)
            {
                Console.WriteLine("Ошибка: Сумма пополнения должна быть положительной.");
                return;
            }

            balance += value;
            Console.WriteLine($"Операция прошла успешно \nБаланс: {balance}.");
        }

        public void Withdraw(decimal value)
        {
            if (value <= 0 || value > balance)
            {
                Console.WriteLine("Недостаточно средств");
                return;

            }

            balance -= value;
            Console.WriteLine($"Операция прошла успешно \nБаланс: {balance}.");
        }

        // Метод для перевода денег с одного счета на другой
        public void Transfer(BankAccount3 fromAccount, decimal amount)
        {
            if (fromAccount == null)
            {
                Console.WriteLine("Ошибка: Счет отправителя не существует.");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма перевода должна быть положительной.");
                return;
            }

            if (amount > fromAccount.balance)
            {
                Console.WriteLine("Ошибка: Недостаточно средств на счете отправителя.");
                return;
            }

            fromAccount.balance -= amount;
            this.balance += amount;

            Console.WriteLine($"Перевод выполнен успешно!");
            Console.WriteLine($"Со счета {fromAccount.accountNumber} переведено: {amount} руб.");
            Console.WriteLine($"Баланс счета {fromAccount.accountNumber}: {fromAccount.balance} руб.");
            Console.WriteLine($"Баланс счета {this.accountNumber}: {this.balance} руб.");
        }


        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Баланс: {balance} руб.");
            Console.WriteLine($"Тип счета: {accountType} \n");
        }
    }

    public class Ex_81
    {
        public static void Ex_8_1()
        {
            Console.WriteLine("\n\tЗадание 8.1\n");
            
            // Демонстрация работы 
            Console.WriteLine("\n--- Демонстрация перевода между счетами ---");
            BankAccount3 account1 = new BankAccount3(10000, BankType.Current);
            BankAccount3 account2 = new BankAccount3(2000, BankType.Savings);

            Console.WriteLine("Счета до перевода:\n");
            account1.PrintInfo();
            account2.PrintInfo();

            // Перевод 3000 руб. с account1 на account2
            account2.Transfer(account1, 3000);

        }
    }
}