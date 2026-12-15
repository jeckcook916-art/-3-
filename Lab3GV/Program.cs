using System;
using Task1_Strategy;
using Task2_Observer;
using Task3_Command;
using Task4_TemplateMethod;
using Task5_Iterator;
using Task6_State;
using Task7_Memento;
using Task8_Visitor;
using Task9_Mediator;
using Task10_ChainOfResponsibility;

class Program
{
    static void Main()
    {
        Task1.Run(); Console.WriteLine();
        Task2.Run(); Console.WriteLine();
        Task3.Run(); Console.WriteLine();
        Task4.Run(); Console.WriteLine();
        Task5.Run(); Console.WriteLine();
        Task6.Run(); Console.WriteLine();
        Task7.Run(); Console.WriteLine();
        Task8.Run(); Console.WriteLine();
        Task9.Run(); Console.WriteLine();
        Task10.Run();

        Console.WriteLine("\nНажмите Enter для выхода...");
        Console.ReadLine();
    }
}