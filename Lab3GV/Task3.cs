using System;
using System.Collections.Generic;

namespace Task3_Command
{
    abstract class Command
    {
        public abstract void Execute();
        public abstract void Undo();
    }

    class Lift
    {
        public int Floor { get; private set; } = 1;
        public bool DoorOpen { get; private set; } = false;
        public void MoveUp() { Floor++; Console.WriteLine($"[Лифт] Этаж {Floor}"); }
        public void MoveDown() { Floor--; Console.WriteLine($"[Лифт] Этаж {Floor}"); }
        public void OpenDoor() { DoorOpen = true; Console.WriteLine("[Лифт] Двери открыты"); }
        public void CloseDoor() { DoorOpen = false; Console.WriteLine("[Лифт] Двери закрыты"); }
    }

    class MoveUpCommand : Command
    {
        private readonly Lift _lift;
        public MoveUpCommand(Lift lift) => _lift = lift;
        public override void Execute() => _lift.MoveUp();
        public override void Undo() => _lift.MoveDown();
    }

    class MoveDownCommand : Command
    {
        private readonly Lift _lift;
        public MoveDownCommand(Lift lift) => _lift = lift;
        public override void Execute() => _lift.MoveDown();
        public override void Undo() => _lift.MoveUp();
    }

    class OpenDoorCommand : Command
    {
        private readonly Lift _lift;
        public OpenDoorCommand(Lift lift) => _lift = lift;
        public override void Execute() => _lift.OpenDoor();
        public override void Undo() => _lift.CloseDoor();
    }

    class CloseDoorCommand : Command
    {
        private readonly Lift _lift;
        public CloseDoorCommand(Lift lift) => _lift = lift;
        public override void Execute() => _lift.CloseDoor();
        public override void Undo() => _lift.OpenDoor();
    }

    class CommandHistory
    {
        private readonly List<Command> _history = new();
        public void SaveCommand(Command command) => _history.Add(command);
        public Command GetCommand(int index) => _history[index];
        public void ClearHistory() => _history.Clear();

        public void UndoLast()
        {
            if (_history.Count > 0)
            {
                var last = _history[^1];
                _history.RemoveAt(_history.Count - 1);
                last.Undo();
            }
            else Console.WriteLine("История пуста.");
        }
    }

    class LiftControl
    {
        private readonly CommandHistory _history = new();
        public void ExecuteCommand(Command command)
        {
            command.Execute();
            _history.SaveCommand(command);
        }
        public void UndoLast() => _history.UndoLast();
    }

    class Task3
    {
        public static void Run()
        {
            Console.WriteLine(" 3. Command ");
            var lift = new Lift();
            var control = new LiftControl();

            control.ExecuteCommand(new OpenDoorCommand(lift));
            control.ExecuteCommand(new CloseDoorCommand(lift));
            control.ExecuteCommand(new MoveUpCommand(lift));
            control.ExecuteCommand(new MoveUpCommand(lift));

            Console.WriteLine("\nОтмена последней команды:");
            control.UndoLast();
            // Ответ: несколько отмен — цикл по UndoLast() или метод UndoLast(int count).
            // Ограничения: память на историю, побочные эффекты, необходимость снимков состояния.
        }
    }
}