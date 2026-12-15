using System;
using System.Runtime.InteropServices;
using Microsoft.Data.SqlClient;

namespace VegFruitsApp
{
    class Program
    {
        // P/Invoke для принудительного переключения консоли на UTF-8
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetConsoleOutputCP(uint codePageID);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetConsoleCP(uint codePageID);

        // Строка подключения к LocalDB
        const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=VegetablesFruits;Integrated Security=True;TrustServerCertificate=True;";

        static SqlConnection connection;

        static void Main(string[] args)
        {
            // Переключаем консоль на UTF-8, чтобы русский текст
            // выводился корректно при любом способе запуска
            SetConsoleOutputCP(65001);
            SetConsoleCP(65001);
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Овощи и фрукты ===");
            Console.WriteLine("Задание 2: подключение/отключение от БД\n");

            ShowMainMenu();
        }

        // ============================================
        // Главное меню
        // ============================================
        static void ShowMainMenu()
        {
            while (true)
            {
                Console.WriteLine("\n========== МЕНЮ ==========");
                Console.WriteLine("1. Подключиться к БД");
                Console.WriteLine("2. Отключиться от БД");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ConnectToDb(); break;
                    case "2": DisconnectFromDb(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        // ============================================
        // Задание 2: подключение к БД
        // ============================================
        static void ConnectToDb()
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
            {
                Console.WriteLine("[i] Уже подключены к БД.");
                return;
            }

            try
            {
                connection = new SqlConnection(ConnectionString);
                connection.Open();
                Console.WriteLine("[OK] Подключение к базе данных 'Овощи и фрукты' выполнено успешно!");
                ShowDataMenu();
            }
            catch (Exception ex)
            {
                Console.WriteLine("[ОШИБКА] Не удалось подключиться к базе данных!");
                Console.WriteLine("Причина: " + ex.Message);
            }
        }

        // ============================================
        // Задание 2: отключение от БД
        // ============================================
        static void DisconnectFromDb()
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
                connection.Dispose();
                connection = null;
                Console.WriteLine("[OK] Отключение от базы данных выполнено успешно!");
            }
            else
            {
                Console.WriteLine("[i] Нет активного подключения.");
            }
        }

