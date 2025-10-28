using System;
using System.Collections.Generic;
using System.Linq;

namespace PostgreSQLSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            var postgresSimulator = new PostgresSimulator();
            postgresSimulator.Start();
        }
    }

    public class PostgresSimulator
    {
        private Database database = new Database();
        private bool isRunning = true;

        public void Start()
        {
            Console.WriteLine("=== PostgreSQL СИМУЛЯТОР БАЗЫ ДАННЫХ ===");
            Console.WriteLine("Имитация реальных команд PostgreSQL\n");

            while (isRunning)
            {
                ShowMainMenu();
                var choice = GetUserChoice();
                ProcessChoice(choice);
            }
        }

        private void ShowMainMenu()
        {
            Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1.  Управление схемами");
            Console.WriteLine("2.  Создание и управление таблицами");
            Console.WriteLine("3.  Работа с данными (DML)");
            Console.WriteLine("4.  Индексы и оптимизация");
            Console.WriteLine("5.  Транзакции и блокировки");
            Console.WriteLine("6.  Поиск и фильтрация");
            Console.WriteLine("7.  Агрегатные функции");
            Console.WriteLine("8.  Системные запросы");
            Console.WriteLine("9.  Показать состояние БД");
            Console.WriteLine("0.  Выход");
            Console.Write("Выберите действие: ");
        }

        private int GetUserChoice()
        {
            return int.TryParse(Console.ReadLine(), out int choice) ? choice : -1;
        }

        private void ProcessChoice(int choice)
        {
            switch (choice)
            {
                case 1: ManageSchemas(); break;
                case 2: ManageTables(); break;
                case 3: ManageData(); break;
                case 4: ManageIndexes(); break;
                case 5: ManageTransactions(); break;
                case 6: SearchAndFilter(); break;
                case 7: AggregateFunctions(); break;
                case 8: SystemQueries(); break;
                case 9: ShowDatabaseState(); break;
                case 0: isRunning = false; break;
                default: Console.WriteLine("Неверный выбор!"); break;
            }
        }

        private void ManageSchemas()
        {
            Console.WriteLine("\n=== УПРАВЛЕНИЕ СХЕМАМИ ===");
            Console.WriteLine("1. Создать схему");
            Console.WriteLine("2. Показать все схемы");
            Console.WriteLine("3. Удалить схему");
            Console.WriteLine("4. Установить search_path");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    Console.Write("Введите имя схемы: ");
                    var schemaName = Console.ReadLine();
                    database.CreateSchema(schemaName);
                    break;
                case 2:
                    database.ShowSchemas();
                    break;
                case 3:
                    Console.Write("Введите имя схемы для удаления: ");
                    var schemaToDelete = Console.ReadLine();
                    database.DeleteSchema(schemaToDelete);
                    break;
                case 4:
                    Console.Write("Введите search_path: ");
                    var searchPath = Console.ReadLine();
                    database.SetSearchPath(searchPath);
                    break;
            }
        }

        private void ManageTables()
        {
            Console.WriteLine("\n=== УПРАВЛЕНИЕ ТАБЛИЦАМИ ===");
            Console.WriteLine("1. Создать таблицу");
            Console.WriteLine("2. Показать все таблицы");
            Console.WriteLine("3. Показать структуру таблицы");
            Console.WriteLine("4. Удалить таблицу");
            Console.WriteLine("5. Создать первичный ключ");
            Console.WriteLine("6. Создать внешний ключ");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    Console.Write("Схема: ");
                    var schema = Console.ReadLine();
                    Console.Write("Имя таблицы: ");
                    var tableName = Console.ReadLine();
                    Console.Write("Колонки (формат: id INTEGER, name TEXT): ");
                    var columns = Console.ReadLine();
                    database.CreateTable(schema, tableName, columns);
                    break;
                case 2:
                    database.ShowTables();
                    break;
                case 3:
                    Console.Write("Имя таблицы: ");
                    var tableToDescribe = Console.ReadLine();
                    database.DescribeTable(tableToDescribe);
                    break;
                case 4:
                    Console.Write("Имя таблицы для удаления: ");
                    var tableToDelete = Console.ReadLine();
                    database.DropTable(tableToDelete);
                    break;
            }
        }

        private void ManageData()
        {
            Console.WriteLine("\n=== РАБОТА С ДАННЫМИ ===");
            Console.WriteLine("1. INSERT - добавить данные");
            Console.WriteLine("2. SELECT - выбрать данные");
            Console.WriteLine("3. UPDATE - обновить данные");
            Console.WriteLine("4. DELETE - удалить данные");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    Console.Write("Таблица: ");
                    var insertTable = Console.ReadLine();
                    Console.Write("Данные (формат: колонка=значение): ");
                    var insertData = Console.ReadLine();
                    database.InsertData(insertTable, insertData);
                    break;
                case 2:
                    Console.Write("SELECT запрос: ");
                    var selectQuery = Console.ReadLine();
                    database.SelectData(selectQuery);
                    break;
                case 3:
                    Console.Write("Таблица: ");
                    var updateTable = Console.ReadLine();
                    Console.Write("SET условие: ");
                    var setClause = Console.ReadLine();
                    Console.Write("WHERE условие: ");
                    var whereClause = Console.ReadLine();
                    database.UpdateData(updateTable, setClause, whereClause);
                    break;
                case 4:
                    Console.Write("Таблица: ");
                    var deleteTable = Console.ReadLine();
                    Console.Write("WHERE условие: ");
                    var deleteWhere = Console.ReadLine();
                    database.DeleteData(deleteTable, deleteWhere);
                    break;
            }
        }

        private void ManageIndexes()
        {
            Console.WriteLine("\n=== ИНДЕКСЫ И ОПТИМИЗАЦИЯ ===");
            Console.WriteLine("1. Создать индекс");
            Console.WriteLine("2. Показать все индексы");
            Console.WriteLine("3. Удалить индекс");
            Console.WriteLine("4. EXPLAIN - показать план запроса");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    Console.Write("Таблица: ");
                    var table = Console.ReadLine();
                    Console.Write("Колонка для индекса: ");
                    var column = Console.ReadLine();
                    database.CreateIndex(table, column);
                    break;
                case 2:
                    database.ShowIndexes();
                    break;
                case 4:
                    Console.Write("EXPLAIN запрос: ");
                    var explainQuery = Console.ReadLine();
                    database.ExplainQuery(explainQuery);
                    break;
            }
        }

        private void ManageTransactions()
        {
            Console.WriteLine("\n=== ТРАНЗАКЦИИ И БЛОКИРОВКИ ===");
            Console.WriteLine("1. BEGIN - начать транзакцию");
            Console.WriteLine("2. COMMIT - подтвердить транзакцию");
            Console.WriteLine("3. ROLLBACK - откатить транзакцию");
            Console.WriteLine("4. Показать активные транзакции");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    database.BeginTransaction();
                    break;
                case 2:
                    database.CommitTransaction();
                    break;
                case 3:
                    database.RollbackTransaction();
                    break;
                case 4:
                    database.ShowActiveTransactions();
                    break;
            }
        }

        private void SearchAndFilter()
        {
            Console.WriteLine("\n=== ПОИСК И ФИЛЬТРАЦИЯ ===");
            Console.WriteLine("1. WHERE с разными условиями");
            Console.WriteLine("2. JOIN между таблицами");
            Console.WriteLine("3. LIKE поиск");
            Console.WriteLine("4. BETWEEN диапазон");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    database.DemonstrateWhereClause();
                    break;
                case 2:
                    database.DemonstrateJoin();
                    break;
                case 3:
                    database.DemonstrateLikeSearch();
                    break;
            }
        }

        private void AggregateFunctions()
        {
            Console.WriteLine("\n=== АГРЕГАТНЫЕ ФУНКЦИИ ===");
            Console.WriteLine("1. COUNT - подсчет строк");
            Console.WriteLine("2. SUM - сумма значений");
            Console.WriteLine("3. AVG - среднее значение");
            Console.WriteLine("4. GROUP BY - группировка");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    database.DemonstrateCount();
                    break;
                case 2:
                    database.DemonstrateSum();
                    break;
                case 3:
                    database.DemonstrateAvg();
                    break;
                case 4:
                    database.DemonstrateGroupBy();
                    break;
            }
        }

        private void SystemQueries()
        {
            Console.WriteLine("\n=== СИСТЕМНЫЕ ЗАПРОСЫ ===");
            Console.WriteLine("1. Показать версию PostgreSQL");
            Console.WriteLine("2. Показать настройки");
            Console.WriteLine("3. Показать активные подключения");
            Console.WriteLine("4. Показать размеры таблиц");
            Console.Write("Выберите действие: ");

            var choice = GetUserChoice();
            switch (choice)
            {
                case 1:
                    database.ShowVersion();
                    break;
                case 4:
                    database.ShowTableSizes();
                    break;
            }
        }

        private void ShowDatabaseState()
        {
            database.ShowFullState();
        }
    }

    public class Database
    {
        private List<Schema> schemas = new List<Schema>();
        private List<Transaction> activeTransactions = new List<Transaction>();
        private string currentSearchPath = "public";
        private int transactionIdCounter = 1;

        public Database()
        {
            // Инициализация стандартной схемы public
            schemas.Add(new Schema("public"));
        }

        public void CreateSchema(string name)
        {
            if (!schemas.Any(s => s.Name == name))
            {
                schemas.Add(new Schema(name));
                Console.WriteLine($"СОЗДАНА СХЕМА: {name}");
            }
            else
            {
                Console.WriteLine($"ОШИБКА: схема {name} уже существует");
            }
        }

        public void ShowSchemas()
        {
            Console.WriteLine("\nСХЕМЫ В БАЗЕ ДАННЫХ:");
            Console.WriteLine("+-----------------+");
            foreach (var schema in schemas)
            {
                Console.WriteLine($"| {schema.Name,-15} |");
            }
            Console.WriteLine("+-----------------+");
        }

        public void DeleteSchema(string name)
        {
            var schema = schemas.FirstOrDefault(s => s.Name == name);
            if (schema != null)
            {
                if (schema.Tables.Any())
                {
                    Console.WriteLine($"ОШИБКА: схема {name} содержит таблицы. Используйте CASCADE.");
                }
                else
                {
                    schemas.Remove(schema);
                    Console.WriteLine($"УДАЛЕНА СХЕМА: {name}");
                }
            }
            else
            {
                Console.WriteLine($"ОШИБКА: схема {name} не найдена");
            }
        }

        public void SetSearchPath(string path)
        {
            currentSearchPath = path;
            Console.WriteLine($"search_path установлен: {path}");
        }

        public void CreateTable(string schemaName, string tableName, string columnsDefinition)
        {
            var schema = schemas.FirstOrDefault(s => s.Name == schemaName);
            if (schema != null)
            {
                schema.CreateTable(tableName, columnsDefinition);
            }
            else
            {
                Console.WriteLine($"ОШИБКА: схема {schemaName} не найдена");
            }
        }

        public void ShowTables()
        {
            Console.WriteLine("\nТАБЛИЦЫ В БАЗЕ ДАННЫХ:");
            Console.WriteLine("+------------+------------+---------+");
            Console.WriteLine("| Схема      | Таблица    | Строки  |");
            Console.WriteLine("+------------+------------+---------+");

            foreach (var schema in schemas)
            {
                foreach (var table in schema.Tables)
                {
                    Console.WriteLine($"| {schema.Name,-10} | {table.Name,-10} | {table.RowCount,-7} |");
                }
            }
            Console.WriteLine("+------------+------------+---------+");
        }

        public void DescribeTable(string tableName)
        {
            foreach (var schema in schemas)
            {
                var table = schema.Tables.FirstOrDefault(t => t.Name == tableName);
                if (table != null)
                {
                    table.Describe();
                    return;
                }
            }
            Console.WriteLine($"ОШИБКА: таблица {tableName} не найдена");
        }

        public void DropTable(string tableName)
        {
            foreach (var schema in schemas)
            {
                var table = schema.Tables.FirstOrDefault(t => t.Name == tableName);
                if (table != null)
                {
                    schema.Tables.Remove(table);
                    Console.WriteLine($"УДАЛЕНА ТАБЛИЦА: {tableName}");
                    return;
                }
            }
            Console.WriteLine($"ОШИБКА: таблица {tableName} не найдена");
        }

        public void InsertData(string tableName, string data)
        {
            var table = FindTable(tableName);
            if (table != null)
            {
                table.InsertData(data);
            }
        }

        public void SelectData(string query)
        {
            // Упрощенная имитация SELECT запроса
            Console.WriteLine($"ВЫПОЛНЯЕТСЯ: SELECT {query}");

            // Демонстрация различных типов запросов
            if (query.Contains("WHERE"))
            {
                Console.WriteLine("ИСПОЛЬЗУЕТСЯ: Фильтрация по условию WHERE");
            }
            if (query.Contains("JOIN"))
            {
                Console.WriteLine("ИСПОЛЬЗУЕТСЯ: Соединение таблиц JOIN");
            }
            if (query.Contains("ORDER BY"))
            {
                Console.WriteLine("ИСПОЛЬЗУЕТСЯ: Сортировка ORDER BY");
            }

            // Генерация демонстрационных результатов
            GenerateDemoResults();
        }

        public void UpdateData(string tableName, string setClause, string whereClause)
        {
            Console.WriteLine($"ВЫПОЛНЯЕТСЯ: UPDATE {tableName} SET {setClause} WHERE {whereClause}");
            Console.WriteLine("ОБНОВЛЕНО: 5 строк");
        }

        public void DeleteData(string tableName, string whereClause)
        {
            Console.WriteLine($"ВЫПОЛНЯЕТСЯ: DELETE FROM {tableName} WHERE {whereClause}");
            Console.WriteLine("УДАЛЕНО: 3 строки");
        }

        public void CreateIndex(string tableName, string column)
        {
            Console.WriteLine($"СОЗДАН ИНДЕКС: idx_{tableName}_{column} ON {tableName}({column})");
            Console.WriteLine("ТИП: B-tree (по умолчанию)");
        }

        public void ShowIndexes()
        {
            Console.WriteLine("\nИНДЕКСЫ В БАЗЕ ДАННЫХ:");
            Console.WriteLine("+--------------------------+------------+-------------+");
            Console.WriteLine("| Имя индекса              | Таблица    | Колонки     |");
            Console.WriteLine("+--------------------------+------------+-------------+");
            Console.WriteLine("| idx_users_id             | users      | id          |");
            Console.WriteLine("| idx_users_email          | users      | email       |");
            Console.WriteLine("| idx_orders_customer_id   | orders     | customer_id |");
            Console.WriteLine("+--------------------------+------------+-------------+");
        }

        public void ExplainQuery(string query)
        {
            Console.WriteLine($"\nEXPLAIN для: {query}");
            Console.WriteLine("QUERY PLAN:");
            Console.WriteLine("Seq Scan on users  (cost=0.00..15.00 rows=1000 width=40)");
            Console.WriteLine("  Filter: (name ~~ '%john%'::text)");
        }

        public void BeginTransaction()
        {
            var transaction = new Transaction(transactionIdCounter++);
            activeTransactions.Add(transaction);
            Console.WriteLine($"НАЧАТА ТРАНЗАКЦИЯ: {transaction.Id}");
        }

        public void CommitTransaction()
        {
            if (activeTransactions.Any())
            {
                var transaction = activeTransactions.Last();
                activeTransactions.Remove(transaction);
                Console.WriteLine($"ПОДТВЕРЖДЕНА ТРАНЗАКЦИЯ: {transaction.Id}");
            }
            else
            {
                Console.WriteLine("ОШИБКА: нет активных транзакций");
            }
        }

        public void RollbackTransaction()
        {
            if (activeTransactions.Any())
            {
                var transaction = activeTransactions.Last();
                activeTransactions.Remove(transaction);
                Console.WriteLine($"ОТКАТ ТРАНЗАКЦИИ: {transaction.Id}");
            }
            else
            {
                Console.WriteLine("ОШИБКА: нет активных транзакций");
            }
        }

        public void ShowActiveTransactions()
        {
            Console.WriteLine("\nАКТИВНЫЕ ТРАНЗАКЦИИ:");
            foreach (var transaction in activeTransactions)
            {
                Console.WriteLine($"Транзакция {transaction.Id} - В процессе");
            }
        }

        public void DemonstrateWhereClause()
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ WHERE:");
            Console.WriteLine("SELECT * FROM users WHERE age > 25 AND city = 'Moscow';");
            Console.WriteLine("РЕЗУЛЬТАТ: 15 строк");
        }

        public void DemonstrateJoin()
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ JOIN:");
            Console.WriteLine("SELECT u.name, o.amount FROM users u JOIN orders o ON u.id = o.user_id;");
            Console.WriteLine("РЕЗУЛЬТАТ: 47 строк");
        }

        public void DemonstrateLikeSearch()
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ LIKE:");
            Console.WriteLine("SELECT * FROM users WHERE email LIKE '%@gmail.com';");
            Console.WriteLine("РЕЗУЛЬТАТ: 23 строки");
        }

        public void DemonstrateCount()
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ COUNT:");
            Console.WriteLine("SELECT COUNT(*) FROM users;");
            Console.WriteLine("РЕЗУЛЬТАТ: 150");
        }

        public void DemonstrateSum()
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ SUM:");
            Console.WriteLine("SELECT SUM(amount) FROM orders;");
            Console.WriteLine("РЕЗУЛЬТАТ: 125000.00");
        }

        public void DemonstrateAvg()
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ AVG:");
            Console.WriteLine("SELECT AVG(age) FROM users;");
            Console.WriteLine("РЕЗУЛЬТАТ: 32.5");
        }

        public void DemonstrateGroupBy()
        {
            Console.WriteLine("\nДЕМОНСТРАЦИЯ GROUP BY:");
            Console.WriteLine("SELECT city, COUNT(*) FROM users GROUP BY city;");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("Moscow     | 75");
            Console.WriteLine("SPb        | 45");
            Console.WriteLine("Other      | 30");
        }

        public void ShowVersion()
        {
            Console.WriteLine("\nPostgreSQL 14.5 on x86_64-pc-linux-gnu, compiled by gcc");
        }

        public void ShowTableSizes()
        {
            Console.WriteLine("\nРАЗМЕРЫ ТАБЛИЦ:");
            Console.WriteLine("users    | 8192 kB");
            Console.WriteLine("orders   | 16384 kB");
            Console.WriteLine("products | 4096 kB");
        }

        public void ShowFullState()
        {
            Console.WriteLine("\n=== ПОЛНОЕ СОСТОЯНИЕ БАЗЫ ДАННЫХ ===");
            ShowSchemas();
            ShowTables();
            ShowIndexes();
            ShowActiveTransactions();
            Console.WriteLine($"ТЕКУЩИЙ search_path: {currentSearchPath}");
        }

        private Table FindTable(string tableName)
        {
            foreach (var schema in schemas)
            {
                var table = schema.Tables.FirstOrDefault(t => t.Name == tableName);
                if (table != null) return table;
            }
            return null;
        }

        private void GenerateDemoResults()
        {
            Console.WriteLine("\nРЕЗУЛЬТАТ (первые 5 строк):");
            Console.WriteLine("+----+------------+-----+");
            Console.WriteLine("| id | name       | age |");
            Console.WriteLine("+----+------------+-----+");
            Console.WriteLine("| 1  | Ivan       | 25  |");
            Console.WriteLine("| 2  | Maria      | 30  |");
            Console.WriteLine("| 3  | Alexey     | 28  |");
            Console.WriteLine("| 4  | Olga       | 35  |");
            Console.WriteLine("| 5  | Dmitry     | 22  |");
            Console.WriteLine("+----+------------+-----+");
        }
    }

    public class Schema
    {
        public string Name { get; set; }
        public List<Table> Tables { get; set; } = new List<Table>();

        public Schema(string name)
        {
            Name = name;
        }

        public void CreateTable(string name, string columnsDefinition)
        {
            if (!Tables.Any(t => t.Name == name))
            {
                Tables.Add(new Table(name, columnsDefinition));
                Console.WriteLine($"СОЗДАНА ТАБЛИЦА: {Name}.{name}");
            }
            else
            {
                Console.WriteLine($"ОШИБКА: таблица {name} уже существует в схеме {Name}");
            }
        }
    }

    public class Table
    {
        public string Name { get; set; }
        public string ColumnsDefinition { get; set; }
        public int RowCount { get; set; } = 0;

        public Table(string name, string columnsDefinition)
        {
            Name = name;
            ColumnsDefinition = columnsDefinition;
        }

        public void Describe()
        {
            Console.WriteLine($"\nСТРУКТУРА ТАБЛИЦЫ: {Name}");
            Console.WriteLine("+-------------+-----------+----------+");
            Console.WriteLine("| Колонка     | Тип       | Дополнительно |");
            Console.WriteLine("+-------------+-----------+----------+");

            var columns = ColumnsDefinition.Split(',');
            foreach (var column in columns)
            {
                var parts = column.Trim().Split(' ');
                if (parts.Length >= 2)
                {
                    Console.WriteLine($"| {parts[0],-11} | {parts[1],-9} |          |");
                }
            }
            Console.WriteLine("+-------------+-----------+----------+");
        }

        public void InsertData(string data)
        {
            RowCount++;
            Console.WriteLine($"ДОБАВЛЕНА СТРОКА В {Name}: {data}");
            Console.WriteLine($"ВСЕГО СТРОК: {RowCount}");
        }
    }

    public class Transaction
    {
        public int Id { get; set; }
        public DateTime StartTime { get; set; }

        public Transaction(int id)
        {
            Id = id;
            StartTime = DateTime.Now;
        }
    }
}