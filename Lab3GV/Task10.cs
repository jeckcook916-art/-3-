using System;

namespace Task10_ChainOfResponsibility
{
    abstract class Handler
    {
        protected Handler _next;
        public void SetNext(Handler next) => _next = next;
        public abstract void HandleRequest(string request);
    }

    class ManagerHandler : Handler
    {
        public override void HandleRequest(string request)
        {
            if (request.Contains("мелкий") || request.Contains("до 1000"))
                Console.WriteLine($"[Менеджер] Обработал запрос: {request}");
            else _next?.HandleRequest(request);
        }
    }

    class SupervisorHandler : Handler
    {
        public override void HandleRequest(string request)
        {
            if (request.Contains("средний") || request.Contains("до 10000"))
                Console.WriteLine($"[Руководитель] Обработал запрос: {request}");
            else _next?.HandleRequest(request);
        }
    }

    class SupportHandler : Handler
    {
        public override void HandleRequest(string request)
        {
            if (request.Contains("крупный") || request.Contains("свыше 10000"))
                Console.WriteLine($"[Поддержка] Обработал запрос: {request}");
            else Console.WriteLine($"[Система] Запрос не обработан: {request}");
        }
    }

    class Task10
    {
        public static void Run()
        {
            Console.WriteLine(" 10. Chain of Responsibility ");
            var manager = new ManagerHandler();
            var supervisor = new SupervisorHandler();
            var support = new SupportHandler();

            manager.SetNext(supervisor);
            supervisor.SetNext(support);

            manager.HandleRequest("Возврат: мелкий товар до 1000 руб.");
            manager.HandleRequest("Возврат: средний товар до 10000 руб.");
            manager.HandleRequest("Возврат: крупный товар свыше 10000 руб.");
            manager.HandleRequest("Возврат: неизвестный запрос");
            // Ответ: если запрос не обработан — последний обработчик (или NullHandler) логирует отказ.
        }
    }
}