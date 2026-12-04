using System.Windows.Input;

namespace ISA.Presenter.MVVM
{
    public class BudgetViewModel : ViewModel
    {
        private readonly VMManager _vmManager;
        private string _budgetText = string.Empty;

        public decimal ValidatedBudget { get; private set; }
        public bool IsConfirmed { get; private set; }

        public string BudgetText
        {
            get => _budgetText;
            set { _budgetText = value; OnPropertyChanged(); }
        }

        public ICommand ConfirmCommand { get; }
        public ICommand CancelCommand { get; }

        public BudgetViewModel(VMManager vmManager)
        {
            _vmManager = vmManager;
            ConfirmCommand = new RelayCommand(Confirm);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Confirm()
        {
            if (!decimal.TryParse(BudgetText, out decimal budget) || budget < 0)
            {
                _vmManager.ShowMessage("Бюджет должен быть неотрицательным числом!", "Ошибка ввода");
                return;
            }

            ValidatedBudget = budget;
            IsConfirmed = true;
            _vmManager.CloseWindow(this);
        }

        private void Cancel()
        {
            IsConfirmed = false;
            _vmManager.CloseWindow(this);
        }
    }
}
