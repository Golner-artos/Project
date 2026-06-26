using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp8;

namespace ConsoleApp8
{
    public class Program
    {
        static void Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            IConfiguration configuration = builder.Build();

            var options = new DbContextOptionsBuilder<FinanceContext>()
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .Options;

            using (FinanceContext context = new FinanceContext(options))
            {
                Console.WriteLine("Base connected");

                FinanceService service = new FinanceService(context);
                bool exit = false;

                while (!exit)
                {
                    Console.Clear();
                    Console.WriteLine("     Учет финансов    ");
                    Console.WriteLine("1 Добавить пользователя");
                    Console.WriteLine("2 Добавить категорию");
                    Console.WriteLine("3 Добавить транзакцию");
                    Console.WriteLine("4 Показать все транзакции");
                    Console.WriteLine("5 Фильтр");
                    Console.WriteLine("6 Финансовый отчет");
                    Console.WriteLine("7 Фильтр по периоду");
                    Console.WriteLine("8 SQL-запрос");
                    Console.WriteLine("9 Хранимая процедура");
                    Console.WriteLine("0 Выход");
                    Console.Write("Выберите пункт ");
                    switch (Console.ReadLine())
                    {
                        case "1":
                            service.AddUser();
                            break;
                        case "2":
                            service.AddCategory();
                            break;
                        case "3":
                            service.AddTransaction();
                            break;
                        case "4":
                            service.ShowTransactions();
                            break;
                        case "5":
                            service.FilterTransactions();
                            break;
                        case "6":
                            service.FinanceReport();
                            break;
                        case "7":
                            service.FilterByDate();
                            break;
                        case "8":
                            service.SqlIncome();
                            break;
                        case "9":
                            service.StoredProcedure();
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Error");
                            break;

                    }
                    if (!exit)
                    {
                        Console.WriteLine("Нажмите любую клавишу");
                        Console.ReadKey();
                    }
                }
            }
        }

 
    }

}
