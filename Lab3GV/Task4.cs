using System;

namespace Task4_TemplateMethod
{
    abstract class OrderProcessing
    {
        public void ProcessOrder()
        {
            SelectProduct();
            PlaceOrder();
            Pay();
            Deliver();
        }
        protected abstract void SelectProduct();
        protected abstract void PlaceOrder();
        protected abstract void Pay();
        protected abstract void Deliver();
    }

    class StandardOrderProcessing : OrderProcessing
    {
        protected override void SelectProduct() => Console.WriteLine("Выбор товара (стандартно)");
        protected override void PlaceOrder() => Console.WriteLine("Оформление заказа (стандартно)");
        protected override void Pay() => Console.WriteLine("Оплата при получении/картой");
        protected override void Deliver() => Console.WriteLine("Доставка: почта / курьер");
    }

    class ExpressOrderProcessing : OrderProcessing
    {
        protected override void SelectProduct() => Console.WriteLine("Выбор товара (экспресс)");
        protected override void PlaceOrder() => Console.WriteLine("Оформление экспресс-заказа");
        protected override void Pay() => Console.WriteLine("Оплата: быстрый платёж");
        protected override void Deliver() => Console.WriteLine("Доставка: экспресс-курьер за 1-2 дня");
    }

    class Task4
    {
        public static void Run()
        {
            Console.WriteLine("4. Template Method ");
            OrderProcessing standard = new StandardOrderProcessing();
            standard.ProcessOrder();
            Console.WriteLine();
            OrderProcessing express = new ExpressOrderProcessing();
            express.ProcessOrder();
            // Ответ: для предоплаты создать новый класс-наследник PrepaidOrderProcessing
            // и переопределить Pay()/Deliver(); существующий код не меняется.
        }
    }
}