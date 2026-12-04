using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ISA.Shared.CarDto;

namespace ISA.Shared
{
    public interface IView
    {
        /// <summary>
        /// Событие, генерируемое представлением при запросе пользователя на загрузку и отображение полного списка автомобилей.
        /// </summary>
        event Action? OnLoadAllCars;

        /// <summary>
        /// Событие, генерируемое при подтверждении пользователем создания нового автомобиля.
        /// </summary>
        /// <param name="e">Объект передачи данных, содержащий марку и стоимость добавляемого автомобиля.</param>
        event Action<CarDto>? OnCreateCar;

        /// <summary>
        /// Событие, генерируемое при сохранении пользователем измененных параметров существующего автомобиля.
        /// </summary>
        /// <param name="e">Объект передачи данных, содержащий идентификатор, новую марку и новую стоимость автомобиля.</param>
        event Action<CarDto>? OnUpdateCar;

        /// <summary>
        /// Событие, генерируемое при выборе пользователем автомобиля для удаления из системы.
        /// </summary>
        /// <param name="e">Объект передачи данных, содержащий уникальный идентификатор (ID) удаляемой записи.</param>
        event Action<CarDto>? OnDeleteCar;

        /// <summary>
        /// Событие, генерируемое при запросе фильтрации списка автомобилей по заданному ценовому лимиту.
        /// </summary>
        /// <param name="e">Объект передачи данных, содержащий максимальную сумму бюджета покупателя.</param>
        event Action<CarDto>? OnFilterByBudget;

        /// <summary>
        /// Событие, генерируемое при запросе пользователя на группировку всех автомобилей по их маркам.
        /// </summary>
        event Action? OnGroupByBrand;

        /// <summary>
        /// Отображает переданный список автомобилей в пользовательском интерфейсе.
        /// </summary>
        /// <param name="cars">Список объектов для отображения.</param>
        void DisplayCars(List<CarDto> cars);

        /// <summary>
        /// Отображает автомобили, сгруппированные по их маркам.
        /// </summary>
        /// <param name="groupedCars">Словарь, где ключом является марка, а значением — список автомобилей.</param>
        void DisplayGroupedCars(Dictionary<CarBrand, List<CarDto>> groupedCars);

        /// <summary>
        /// Отображает информационное сообщение или уведомление об ошибке для пользователя.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowMessage(string message);
    }
}
