using System;
using System.Collections.Generic;
using ISA.BusinessLogic;
using ISA.Model;
using ISA.Shared;
using static ISA.Shared.CarDto;

namespace ISA.Presenter
{
    public class CarPresenter
    {
        private readonly IView _view;
        private readonly ILogic _logic;

        /// <summary>
        /// Инициализирует презентер и подписывает его на события вида и логики.
        /// </summary>
        /// <param name="view">Интерфейс представления.</param>
        /// <param name="logic">Интерфейс бизнес-логики.</param>
        public CarPresenter(IView view, ILogic logic)
        {
            _view = view;
            _logic = logic;

            _view.OnLoadAllCars += LoadAllCars;
            _view.OnCreateCar += CreateCar;
            _view.OnUpdateCar += UpdateCar;
            _view.OnDeleteCar += DeleteCar;
            _view.OnFilterByBudget += FilterByBudget;
            _view.OnGroupByBrand += GroupByBrand;

            _logic.OnOperationCompleted += OnOperationCompleted;
        }

        /// <summary>
        /// Выводит сообщение от бизнес-логики на экран.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        private void OnOperationCompleted(string message)
        {
            _view.ShowMessage(message);
        }

        /// <summary>
        /// Загружает список всех машин и передает их в представление.
        /// </summary>
        private void LoadAllCars()
        {
            List<Car> cars = _logic.GetAll();
            List<CarDto> carDtos = new List<CarDto>();

            foreach (Car car in cars)
            {
                carDtos.Add(new CarDto
                {
                    Id = car.Id,
                    Brand = car.Brand,
                    Price = car.Price
                });
            }

            _view.DisplayCars(carDtos);
        }

        /// <summary>
        /// Передает данные для создания новой машины в логику.
        /// </summary>
        /// <param name="e">Данные новой машины.</param>
        private void CreateCar(CarDto e)
        {
            _logic.Create(e.Brand, e.Price);
        }

        /// <summary>
        /// Передает данные для обновления машины в логику.
        /// </summary>
        /// <param name="e">Обновленные данные машины.</param>
        private void UpdateCar(CarDto e)
        {
            _logic.Update(e.Id, (CarBrand)e.Brand, e.Price);
        }

        /// <summary>
        /// Удаляет машину по ID.
        /// </summary>
        /// <param name="e">Данные с ID удаляемой машины.</param>
        private void DeleteCar(CarDto e)
        {
            _logic.Delete(e.Id);
        }

        /// <summary>
        /// Фильтрует машины по бюджету и отправляет результат на экран.
        /// </summary>
        /// <param name="e">Данные с максимальным бюджетом.</param>
        private void FilterByBudget(CarDto e)
        {
            List<Car> cars = _logic.GetCarByBudget(e.MaxBudget);
            List<CarDto> carDtos = new List<CarDto>();

            foreach (Car car in cars)
            {
                carDtos.Add(new CarDto
                {
                    Id = car.Id,
                    Brand = car.Brand,
                    Price = car.Price
                });
            }

            _view.DisplayCars(carDtos);
        }

        /// <summary>
        /// Группирует машины по брендам и передает словарь в представление.
        /// </summary>
        private void GroupByBrand()
        {
            var groupedCars = _logic.GroupByBrand();
            var result = new Dictionary<CarBrand, List<CarDto>>();

            foreach (var item in groupedCars)
            {
                CarBrand brand = item.Key;
                List<CarDto> list = new List<CarDto>();

                foreach (Car car in item.Value)
                {
                    list.Add(new CarDto
                    {
                        Id = car.Id,
                        Brand = car.Brand,
                        Price = car.Price
                    });
                }

                result[brand] = list;
            }

            _view.DisplayGroupedCars(result);
        }
    }
}
