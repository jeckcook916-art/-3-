using System;
using System.Collections.Generic;

namespace Task8_Visitor
{
    abstract class Visitor
    {
        public abstract void VisitProduct(ProductElement product);
        public abstract void VisitBox(BoxElement box);
        public abstract void VisitDiscount(BoxElement box);
        public abstract void VisitTax(ProductElement product);
    }

    class DeliveryCostCalculator : Visitor
    {
        public override void VisitProduct(ProductElement product) =>
            Console.WriteLine($"[Доставка] Товар {product.Name}: +100 руб.");
        public override void VisitBox(BoxElement box) =>
            Console.WriteLine($"[Доставка] Коробка {box.Name}: +200 руб.");
        public override void VisitDiscount(BoxElement box) =>
            Console.WriteLine($"[Доставка] Скидка на коробку {box.Name}");
        public override void VisitTax(ProductElement product) =>
            Console.WriteLine($"[Доставка] Налог на товар {product.Name}");
    }

    class TaxCalculator : Visitor
    {
        public override void VisitProduct(ProductElement product) =>
            Console.WriteLine($"[Налог] Товар {product.Name}: 20% от {product.Price}");
        public override void VisitBox(BoxElement box) =>
            Console.WriteLine($"[Налог] Коробка {box.Name}: налог на упаковку");
        public override void VisitDiscount(BoxElement box) =>
            Console.WriteLine($"[Налог] Скидка для коробки {box.Name}");
        public override void VisitTax(ProductElement product) =>
            Console.WriteLine($"[Налог] Расчёт налога для {product.Name}");
    }

    abstract class Element
    {
        public abstract void Accept(Visitor visitor);
    }

    class ProductElement : Element
    {
        public string Name { get; }
        public decimal Price { get; }
        public ProductElement(string name, decimal price) { Name = name; Price = price; }
        public override void Accept(Visitor visitor) => visitor.VisitProduct(this);
    }

    class BoxElement : Element
    {
        public string Name { get; }
        private readonly List<Element> _children = new();
        public BoxElement(string name) => Name = name;
        public void Add(Element e) => _children.Add(e);
        public override void Accept(Visitor visitor)
        {
            visitor.VisitBox(this);
            foreach (var child in _children) child.Accept(visitor);
        }
    }

    class Task8
    {
        public static void Run()
        {
            Console.WriteLine(" 8. Visitor ");
            var box = new BoxElement("Основная коробка");
            box.Add(new ProductElement("Телефон", 30000));
            box.Add(new ProductElement("Зарядка", 1500));

            var delivery = new DeliveryCostCalculator();
            var tax = new TaxCalculator();

            box.Accept(delivery);
            Console.WriteLine();
            box.Accept(tax);
            // Ответ: новый расчёт добавляется как новый наследник Visitor (например, DiscountCalculator);
            // классы Element не меняются.
        }
    }
}