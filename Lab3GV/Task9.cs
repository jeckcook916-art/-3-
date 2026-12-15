using System;

namespace Task9_Mediator
{
    abstract class Mediator
    {
        public abstract void Notify(string from, string message);
    }

    class OrderMediator : Mediator
    {
        public Client Client { get; set; }
        public Manager Manager { get; set; }
        public Warehouse Warehouse { get; set; }

        public override void Notify(string from, string message)
        {
            Console.WriteLine($"[Mediator] {from} -> {message}");
            if (from != "Client" && Client != null) Client.Receive(message);
            if (from != "Manager" && Manager != null) Manager.Receive(message);
            if (from != "Warehouse" && Warehouse != null) Warehouse.Receive(message);
        }
    }

    abstract class Component
    {
        protected Mediator _mediator;
        protected Component(Mediator mediator) => _mediator = mediator;
        public abstract void Send(string message);
        public abstract void Receive(string message);
    }

    class Client : Component
    {
        public Client(Mediator m) : base(m) { }
        public override void Send(string message) => _mediator.Notify("Client", message);
        public override void Receive(string message) => Console.WriteLine($"[Клиент получил] {message}");
    }

    class Manager : Component
    {
        public Manager(Mediator m) : base(m) { }
        public override void Send(string message) => _mediator.Notify("Manager", message);
        public override void Receive(string message) => Console.WriteLine($"[Менеджер получил] {message}");
    }

    class Warehouse : Component
    {
        public Warehouse(Mediator m) : base(m) { }
        public override void Send(string message) => _mediator.Notify("Warehouse", message);
        public override void Receive(string message) => Console.WriteLine($"[Склад получил] {message}");
    }

    class Task9
    {
        public static void Run()
        {
            Console.WriteLine(" 9. Mediator ");
            var mediator = new OrderMediator();
            var client = new Client(mediator);
            var manager = new Manager(mediator);
            var warehouse = new Warehouse(mediator);

            mediator.Client = client;
            mediator.Manager = manager;
            mediator.Warehouse = warehouse;

            client.Send("Оформил заказ №1");
            manager.Send("Заказ №1 передан на склад");
            warehouse.Send("Заказ №1 собран");
            // Ответ: безопасность — проверка прав отправителя, валидация сообщений,
            // логирование и шифрование канала; можно ввести роли и белый список команд.
        }
    }
}