using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;


namespace ConsoleApp8
{
    public class FinanceService
    {
        private readonly FinanceContext _context;

        public FinanceService(FinanceContext context)
        {
            _context = context;
        }
        public void AddUser()
        {
            Console.Write("Введите имя пользователя: ");
            string name = Console.ReadLine();

            User user = new User
            {
                Name = name,
                Settings = new UserSettings
                {
                    Currency = "UAH"
                }
            };
            _context.Users.Add(user);
            _context.SaveChanges();

            Console.WriteLine("Пользователь добавлен!");
        }
        public void AddCategory()
        {
            Console.Write("Название категории: ");
            string name = Console.ReadLine();

            Category category = new Category
            {
                Name = name
            };

            _context.Categories.Add(category);
            _context.SaveChanges();

            Console.WriteLine("Категория добавлена!");
        }
        public void AddTransaction()
        {
            var users = _context.Users.ToList();
            var categories = _context.Categories.ToList();

            if (!users.Any())
            {
                Console.WriteLine("Нет пользователей.");
                return;
            }
            if (!categories.Any())
            {
                Console.WriteLine("Нет категорий.");
                return;
            }

            Console.WriteLine("Пользователи:");

            foreach (var user in users)
                Console.WriteLine($"{user.Id}. {user.Name}");

            Console.Write("ID пользователя: ");
            int userId = int.Parse(Console.ReadLine());

            Console.WriteLine();

            Console.WriteLine("Категории:");

            foreach (var category in categories)
                Console.WriteLine($"{category.Id}. {category.Name}");

            Console.Write("ID категории: ");
            int categoryId = int.Parse(Console.ReadLine());

            Console.Write("Сумма: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            Console.Write("Описание: ");
            string description = Console.ReadLine();

            Console.Write("Доход? (y/n): ");
            bool income = Console.ReadLine().ToLower() == "y";

            Transaction transaction = new Transaction
            {
                UserId = userId,
                CategoryId = categoryId,
                Amount = amount,
                Description = description,
                Date = DateTime.Now,
                IsIncome = income
            };

            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            Console.WriteLine("Транзакция сохранена ");
        }
        public void ShowTransactions()
        {
            var transactions = _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Category)
                .OrderByDescending(t => t.Date)
                .ToList();

            if (!transactions.Any())
            {
                Console.WriteLine("Транзакций нет");
                return;
            }

            Console.WriteLine();

            foreach (var t in transactions)
            {
                Console.WriteLine(
                    $"ID:{t.Id} | " +
                    $"{t.User.Name} | " +
                    $"{t.Category.Name} | " +
                    $"{(t.IsIncome ? "Доход" : "Расход")} | " +
                    $"{t.Amount} грн | " +
                    $"{t.Description} | " +
                    $"{t.Date:g}");
            }
        }
        public void FilterTransactions()
        {
            Console.WriteLine("1 Доходы");
            Console.WriteLine("2 Расходы");

            string choice = Console.ReadLine();

            bool income = choice == "1";

            var list = _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Category)
                .Where(t => t.IsIncome == income)
                .ToList();

            if (!list.Any())
            {
                Console.WriteLine("Ничего не найдено");
                return;
            }

            foreach (var t in list)
            {
                Console.WriteLine(
                    $"{t.User.Name} | " +
                    $"{t.Category.Name} | " +
                    $"{t.Amount} | " +
                    $"{t.Description}");
            }
        }
        public void FinanceReport()
        {
            decimal income = _context.Transactions
                .Where(x => x.IsIncome)
                .Sum(x => (decimal?)x.Amount) ?? 0;

            decimal expense = _context.Transactions
                .Where(x => !x.IsIncome)
                .Sum(x => (decimal?)x.Amount) ?? 0;

            Console.WriteLine();
            Console.WriteLine("ОТЧЕТ ");
            Console.WriteLine($"Доходы : {income}");
            Console.WriteLine($"Расходы: {expense}");
            Console.WriteLine($"Баланс : {income - expense}");

            Console.WriteLine();
            Console.WriteLine("По категориям:");

            var stat = _context.Transactions
                .Include(x => x.Category)
                .GroupBy(x => x.Category.Name)
                .Select(x => new
                {
                    Category = x.Key,
                    Sum = x.Sum(y => y.Amount)
                });

            foreach (var item in stat)
            {
                Console.WriteLine($"{item.Category} : {item.Sum}");
            }
        }
        public void FilterByDate()
        {
            Console.Write("Дата С (г-м-д): ");
            DateTime start = DateTime.Parse(Console.ReadLine());

            Console.Write("Дата ПО (г-м-д): ");
            DateTime end = DateTime.Parse(Console.ReadLine());

            var list = _context.Transactions
                .Include(t => t.User)
                .Include(t => t.Category)
                .Where(t => t.Date >= start && t.Date <= end)
                .ToList();
            if (!list.Any())
            {
                Console.WriteLine("За указанный период транзакций нету");
                return;
            }
            foreach (var t in list)
            {
                Console.WriteLine(
                    $"{t.Date:d} | {t.User.Name} | {t.Category.Name} | {t.Amount} | {(t.IsIncome ? "Доход" : "Расход")}");
            }
        }
        public void SqlIncome()
        {
            var parameter = new SqlParameter("@income", true);

            var list = _context.Transactions
                .FromSqlRaw("SELECT * FROM Transactions WHERE IsIncome = @income", parameter)
                .ToList();

            Console.WriteLine($"Доходов найдено: {list.Count}");
        }
        public void StoredProcedure()
        {
            var list = _context.Transactions
                .FromSqlRaw("EXEC GetAllTransactions")
                .ToList();

            Console.WriteLine();

            foreach (var t in list)
            {
                Console.WriteLine($"{t.Id}  {t.Amount}  {t.Description}");
            }
        }
    }
}