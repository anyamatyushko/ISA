using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using ISA.BusinessLogic;
using ISA.Model;
using ISA.Shared;

namespace ISA.Presenter.MVVM
{
    public class MainViewModel : ViewModel
    {
        private readonly ILogic _logic;
        private readonly VMManager _vmManager;

        private BindingList<CarDto> _cars = new BindingList<CarDto>();
        private CarDto? _selectedCar;
        private string _statusInfo = "Режим: полный список автомобилей";

        public BindingList<CarDto> Cars
        {
            get => _cars;
            set { _cars = value; OnPropertyChanged(); }
        }

        public CarDto? SelectedCar
        {
            get => _selectedCar;
            set { _selectedCar = value; OnPropertyChanged(); }
        }

        public string StatusInfo
        {
            get => _statusInfo;
            set { _statusInfo = value; OnPropertyChanged(); }
        }

        public ICommand AddCarCommand { get; }
        public ICommand UpdateCarCommand { get; }
        public ICommand DeleteCarCommand { get; }
        public ICommand FilterByBudgetCommand { get; }
        public ICommand GroupByBrandCommand { get; }
        public ICommand SortByBrandCommand { get; }
        public ICommand ResetCommand { get; }

        public MainViewModel(ILogic logic, VMManager vmManager)
        {
            _logic = logic;
            _vmManager = vmManager;

            // Подписка на сообщения от бизнес-логики (пункт 6: синхронизация)
            _logic.OnOperationCompleted += msg => _vmManager.ShowMessage(msg);

            AddCarCommand = new RelayCommand(OpenAddCar);
            UpdateCarCommand = new RelayCommand(OpenUpdateCar, () => SelectedCar != null);
            DeleteCarCommand = new RelayCommand(DeleteCar, () => SelectedCar != null);
            FilterByBudgetCommand = new RelayCommand(OpenFilterByBudget);
            GroupByBrandCommand = new RelayCommand(GroupByBrand);
            SortByBrandCommand = new RelayCommand(SortByBrand);
            ResetCommand = new RelayCommand(LoadAllCars);

            LoadAllCars();
        }

        private void LoadAllCars()
        {
            List<Car> domainCars = _logic.GetAll();
            var dtoList = domainCars.Select(c => new CarDto(c.Id, c.Brand, c.Price)).ToList();
            Cars = new BindingList<CarDto>(dtoList);
            StatusInfo = $"Всего автомобилей: {Cars.Count}";
        }

        private void OpenAddCar()
        {
            // ViewModel First: сначала создаем VM, потом просим менеджер открыть окно
            var editorVm = new CarEditorViewModel(_vmManager, "Добавление автомобиля");
            _vmManager.ShowDialog(editorVm, isClosedOk =>
            {
                if (editorVm.IsSaved)
                {
                    _logic.Create(editorVm.SelectedBrand, editorVm.ValidatedPrice);
                    LoadAllCars(); // Синхронизируем DTO с моделью
                }
            });
        }

        private void OpenUpdateCar()
        {
            if (SelectedCar == null) return;

            var editorVm = new CarEditorViewModel(
                _vmManager,
                $"Редактирование (ID: {SelectedCar.Id})",
                SelectedCar.Brand,
                SelectedCar.Price);

            _vmManager.ShowDialog(editorVm, isClosedOk =>
            {
                if (editorVm.IsSaved && SelectedCar != null)
                {
                    _logic.Update(SelectedCar.Id, editorVm.SelectedBrand, editorVm.ValidatedPrice);
                    LoadAllCars(); // Синхронизируем DTO с моделью
                }
            });
        }

        private void DeleteCar()
        {
            if (SelectedCar == null) return;

            _logic.Delete(SelectedCar.Id);
            LoadAllCars(); // Синхронизируем DTO с моделью
        }

        private void OpenFilterByBudget()
        {
            var budgetVm = new BudgetViewModel(_vmManager);
            _vmManager.ShowDialog(budgetVm, isClosedOk =>
            {
                if (budgetVm.IsConfirmed)
                {
                    List<Car> filtered = _logic.GetCarByBudget(budgetVm.ValidatedBudget);
                    var dtoList = filtered.Select(c => new CarDto(c.Id, c.Brand, c.Price)).ToList();
                    Cars = new BindingList<CarDto>(dtoList);
                    StatusInfo = $"Фильтр по бюджету до {budgetVm.ValidatedBudget:N0} руб. (найдено: {Cars.Count})";
                }
            });
        }

        private void GroupByBrand()
        {
            var grouped = _logic.GroupByBrand();
            if (grouped.Count == 0)
            {
                _vmManager.ShowMessage("Список автомобилей пуст. Нечего группировать.");
                return;
            }

            // Формируем отсортированный по группам список DTO и сводку по количеству
            var groupedDtos = new List<CarDto>();
            var summaryParts = new List<string>();

            foreach (var group in grouped)
            {
                summaryParts.Add($"{group.Key}: {group.Value.Count} шт.");
                foreach (var car in group.Value)
                {
                    groupedDtos.Add(new CarDto(car.Id, car.Brand, car.Price));
                }
            }

            Cars = new BindingList<CarDto>(groupedDtos);
            StatusInfo = "Группировка: " + string.Join(" | ", summaryParts);
        }

        private void SortByBrand()
        {
            if (Cars.Count == 0)
            {
                _vmManager.ShowMessage("Список автомобилей пуст.");
                return;
            }

            var sorted = Cars.OrderBy(c => c.Brand.ToString()).ToList();
            Cars = new BindingList<CarDto>(sorted);
            StatusInfo = "Список отсортирован по бренду";
        }
    }
}
