using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using ISA.Shared;

namespace ISA.Presenter.MVVM
{
    public class CarEditorViewModel : ViewModel
    {
        private readonly VMManager _vmManager;
        private CarBrand _selectedBrand;
        private string _priceText = string.Empty;
        private string _windowTitle;

        public List<CarBrand> AvailableBrands { get; }
        public decimal ValidatedPrice { get; private set; }

        public string WindowTitle
        {
            get => _windowTitle;
            set { _windowTitle = value; OnPropertyChanged(); }
        }

        public CarBrand SelectedBrand
        {
            get => _selectedBrand;
            set { _selectedBrand = value; OnPropertyChanged(); }
        }

        public string PriceText
        {
            get => _priceText;
            set { _priceText = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public bool IsSaved { get; private set; }

        public CarEditorViewModel(VMManager vmManager, string title, CarBrand initialBrand = CarBrand.BMW, decimal initialPrice = 0)
        {
            _vmManager = vmManager;
            _windowTitle = title;
            AvailableBrands = Enum.GetValues(typeof(CarBrand)).Cast<CarBrand>().ToList();
            _selectedBrand = initialBrand;
            _priceText = initialPrice > 0 ? initialPrice.ToString() : string.Empty;

            SaveCommand = new RelayCommand(Save);
            CancelCommand = new RelayCommand(Cancel);
        }

        private void Save()
        {
            if (!decimal.TryParse(PriceText, out decimal parsedPrice) || parsedPrice <= 0)
            {
                _vmManager.ShowMessage("Введите корректную цену больше нуля!", "Ошибка ввода");
                return;
            }

            ValidatedPrice = parsedPrice;
            IsSaved = true;
            _vmManager.CloseWindow(this);
        }

        private void Cancel()
        {
            IsSaved = false;
            _vmManager.CloseWindow(this);
        }
    }
}
