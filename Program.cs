using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace lab_IS_c_
{
    class Program
    {
        static ProductionSystem ps = new ProductionSystem();
        static List<string> selectedGoals = new List<string>();
        static bool systemInitialized = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Продукционная модель: Кулинарные рецепты";

            ShowMainMenu();
        }

        static void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                PrintHeader();

                Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                        ГЛАВНОЕ МЕНЮ                        ║");
                Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
                Console.WriteLine($"║ Выбранных целей: {selectedGoals.Count,-42}║");
                Console.WriteLine("╟────────────────────────────────────────────────────────────╢");
                Console.WriteLine("║ 1. Загрузить данные                                        ║");
                Console.WriteLine("║ 2. Управление целями                                       ║");
                Console.WriteLine("║ 3. Прямой вывод                                            ║");
                Console.WriteLine("║ 4. Обратный вывод                                          ║");
                Console.WriteLine("║ 5. Показать все правила                                    ║");
                Console.WriteLine("║ 6. Показать все факты                                      ║");
                Console.WriteLine("║ 7. Показать известные факты                                ║");
                Console.WriteLine("║ 0. Выход                                                   ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        LoadData();
                        break;
                    case "2":
                        ManageGoals();
                        break;
                    case "3":
                        RunForwardChaining();
                        break;
                    case "4":
                        RunBackwardChaining();
                        break;
                    case "5":
                        ShowAllRules();
                        break;
                    case "6":
                        ShowAllFacts();
                        break;
                    case "7":
                        ShowKnownFacts();
                        break;
                    case "0":
                        Console.WriteLine("\nВыход из программы...");
                        return;
                    default:
                        Console.WriteLine("\nНеверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void PrintHeader()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║          ПРОДУКЦИОННАЯ СИСТЕМА: КУЛИНАРНЫЕ РЕЦЕПТЫ         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            if (systemInitialized)
            {
                Console.WriteLine($"Фактов: {ps.Facts.Count}, Правил: {ps.Rules.Count}, Целей: {selectedGoals.Count}");
                Console.WriteLine(new string('═', 60) + "\n");
            }
        }

        static void LoadData()
        {
            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ЗАГРУЗКА ДАННЫХ                         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            try
            {
                Console.Write("Введите путь к файлу фактов [facts.txt]: ");
                string factsFile = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(factsFile)) factsFile = "facts.txt";

                Console.Write("Введите путь к файлу правил [rules.txt]: ");
                string rulesFile = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(rulesFile)) rulesFile = "rules.txt";

                Console.WriteLine("\n" + new string('─', 60));
                Console.WriteLine("Загрузка...");

                ps.LoadFacts(factsFile);
                ps.LoadRules(rulesFile);

                var initialFacts = new List<string>();
                for (int i = 1; i <= 25; i++)
                {
                    initialFacts.Add($"f{i:D2}");
                }
                ps.InitializeKnownFacts(initialFacts);

                systemInitialized = true;

                Console.WriteLine("\nДанные успешно загружены!");
                Console.WriteLine($"  Фактов: {ps.Facts.Count}");
                Console.WriteLine($"  Правил: {ps.Rules.Count}");
                Console.WriteLine($"  Исходных фактов: {initialFacts.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка загрузки данных: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void ManageGoals()
        {
            if (!systemInitialized)
            {
                ShowNotInitializedMessage();
                return;
            }

            while (true)
            {
                Console.Clear();
                PrintHeader();
                Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                    УПРАВЛЕНИЕ ЦЕЛЯМИ                       ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

                Console.WriteLine($"Текущие цели: {selectedGoals.Count}\n");

                if (selectedGoals.Count > 0)
                {
                    Console.WriteLine("Список целей:");
                    Console.WriteLine(new string('─', 60));
                    for (int i = 0; i < selectedGoals.Count; i++)
                    {
                        var fact = ps.Facts[selectedGoals[i]];
                        Console.WriteLine($"  {i + 1,2}. {fact.Id}: {fact.Description}");
                    }
                    Console.WriteLine(new string('─', 60));
                }
                else
                {
                    Console.WriteLine("  Нет выбранных целей");
                    Console.WriteLine(new string('─', 60));
                }

                Console.WriteLine("\nДоступные действия:");
                Console.WriteLine("  1. Добавить цель");
                Console.WriteLine("  2. Удалить цель");
                Console.WriteLine("  3. Очистить все цели");
                Console.WriteLine("  4. Назад в главное меню");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddGoal();
                        break;
                    case "2":
                        RemoveGoal();
                        break;
                    case "3":
                        selectedGoals.Clear();
                        Console.WriteLine("\nВсе цели очищены.");
                        Console.WriteLine("Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("\nНеверный выбор. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void AddGoal()
        {
            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ДОБАВЛЕНИЕ ЦЕЛИ                         ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            Console.WriteLine("Доступные цели (факты уровня 2 и выше):\n");
            Console.WriteLine(new string('─', 80));

            var availableGoals = ps.Facts.Values
                .Where(f => f.Level >= 2 && !selectedGoals.Contains(f.Id))
                .OrderBy(f => f.Id)
                .ToList();

            int page = 0;
            int pageSize = 15;
            int totalPages = (int)Math.Ceiling(availableGoals.Count / (double)pageSize);

            while (true)
            {
                Console.Clear();
                PrintHeader();
                Console.WriteLine($"╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║          ДОБАВЛЕНИЕ ЦЕЛИ (стр. {page + 1}/{totalPages})             ║");
                Console.WriteLine($"╚════════════════════════════════════════════════════════════╝\n");

                int start = page * pageSize;
                int end = Math.Min(start + pageSize, availableGoals.Count);

                for (int i = start; i < end; i++)
                {
                    var fact = availableGoals[i];
                    Console.WriteLine($"  {i + 1,3}. {fact.Id}: {fact.Description}");
                }

                Console.WriteLine(new string('─', 80));
                Console.WriteLine($"\nВсего доступно целей: {availableGoals.Count}");
                Console.WriteLine($"На странице: {end - start} из {availableGoals.Count}");

                if (page > 0) Console.Write("  [P] Предыдущая страница  ");
                if (page < totalPages - 1) Console.Write("  [N] Следующая страница  ");
                Console.WriteLine("  [0] Отмена");

                Console.Write("\nВведите номер цели или команду: ");
                string input = Console.ReadLine().Trim();

                if (input.ToUpper() == "P" && page > 0)
                {
                    page--;
                    continue;
                }
                else if (input.ToUpper() == "N" && page < totalPages - 1)
                {
                    page++;
                    continue;
                }
                else if (input == "0")
                {
                    return;
                }
                else if (int.TryParse(input, out int index) && index >= 1 && index <= availableGoals.Count)
                {
                    var selectedFact = availableGoals[index - 1];
                    if (!selectedGoals.Contains(selectedFact.Id))
                    {
                        selectedGoals.Add(selectedFact.Id);
                        Console.WriteLine($"\nЦель {selectedFact.Id} добавлена: {selectedFact.Description}");
                        Console.WriteLine("Нажмите любую клавишу...");
                        Console.ReadKey();
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"\nЦель {selectedFact.Id} уже выбрана.");
                        Console.WriteLine("Нажмите любую клавишу...");
                        Console.ReadKey();
                    }
                }
                else
                {
                    if (ps.Facts.ContainsKey(input))
                    {
                        var fact = ps.Facts[input];
                        if (fact.Level < 2)
                        {
                            Console.WriteLine($"\nФакт {input} является исходным ингредиентом (уровень 1).");
                        }
                        else if (selectedGoals.Contains(input))
                        {
                            Console.WriteLine($"\nЦель {input} уже выбрана.");
                        }
                        else
                        {
                            selectedGoals.Add(input);
                            Console.WriteLine($"\nЦель {input} добавлена: {fact.Description}");
                        }
                        Console.WriteLine("Нажмите любую клавишу...");
                        Console.ReadKey();
                        return;
                    }
                    else
                    {
                        Console.WriteLine($"\nНеверный ввод.");
                        Console.WriteLine("Нажмите любую клавишу...");
                        Console.ReadKey();
                    }
                }
            }
        }

        static void RemoveGoal()
        {
            if (selectedGoals.Count == 0)
            {
                Console.WriteLine("\nНет выбранных целей для удаления.");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    УДАЛЕНИЕ ЦЕЛИ                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            Console.WriteLine("Выбранные цели:\n");
            Console.WriteLine(new string('─', 80));

            for (int i = 0; i < selectedGoals.Count; i++)
            {
                var fact = ps.Facts[selectedGoals[i]];
                Console.WriteLine($"  {i + 1,2}. {fact.Id}: {fact.Description}");
            }

            Console.WriteLine(new string('─', 80));
            Console.Write("\nВведите номер цели для удаления или 0 для отмены: ");

            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= selectedGoals.Count)
            {
                string removedGoal = selectedGoals[index - 1];
                selectedGoals.RemoveAt(index - 1);
                Console.WriteLine($"\nЦель {removedGoal} удалена.");
            }
            else if (index != 0)
            {
                Console.WriteLine("\nНеверный номер цели.");
            }

            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void RunForwardChaining()
        {
            if (!systemInitialized)
            {
                ShowNotInitializedMessage();
                return;
            }

            if (selectedGoals.Count == 0)
            {
                Console.WriteLine("\nНе выбрано ни одной цели!");
                Console.WriteLine("Сначала выберите цели в меню 'Управление целями'.");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ПРЯМОЙ ВЫВОД                           ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            Console.WriteLine($"Запуск прямого вывода для {selectedGoals.Count} целей:\n");

            foreach (var goalId in selectedGoals)
            {
                Console.WriteLine($"  • {goalId}: {ps.Facts[goalId].Description}");
            }

            Console.WriteLine("\n" + new string('═', 80));
            Console.WriteLine("ВЫПОЛНЕНИЕ...\n");

            try
            {
                var derivedFacts = ps.ForwardChaining(selectedGoals);

                Console.WriteLine(new string('═', 80));
                Console.WriteLine("РЕЗУЛЬТАТЫ ПРЯМОГО ВЫВОДА");
                Console.WriteLine(new string('═', 80));

                Console.WriteLine("\nСтатус целей:");
                Console.WriteLine(new string('─', 80));

                foreach (var goalId in selectedGoals)
                {
                    bool isAchieved = derivedFacts.Contains(goalId);
                    string status = isAchieved ? "ДОСТИГНУТА" : "НЕ ДОСТИГНУТА";
                    Console.WriteLine($"  {status}: {goalId} - {ps.Facts[goalId].Description}");
                }

                Console.WriteLine(new string('─', 80));
                Console.WriteLine($"\nВсего выведено фактов: {derivedFacts.Count}");
                Console.WriteLine($"Из них новых: {derivedFacts.Count - 25}");

                Console.Write("\nПоказать трассировку выполнения? (д/н): ");
                if (Console.ReadLine().ToLower() == "д")
                {
                    Console.WriteLine("\n" + new string('═', 80));
                    Console.WriteLine("ТРАССИРОВКА ВЫПОЛНЕНИЯ");
                    Console.WriteLine(new string('═', 80));
                    ps.PrintExecutionTrace();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при прямом выводе: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void RunBackwardChaining()
        {
            if (!systemInitialized)
            {
                ShowNotInitializedMessage();
                return;
            }

            if (selectedGoals.Count == 0)
            {
                Console.WriteLine("\nНе выбрано ни одной цели!");
                Console.WriteLine("Сначала выберите цели в меню 'Управление целями'.");
                Console.WriteLine("Нажмите любую клавишу...");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ОБРАТНЫЙ ВЫВОД                          ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            Console.Write("Использовать только базовые факты? (д/н): ");
            bool useBasicFacts = Console.ReadLine().ToLower() == "д";

            foreach (var goalId in selectedGoals)
            {
                Console.Clear();
                PrintHeader();
                Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                    ОБРАТНЫЙ ВЫВОД                          ║");
                Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

                Console.WriteLine($"Цель: {goalId} - {ps.Facts[goalId].Description}");
                Console.WriteLine(new string('═', 80));
                Console.WriteLine("ВЫПОЛНЕНИЕ...\n");

                try
                {
                    var result = ps.BackwardChaining(goalId, useBasicFacts);

                    Console.WriteLine(new string('═', 80));
                    Console.WriteLine("ДЕРЕВО ДОКАЗАТЕЛЬСТВА");
                    Console.WriteLine(new string('═', 80) + "\n");

                    if (result.rootNode != null)
                    {
                        ps.PrintBackwardTree(result.rootNode);
                    }
                    else
                    {
                        Console.WriteLine("  Дерево доказательства не построено");
                    }

                    Console.WriteLine("\n" + new string('═', 80));
                    Console.WriteLine("РЕЗУЛЬТАТ");
                    Console.WriteLine(new string('═', 80));

                    string status = result.isProven ? "ЦЕЛЬ ДОКАЗАНА" : "ЦЕЛЬ НЕ ДОКАЗАНА";
                    Console.WriteLine($"  {status}: {goalId} - {ps.Facts[goalId].Description}");

                    Console.Write("\nПоказать объяснение? (д/н): ");
                    if (Console.ReadLine().ToLower() == "д")
                    {
                        Console.WriteLine("\n" + new string('═', 80));
                        Console.WriteLine("ОБЪЯСНЕНИЕ");
                        Console.WriteLine(new string('═', 80));
                        if (result.rootNode != null)
                        {
                            var explanation = ps.GetBackwardExplanation(result.rootNode);
                            foreach (var line in explanation)
                            {
                                Console.WriteLine(line);
                            }
                        }
                        else
                        {
                            Console.WriteLine("  Объяснение недоступно");
                        }
                    }

                    if (selectedGoals.IndexOf(goalId) < selectedGoals.Count - 1)
                    {
                        Console.WriteLine("\nНажмите любую клавишу для перехода к следующей цели...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nОшибка при обратном выводе: {ex.Message}");
                    Console.WriteLine("Нажмите любую клавишу...");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static void ShowAllRules()
        {
            if (!systemInitialized)
            {
                ShowNotInitializedMessage();
                return;
            }

            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ВСЕ ПРАВИЛА СИСТЕМЫ                     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            var allRules = ps.Rules.OrderBy(r => r.Id).ToList();
            int totalPages = (int)Math.Ceiling(allRules.Count / 10.0);
            int page = 0;

            while (true)
            {
                Console.Clear();
                PrintHeader();
                Console.WriteLine($"╔════════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║          ВСЕ ПРАВИЛА СИСТЕМЫ (стр. {page + 1}/{totalPages})          ║");
                Console.WriteLine($"╚════════════════════════════════════════════════════════════╝\n");

                int start = page * 10;
                int end = Math.Min(start + 10, allRules.Count);

                for (int i = start; i < end; i++)
                {
                    var rule = allRules[i];
                    Console.WriteLine($"  {i + 1,3}. {rule.Id}: {rule.Description}");
                    Console.WriteLine($"      ЕСЛИ {string.Join(" И ", rule.Premises)} ТО {rule.Conclusion}");
                    Console.WriteLine($"      Уверенность: {rule.Confidence:F2}\n");
                }

                Console.WriteLine(new string('─', 80));
                Console.WriteLine($"Всего правил: {allRules.Count}");
                Console.WriteLine($"На странице: {end - start} из {allRules.Count}");

                if (page > 0) Console.Write("  [P] Предыдущая страница  ");
                if (page < totalPages - 1) Console.Write("  [N] Следующая страница  ");
                Console.WriteLine("  [0] Назад");

                Console.Write("\nВыберите действие: ");
                string input = Console.ReadLine().Trim();

                if (input.ToUpper() == "P" && page > 0)
                {
                    page--;
                }
                else if (input.ToUpper() == "N" && page < totalPages - 1)
                {
                    page++;
                }
                else if (input == "0")
                {
                    return;
                }
                else if (int.TryParse(input, out int index) && index >= 1 && index <= allRules.Count)
                {
                    var rule = allRules[index - 1];
                    Console.WriteLine("\n" + new string('═', 80));
                    Console.WriteLine($"ПРАВИЛО {rule.Id}");
                    Console.WriteLine(new string('═', 80));
                    Console.WriteLine($"Описание: {rule.Description}");
                    Console.WriteLine($"Посылки: {string.Join(", ", rule.Premises.Select(p =>
                        ps.Facts.ContainsKey(p) ? $"{p} ({ps.Facts[p].Description})" : $"{p} (не найден)"))}");
                    Console.WriteLine($"Вывод: {rule.Conclusion} ({ps.Facts[rule.Conclusion].Description})");
                    Console.WriteLine($"Уверенность: {rule.Confidence:F2}");
                    Console.WriteLine(new string('═', 80));
                    Console.WriteLine("\nНажмите любую клавишу...");
                    Console.ReadKey();
                }
            }
        }

        static void ShowAllFacts()
        {
            if (!systemInitialized)
            {
                ShowNotInitializedMessage();
                return;
            }

            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    ВСЕ ФАКТЫ СИСТЕМЫ                       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            var groupedFacts = ps.Facts.Values
                .GroupBy(f => f.Level)
                .OrderBy(g => g.Key);

            foreach (var group in groupedFacts)
            {
                Console.WriteLine($"════════════════ УРОВЕНЬ {group.Key} ({group.Count()} фактов) ════════════════\n");

                foreach (var fact in group.OrderBy(f => f.Id))
                {
                    string derivedMark = fact.IsDerived ? "[выведено]" : "[исходный]";
                    Console.WriteLine($"  {fact.Id}: {fact.Description}");
                    Console.WriteLine($"      Тип: {derivedMark}, Уверенность: {fact.Confidence:F2}, Уровень: {fact.Level}\n");
                }
            }

            Console.WriteLine($"\nВсего фактов: {ps.Facts.Count}");
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void ShowKnownFacts()
        {
            if (!systemInitialized)
            {
                ShowNotInitializedMessage();
                return;
            }

            Console.Clear();
            PrintHeader();
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                 ИЗВЕСТНЫЕ ФАКТЫ                            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝\n");

            try
            {
                ps.PrintKnownFacts();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОшибка при отображении известных фактов: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }

        static void ShowNotInitializedMessage()
        {
            Console.WriteLine("\nСистема не инициализирована!");
            Console.WriteLine("Сначала загрузите данные через меню 'Загрузить данные'.");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}