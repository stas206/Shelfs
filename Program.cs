using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace полки
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int slotCount = 5;
            var shelfA = new Shelf('A', slotCount);
            var shelfB = new Shelf('B', slotCount);

            var placedJournal = new Journal<PlacedEvent>();
            var takenJournal = new Journal<TakenEvent>();
            var movedJournal = new Journal<MovedEvent>();
            var failedJournal = new Journal<FailedAttemptEvent>();

            // Загрузка журналов при старте
            placedJournal.LoadFromFile("placed.log");
            takenJournal.LoadFromFile("taken.log");
            movedJournal.LoadFromFile("moved.log");
            failedJournal.LoadFromFile("failed.log");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== Склад ===");
                Console.WriteLine("1 - Положить товар");
                Console.WriteLine("2 - Забрать товар");
                Console.WriteLine("3 - Перенести товар");
                Console.WriteLine("4 - Показать журналы");
                Console.WriteLine("5 - Выход");
                Console.Write("Ваш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Введите число от 1 до 5.");
                    continue;
                }

                switch (choice)
                {
                    case 1: // Положить товар
                        HandlePlace(shelfA, shelfB, placedJournal, failedJournal);
                        break;
                    case 2: // Забрать товар
                        HandleTake(shelfA, shelfB, takenJournal, failedJournal);
                        break;
                    case 3: // Перенести товар
                        HandleMove(shelfA, shelfB, movedJournal, failedJournal);
                        break;
                    case 4: // Показать журналы
                        ShowJournals(placedJournal, takenJournal, movedJournal, failedJournal);
                        break;
                    case 5: // Выход
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }

            // Сохранение журналов при выходе
            placedJournal.SaveToFile("placed.log");
            takenJournal.SaveToFile("taken.log");
            movedJournal.SaveToFile("moved.log");
            failedJournal.SaveToFile("failed.log");
        }

        static void HandlePlace(
        Shelf shelfA, Shelf shelfB,
        Journal<PlacedEvent> placedJournal,
        Journal<FailedAttemptEvent> failedJournal)
        {
            Console.Write("Полка (A или B): ");
            char shelfName = char.ToUpper(Console.ReadKey().KeyChar);
            Console.WriteLine();

            if (shelfName != 'A' && shelfName != 'B')
            {
                Console.WriteLine("Некорректная полка.");
                return;
            }

            Console.Write("Номер слота (1-5): ");
            if (!int.TryParse(Console.ReadLine(), out int slot) || slot < 1 || slot > 5)
            {
                Console.WriteLine("Некорректный номер слота.");
                return;
            }

            Console.Write("Название товара: ");
            string itemName = Console.ReadLine();

            Shelf shelf = shelfName == 'A' ? shelfA : shelfB;
            bool success = shelf.Place(slot, itemName);

            if (success)
            {
                placedJournal.Add(new PlacedEvent(shelfName, slot, itemName));
                Console.WriteLine("Операция выполнена.");
            }
            else
            {
                string reason = string.IsNullOrEmpty(shelf.Peek(slot))
                    ? "неверный номер слота"
                    : "слот занят";
                failedJournal.Add(new FailedAttemptEvent("Положить", shelfName, slot, reason));
                Console.WriteLine($"Нельзя положить: {reason}.");
            }
        }

        static void HandleTake(
    Shelf shelfA, Shelf shelfB,
    Journal<TakenEvent> takenJournal,
    Journal<FailedAttemptEvent> failedJournal)
        {
            Console.Write("Полка (A или B): ");
            char shelfName;
            if (!char.TryParse(Console.ReadLine()?.Trim().ToUpper(), out shelfName) ||
                (shelfName != 'A' && shelfName != 'B'))
            {
                Console.WriteLine("Некорректная полка. Допустимы только A или B.");
                return;
            }

            Console.Write($"Номер слота (1-{shelfA.SlotCount}): ");
            if (!int.TryParse(Console.ReadLine(), out int slot) ||
                slot < 1 || slot > shelfA.SlotCount)
            {
                Console.WriteLine($"Некорректный номер слота. Допустимы значения от 1 до {shelfA.SlotCount}.");
                return;
            }

            Shelf selectedShelf = shelfName == 'A' ? shelfA : shelfB;
            string itemName;

            if (selectedShelf.Take(slot, out itemName))
            {
                // Успешное изъятие - записываем в журнал
                takenJournal.Add(new TakenEvent(shelfName, slot, itemName));
                Console.WriteLine($"Забран товар: {itemName}");
            }
            else
            {
                // Неудачная попытка - записываем в журнал ошибок
                string reason = string.IsNullOrEmpty(selectedShelf.Peek(slot))
                    ? "слот пуст"
                    : "неизвестная ошибка";

                failedJournal.Add(new FailedAttemptEvent(
                    "Забрать",
                    shelfName,
                    slot,
                    reason
                ));
                Console.WriteLine($"Нельзя забрать: {reason}.");
            }
        }

        static void HandleMove(
    Shelf shelfA, Shelf shelfB,
    Journal<MovedEvent> movedJournal,
    Journal<FailedAttemptEvent> failedJournal)
        {
            // Источник
            Console.Write("Полка-источник (A или B): ");
            char sourceShelfName;
            if (!char.TryParse(Console.ReadLine()?.Trim().ToUpper(), out sourceShelfName) ||
                (sourceShelfName != 'A' && sourceShelfName != 'B'))
            {
                Console.WriteLine("Некорректная полка-источник. Допустимы только A или B.");
                return;
            }

            Console.Write($"Номер слота-источника (1-{shelfA.SlotCount}): ");
            if (!int.TryParse(Console.ReadLine(), out int sourceSlot) ||
                sourceSlot < 1 || sourceSlot > shelfA.SlotCount)
            {
                Console.WriteLine($"Некорректный номер слота. Допустимы значения от 1 до {shelfA.SlotCount}.");
                return;
            }

            // Назначение
            Console.Write("Полка-назначение (A или B): ");
            char destShelfName;
            if (!char.TryParse(Console.ReadLine()?.Trim().ToUpper(), out destShelfName) ||
                (destShelfName != 'A' && destShelfName != 'B'))
            {
                Console.WriteLine("Некорректная полка-назначение. Допустимы только A или B.");
                return;
            }

            Console.Write($"Номер слота-назначения (1-{shelfA.SlotCount}): ");
            if (!int.TryParse(Console.ReadLine(), out int destSlot) ||
                destSlot < 1 || destSlot > shelfA.SlotCount)
            {
                Console.WriteLine($"Некорректный номер слота. Допустимы значения от 1 до {shelfA.SlotCount}.");
                return;
            }

            // Проверяем, что источник и назначение - разные слоты
            if (sourceShelfName == destShelfName && sourceSlot == destSlot)
            {
                Console.WriteLine("Нельзя перенести товар в тот же слот.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Перенести",
                    $"источник и назначение совпадают ({sourceShelfName}:{sourceSlot})"
                ));
                return;
            }

            Shelf sourceShelf = sourceShelfName == 'A' ? shelfA : shelfB;
            Shelf destShelf = destShelfName == 'A' ? shelfA : shelfB;

            // Проверяем, что в слоте-источнике есть товар
            string itemName = sourceShelf.Peek(sourceSlot);
            if (string.IsNullOrEmpty(itemName))
            {
                Console.WriteLine("Нельзя перенести: слот-источник пуст.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Перенести",
                    sourceShelfName,
                    sourceSlot,
                    "слот-источник пуст"
                ));
                return;
            }

            // Проверяем, что слот-назначения свободен
            if (!string.IsNullOrEmpty(destShelf.Peek(destSlot)))
            {
                Console.WriteLine("Нельзя перенести: слот-назначения занят.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Перенести",
                    $"слот-назначения {destShelfName}:{destSlot} занят"
                ));
                return;
            }

            // Выполняем перенос
            if (sourceShelf.Take(sourceSlot, out itemName) && destShelf.Place(destSlot, itemName))
            {
                // Успешный перенос - записываем в журнал
                movedJournal.Add(new MovedEvent(
                    sourceShelfName, sourceSlot,
                    destShelfName, destSlot,
                    itemName
                ));
                Console.WriteLine("Операция выполнена.");
            }
            else
            {
                // Это не должно происходить, если логика выше корректна,
                // но на всякий случай обрабатываем ошибку
                Console.WriteLine("Не удалось выполнить перенос.");
                failedJournal.Add(new FailedAttemptEvent(
                    "Перенести",
                    "неизвестная ошибка при переносе"
                ));
            }
        }

        static void ShowJournals(Journal<PlacedEvent> placedJournal, Journal<TakenEvent> takenJournal, Journal<MovedEvent> movedJournal, Journal<FailedAttemptEvent> failedJournal)
        {
            Console.WriteLine("\n--- Размещения ---");
            if (!placedJournal.GetAll().Any())
            {
                Console.WriteLine("Записей нет.");
            }
            else
            {
                foreach (var entry in placedJournal.GetAll())
                {
                    Console.WriteLine(entry.ToScreenLine());
                }
            }

            Console.WriteLine("\n--- Изъятия ---");
            if (!takenJournal.GetAll().Any())
            {
                Console.WriteLine("Записей нет.");
            }
            else
            {
                foreach (var entry in takenJournal.GetAll())
                {
                    Console.WriteLine(entry.ToScreenLine());
                }
            }

            Console.WriteLine("\n--- Переносы ---");
            if (!movedJournal.GetAll().Any())
            {
                Console.WriteLine("Записей нет.");
            }
            else
            {
                foreach (var entry in movedJournal.GetAll())
                {
                    Console.WriteLine(entry.ToScreenLine());
                }
            }

            Console.WriteLine("\n--- Неуспешные попытки ---");
            if (!failedJournal.GetAll().Any())
            {
                Console.WriteLine("Записей нет.");
            }
            else
            {
                foreach (var entry in failedJournal.GetAll())
                {
                    Console.WriteLine(entry.ToScreenLine());
                }
            }
        }

    }
}
