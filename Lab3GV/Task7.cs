using System;
using System.Collections.Generic;

namespace Task7_Memento
{
    class CartMemento
    {
        public List<string> Items { get; }
        public CartMemento(List<string> items) => Items = new List<string>(items);
    }

    class ShoppingCart
    {
        private readonly List<string> _items = new();
        public void Add(string item) { _items.Add(item); Console.WriteLine($"Добавлено: {item}"); }
        public void Remove(string item) { _items.Remove(item); Console.WriteLine($"Удалено: {item}"); }
        public CartMemento Save() => new CartMemento(_items);
        public void Restore(CartMemento memento)
        {
            _items.Clear();
            _items.AddRange(memento.Items);
            Console.WriteLine("Корзина восстановлена: " + string.Join(", ", _items));
        }
        public void Show() => Console.WriteLine("Корзина: " + string.Join(", ", _items));
    }

    class Caretaker
    {
        private readonly Stack<CartMemento> _history = new();
        public void Save(CartMemento memento) => _history.Push(memento);
        public CartMemento Undo() => _history.Count > 0 ? _history.Pop() : null;
    }

    class Task7
    {
        public static void Run()
        {
            Console.WriteLine(" 7. Memento ");
            var cart = new ShoppingCart();
            var caretaker = new Caretaker();

            cart.Add("Телефон"); caretaker.Save(cart.Save());
            cart.Add("Чехол"); caretaker.Save(cart.Save());
            cart.Add("Наушники"); cart.Show();

            cart.Restore(caretaker.Undo());
            cart.Restore(caretaker.Undo());
            // Ответ: точки сохранения хранятся в Stack; ограничения — память и глубокое копирование.
        }
    }
}