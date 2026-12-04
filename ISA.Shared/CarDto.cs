using System;

using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ISA.Shared
{
    public class CarDto : INotifyPropertyChanged
    {
        private int _id;
        private CarBrand _brand;
        private decimal _price;
        private decimal _maxBudget;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public CarBrand Brand
        {
            get => _brand;
            set
            {
                if (_brand != value)
                {
                    _brand = value;
                    OnPropertyChanged();
                }
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (_price != value)
                {
                    _price = value;
                    OnPropertyChanged();
                }
            }
        }

        public decimal MaxBudget
        {
            get => _maxBudget;
            set
            {
                if (_maxBudget != value)
                {
                    _maxBudget = value;
                    OnPropertyChanged();
                }
            }
        }

        public CarDto() { }

        public CarDto(CarBrand brand, decimal price)
        {
            Brand = brand;
            Price = price;
        }

        public CarDto(int id)
        {
            Id = id;
        }

        public CarDto(int id, CarBrand brand, decimal price)
        {
            Id = id;
            Brand = brand;
            Price = price;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
