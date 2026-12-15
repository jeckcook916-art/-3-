using System;

namespace Task1_Strategy
{
    abstract class PaymentStrategy
    {
        public abstract void ProcessPayment(decimal amount);
    }

    class CardPayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount) =>
            Console.WriteLine($"[Карта] Оплачено {amount} руб. через кредитную карту.");
    }

    class PayPalPayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount) =>
            Console.WriteLine($"[PayPal] Оплачено {amount} руб. через PayPal.");
    }

    class CashOnDeliveryPayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount) =>
            Console.WriteLine($"[Наличные] Заказ на {amount} руб. будет оплачен при получении.");
    }

    class SberbankOnlinePayment : PaymentStrategy
    {
        public override void ProcessPayment(decimal amount) =>
            Console.WriteLine($"[Сбербанк Онлайн] Оплачено {amount} руб. через API Sberbank (заглушка).");
    }

    class Order
    {
        private PaymentStrategy _strategy;
        public void SetPaymentStrategy(PaymentStrategy strategy) => _strategy = strategy;
        public void Pay(decimal amount)
        {
            if (_strategy == null) Console.WriteLine("Способ оплаты не выбран!");
            else _strategy.ProcessPayment(amount);
        }
    }

    class Task1
    {
        public static void Run()
        {
            Console.WriteLine(" 1. Strategy ");
            var order = new Order();
            decimal amount = 12500m;
            order.SetPaymentStrategy(new CardPayment()); order.Pay(amount);
            order.SetPaymentStrategy(new PayPalPayment()); order.Pay(amount);
            order.SetPaymentStrategy(new CashOnDeliveryPayment()); order.Pay(amount);
            order.SetPaymentStrategy(new SberbankOnlinePayment()); order.Pay(amount);
        }
    }
}