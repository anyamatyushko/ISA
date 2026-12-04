using System;
using System.IO;
using System.Windows;
using ISA.BusinessLogic;
using ISA.Presenter.MVVM;
using Ninject;

namespace ISA.WpfView
{
    public partial class App : Application
    {
        private ViewManager? _viewManager;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Настройка строки подключения (как в твоем Program.cs)
            AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);
            string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string dbPath = Path.Combine(userFolder, "MySharedCarDb.mdf");
            string connectionString = $@"Server=(localdb)\MSSQLLocalDB;Initial Catalog=MySharedCarDb;Integrated Security=true;AttachDbFileName={dbPath};";

            // 1. Собираем зависимости через Ninject (не трогая BusinessLogic и DAL)
            IKernel kernel = new StandardKernel(new SimpleConfigModule(connectionString));
            ILogic logic = kernel.Get<ILogic>();

            // 2. Инициализируем менеджеры ViewModel First
            var vmManager = new VMManager();
            _viewManager = new ViewManager(vmManager);

            // 3. ViewModel First: сначала создаем и инициализируем MainViewModel, затем показываем окно
            var mainViewModel = new MainViewModel(logic, vmManager);
            vmManager.ShowWindow(mainViewModel);
        }
    }
}
