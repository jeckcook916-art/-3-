using System;

namespace Task6_State
{
    abstract class OrderState
    {
        public abstract void ProcessOrder(OrderContext order);
        public abstract string GetStatus();
    }

    class NewState : OrderState
    {
        public override void ProcessOrder(OrderContext order)
        {
            Console.WriteLine("Заказ оформлен -> В обработку");
            order.SetState(new ProcessingState());
        }
        public override string GetStatus() => "Новый";
    }

    class ProcessingState : OrderState
    {
        public override void ProcessOrder(OrderContext order)
        {
            Console.WriteLine("Заказ обработан -> Отправлен");
            order.SetState(new ShippedState());
        }
        public override string GetStatus() => "В обработке";
    }

    class ShippedState : OrderState
    {
        public override void ProcessOrder(OrderContext order)
        {
            Console.WriteLine("Заказ доставлен");
            order.SetState(new DeliveredState());
        }
        public override string GetStatus() => "Отправлен";
    }

    class DeliveredState : OrderState
    {
        public override void ProcessOrder(OrderContext order) =>
            Console.WriteLine("Заказ уже доставлен. Переход невозможен.");
        public override string GetStatus() => "Доставлен";
    }

    class CanceledState : OrderState
    {
        public override void ProcessOrder(OrderContext order) =>
            Console.WriteLine("Заказ отменён. Дальнейшая обработка невозможна.");
        public override string GetStatus() => "Отменён";
    }

    class OrderContext
    {
        private OrderState _state = new NewState();
        public void SetState(OrderState state) => _state = state;
        public string GetStatus() => _state.GetStatus();
        public void Process() => _state.ProcessOrder(this);
        public void Cancel()
        {
            if (_state is DeliveredState)
            {
                Console.WriteLine("Нельзя отменить доставленный заказ.");
                return;
            }
            SetState(new CanceledState());
        }
    }

    class Task6
    {
        public static void Run()
        {
            Console.WriteLine(" 6. State ");
            var order = new OrderContext();
            Console.WriteLine($"Статус: {order.GetStatus()}");
            order.Process(); Console.WriteLine($"Статус: {order.GetStatus()}");
            order.Process(); Console.WriteLine($"Статус: {order.GetStatus()}");
            order.Process(); Console.WriteLine($"Статус: {order.GetStatus()}");
            order.Process();
            // Ответ: корректность переходов обеспечивают сами классы состояний; для управления
            // добавляются Cancel() и проверки допустимых переходов.
        }
    }
}