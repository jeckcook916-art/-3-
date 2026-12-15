using System;
using System.Collections.Generic;

namespace Task2_Observer
{
    interface IObserver
    {
        void Update(string status);
    }

    class ClientNotification : IObserver
    {
        public void Update(string status) =>
            Console.WriteLine($"[Клиент] Уведомление: статус заказа изменён на '{status}'");
    }

    class ManagerNotification : IObserver
    {
        public void Update(string status) =>
            Console.WriteLine($"[Менеджер] Уведомление: статус заказа — '{status}'");
    }

    class AnalyticsSystem : IObserver
    {
        public void Update(string status) =>
            Console.WriteLine($"[Аналитика] Зафиксирован статус: '{status}'");
    }

    class Order
    {
        private readonly List<IObserver> _observers = new();
        private string _status;

        public void AddObserver(IObserver observer) => _observers.Add(observer);
        public void RemoveObserver(IObserver observer) => _observers.Remove(observer);

        public void NotifyObservers()
        {
            foreach (var obs in _observers) obs.Update(_status);
        }

        public void ChangeStatus(string newStatus)
        {
            _status = newStatus;
            Console.WriteLine($"\nСтатус заказа изменён -> {_status}");
            NotifyObservers();
        }
    }

    class Task2
    {
        public static void Run()
        {
            Console.WriteLine("2. Observer ");
            var order = new Order();
            order.AddObserver(new ClientNotification());
            order.AddObserver(new ManagerNotification());
            order.AddObserver(new AnalyticsSystem());

            order.ChangeStatus("Оформлен");
            order.ChangeStatus("В обработке");
            order.ChangeStatus("Отправлен");
            order.ChangeStatus("Доставлен");

            // Ответ: для безопасности нужны аутентификация/авторизация подписчиков,
            // проверка прав доступа, шифрование канала и логирование.
        }
    }
}