        // ============================================
        // Меню работы с данными (Задания 3 и 4)
        // ============================================
        static void ShowDataMenu()
        {
            while (true)
            {
                Console.WriteLine("\n========== ОПЕРАЦИИ С ДАННЫМИ ==========");
                Console.WriteLine("--- Задание 3 ---");
                Console.WriteLine("1. Показать всю информацию");
                Console.WriteLine("2. Показать все названия");
                Console.WriteLine("3. Показать все цвета");
                Console.WriteLine("4. Максимальная калорийность");
                Console.WriteLine("5. Минимальная калорийность");
                Console.WriteLine("6. Средняя калорийность");
                Console.WriteLine("--- Задание 4 ---");
                Console.WriteLine("7. Количество овощей");
                Console.WriteLine("8. Количество фруктов");
                Console.WriteLine("9. Количество по заданному цвету");
                Console.WriteLine("10. Количество каждого цвета");
                Console.WriteLine("11. Калорийность ниже указанной");
                Console.WriteLine("12. Калорийность выше указанной");
                Console.WriteLine("13. Калорийность в диапазоне");
                Console.WriteLine("14. Желтые или красные");
                Console.WriteLine("0. Вернуться в главное меню");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowAll(); break;
                    case "2": ShowNames(); break;
                    case "3": ShowColors(); break;
                    case "4": ShowMaxCalories(); break;
                    case "5": ShowMinCalories(); break;
                    case "6": ShowAvgCalories(); break;
                    case "7": CountByType("овощ"); break;
                    case "8": CountByType("фрукт"); break;
                    case "9": CountByColor(); break;
                    case "10": CountEachColor(); break;
                    case "11": BelowCalories(); break;
                    case "12": AboveCalories(); break;
                    case "13": RangeCalories(); break;
                    case "14": YellowOrRed(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        // ============================================
        // Вспомогательные методы
        // ============================================
        static SqlCommand CreateCommand(string query)
        {
            var cmd = new SqlCommand(query, connection);
            return cmd;
        }

        static void PrintResult(SqlDataReader reader, string[] columns)
        {
            // Заголовки
            foreach (var c in columns)
                Console.Write(c.PadRight(15));
            Console.WriteLine();
            Console.WriteLine(new string('-', columns.Length * 15));

            while (reader.Read())
            {
                for (int i = 0; i < columns.Length; i++)
                {
                    Console.Write(reader[i].ToString().PadRight(15));
                }
                Console.WriteLine();
            }
            reader.Close();
        }

        static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Введите число: ");
            }
            return value;
        }

        // ============================================
        // Задание 3: вывод информации
        // ============================================
        static void ShowAll()
        {
            string query = "SELECT Id, Name, Type, Color, Calories FROM Products";
            using (var cmd = CreateCommand(query))
            using (var reader = cmd.ExecuteReader())
            {
                PrintResult(reader, new[] { "Id", "Название", "Тип", "Цвет", "Ккал" });
            }
        }

        static void ShowNames()
        {
            string query = "SELECT Name FROM Products";
            using (var cmd = CreateCommand(query))
            using (var reader = cmd.ExecuteReader())
            {
                Console.WriteLine("Все названия:");
                Console.WriteLine(new string('-', 15));
                while (reader.Read())
                    Console.WriteLine(reader[0]);
            }
        }

        static void ShowColors()
        {
            string query = "SELECT DISTINCT Color FROM Products";
            using (var cmd = CreateCommand(query))
            using (var reader = cmd.ExecuteReader())
            {
                Console.WriteLine("Все цвета:");
                Console.WriteLine(new string('-', 15));
                while (reader.Read())
                    Console.WriteLine(reader[0]);
            }
        }

        static void ShowMaxCalories()
        {
            string query = "SELECT MAX(Calories) FROM Products";
            using (var cmd = CreateCommand(query))
            {
                object result = cmd.ExecuteScalar();
                Console.WriteLine("Максимальная калорийность: " + result + " ккал");
            }
        }

        static void ShowMinCalories()
        {
            string query = "SELECT MIN(Calories) FROM Products";
            using (var cmd = CreateCommand(query))
            {
                object result = cmd.ExecuteScalar();
                Console.WriteLine("Минимальная калорийность: " + result + " ккал");
            }
        }

        static void ShowAvgCalories()
        {
            string query = "SELECT AVG(Calories) FROM Products";
            using (var cmd = CreateCommand(query))
            {
                object result = cmd.ExecuteScalar();
                Console.WriteLine("Средняя калорийность: " + result + " ккал");
            }
        }

        // ============================================
        // Задание 4: агрегаты и фильтры
        // ============================================
        static void CountByType(string type)
        {
            string query = "SELECT COUNT(*) FROM Products WHERE Type = @type";
            using (var cmd = CreateCommand(query))
            {
                cmd.Parameters.AddWithValue("@type", type);
                object result = cmd.ExecuteScalar();
                Console.WriteLine($"Количество {type}ов: {result}");
            }
        }

        static void CountByColor()
        {
            string color = ReadString("Введите цвет: ");
            string query = "SELECT COUNT(*) FROM Products WHERE Color = @color";
            using (var cmd = CreateCommand(query))
            {
                cmd.Parameters.AddWithValue("@color", color);
                object result = cmd.ExecuteScalar();
                Console.WriteLine($"Количество овощей и фруктов цвета '{color}': {result}");
            }
        }

        static void CountEachColor()
        {
            string query = "SELECT Color, COUNT(*) AS Cnt FROM Products GROUP BY Color ORDER BY Color";
            using (var cmd = CreateCommand(query))
            using (var reader = cmd.ExecuteReader())
            {
                Console.WriteLine("Количество по каждому цвету:");
                Console.WriteLine(new string('-', 25));
                while (reader.Read())
                    Console.WriteLine($"  {reader[0],-12} : {reader[1]}");
            }
        }

        static void BelowCalories()
        {
            int limit = ReadInt("Калорийность ниже (ккал): ");
            string query = "SELECT Name, Type, Calories FROM Products WHERE Calories < @limit ORDER BY Calories";
            using (var cmd = CreateCommand(query))
            {
                cmd.Parameters.AddWithValue("@limit", limit);
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"\nПродукты с калорийностью ниже {limit} ккал:");
                    Console.WriteLine(new string('-', 30));
                    while (reader.Read())
                        Console.WriteLine($"  {reader[0],-12} ({reader[1]}) - {reader[2]} ккал");
                }
            }
        }

        static void AboveCalories()
        {
            int limit = ReadInt("Калорийность выше (ккал): ");
            string query = "SELECT Name, Type, Calories FROM Products WHERE Calories > @limit ORDER BY Calories";
            using (var cmd = CreateCommand(query))
            {
                cmd.Parameters.AddWithValue("@limit", limit);
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"\nПродукты с калорийностью выше {limit} ккал:");
                    Console.WriteLine(new string('-', 30));
                    while (reader.Read())
                        Console.WriteLine($"  {reader[0],-12} ({reader[1]}) - {reader[2]} ккал");
                }
            }
        }

        static void RangeCalories()
        {
            int min = ReadInt("От (ккал): ");
            int max = ReadInt("До (ккал): ");
            string query = "SELECT Name, Type, Calories FROM Products WHERE Calories BETWEEN @min AND @max ORDER BY Calories";
            using (var cmd = CreateCommand(query))
            {
                cmd.Parameters.AddWithValue("@min", min);
                cmd.Parameters.AddWithValue("@max", max);
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine($"\nПродукты с калорийностью от {min} до {max} ккал:");
                    Console.WriteLine(new string('-', 30));
                    while (reader.Read())
                        Console.WriteLine($"  {reader[0],-12} ({reader[1]}) - {reader[2]} ккал");
                }
            }
        }

        static void YellowOrRed()
        {
            string query = "SELECT Name, Type, Color, Calories FROM Products WHERE Color = N'желтый' OR Color = N'красный' ORDER BY Color, Name";
            using (var cmd = CreateCommand(query))
            using (var reader = cmd.ExecuteReader())
            {
                Console.WriteLine("\nПродукты желтого или красного цвета:");
                PrintResult(reader, new[] { "Название", "Тип", "Цвет", "Ккал" });
            }
        }

        static string ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }
    }
}
