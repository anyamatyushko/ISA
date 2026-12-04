using ISA.BusinessLogic;
using ISA.ConsoleView;
using ISA.Shared;
using ISA.WinFormsView;
using Ninject;
using System;
using System.IO;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace ISA.Presenter
{
    internal class Program
    {
        [STAThread] 
        static void Main(string[] args)
        {
            AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);

            string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string dbPath = Path.Combine(userFolder, "MySharedCarDb.mdf");
            string connectionString = $@"Server=(localdb)\MSSQLLocalDB;Initial Catalog=MySharedCarDb;Integrated Security=true;AttachDbFileName={dbPath};";

            Console.WriteLine("Выберите режим запуска приложения:");
            Console.WriteLine("1. Консольный интерфейс (ConsoleView)");
            Console.WriteLine("2. Графический интерфейс (WinFormsView)");
            Console.Write("\nВаш выбор: ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                var consoleView = new ConsoleMenu();
                ComposeAndBind(consoleView, connectionString);
                consoleView.Run();
            }
            else if (choice == "2")
            {
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                var winFormsView = new MainFormView();
                ComposeAndBind(winFormsView, connectionString);
                System.Windows.Forms.Application.Run(winFormsView);
            }
            else
            {
                Console.WriteLine("Неверный выбор. Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Точка сборки (Composition Root): настраивает Ninject и связывает View с Logic через CarPresenter.
        /// </summary>
        private static void ComposeAndBind(IView view, string connectionString)
        {
            var kernel = new StandardKernel(new SimpleConfigModule(connectionString));
            kernel.Bind<IView>().ToConstant(view);
            kernel.Get<CarPresenter>();
        }
    }
}
