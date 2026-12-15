using System;
using System.Collections.Generic;
using System.Linq;

namespace Task5_Iterator
{
    class Product
    {
        public string Name { get; }
        public string Category { get; }
        public decimal Price { get; }
        public int Popularity { get; }

        public Product(string name, string category, decimal price, int popularity)
        {
            Name = name; Category = category; Price = price; Popularity = popularity;
        }

        public override string ToString() => $"{Name} ({Category}, {Price} руб., поп. {Popularity})";
    }

    interface CatalogIterator
    {
        bool HasNext();
        Product Next();
        List<Product> Next(int count);
        List<Product> GetNext(int count);
        void Reset();
    }

    abstract class BaseIterator : CatalogIterator
    {
        protected List<Product> _items;
        protected int _index = 0;
        protected BaseIterator(List<Product> items) => _items = items;

        public bool HasNext() => _index < _items.Count;
        public Product Next() => _items[_index++];

        public List<Product> Next(int count)
        {
            var res = new List<Product>();
            for (int i = 0; i < count && HasNext(); i++) res.Add(Next());
            return res;
        }

        public List<Product> GetNext(int count) => Next(count);
        public void Reset() => _index = 0;
    }

    class CategoryIterator : BaseIterator
    {
        public CategoryIterator(List<Product> items, string category)
            : base(items.Where(p => p.Category == category).ToList()) { }
    }

    class PriceIterator : BaseIterator
    {
        public PriceIterator(List<Product> items) : base(items.OrderBy(p => p.Price).ToList()) { }
    }

    class PopularityIterator : BaseIterator
    {
        public PopularityIterator(List<Product> items) : base(items.OrderByDescending(p => p.Popularity).ToList()) { }
    }

    class Catalog
    {
        private readonly List<Product> _products;
        public Catalog(List<Product> products) => _products = products;

        public CatalogIterator CreateCategoryIterator(string category) => new CategoryIterator(_products, category);
        public CatalogIterator CreatePriceIterator() => new PriceIterator(_products);
        public CatalogIterator CreatePopularityIterator() => new PopularityIterator(_products);
    }

    class Task5
    {
        public static void Run()
        {
            Console.WriteLine("5. Iterator ");
            var products = new List<Product>
            {
                new Product("Телефон", "Электроника", 30000, 95),
                new Product("Футболка", "Одежда", 1500, 40),
                new Product("Наушники", "Электроника", 5000, 80),
                new Product("Джинсы", "Одежда", 3500, 60)
            };
            var catalog = new Catalog(products);

            Console.WriteLine("По категории 'Электроника':");
            var cat = catalog.CreateCategoryIterator("Электроника");
            while (cat.HasNext()) Console.WriteLine("  " + cat.Next());

            Console.WriteLine("По цене:");
            var price = catalog.CreatePriceIterator();
            while (price.HasNext()) Console.WriteLine("  " + price.Next());

            Console.WriteLine("По популярности:");
            var pop = catalog.CreatePopularityIterator();
            foreach (var p in pop.Next(3)) Console.WriteLine("  " + p);

            // Ответ: если товаров нет — HasNext() = false, можно добавить IsEmpty()/Null-итератор.
        }
    }
}