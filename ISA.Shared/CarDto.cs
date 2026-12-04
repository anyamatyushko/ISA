using System;

namespace ISA.Shared
{
    public class CarDto : EventArgs
    {
        public int Id { get; set; }
        public CarBrand Brand { get; set; }
        public decimal Price { get; set; }
        public decimal MaxBudget { get; set; }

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
    }
}
