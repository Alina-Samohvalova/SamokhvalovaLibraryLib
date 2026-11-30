using System;
using System.Collections.Generic;

namespace LibraryLib1
{
    public class LibraryFunctions
    {
        // Данные о библиотеке (из ТЗ)
        private string libraryName = "Городская библиотека г. Чита";
        private string chiefLibrarian = "Иванова Мария Петровна";

        // Список сотрудников (из ТЗ)
        private List<string> staff = new List<string>
        {
            "Петров П.С.",
            "Сидорова А.В.",
            "Козлов И.Д.",
            "Иванова М.П."
        };

        // 1. Возвращает ФИО главного библиотекаря
        public string GetChiefLibrarian()
        {
            return chiefLibrarian;
        }

        // 2. Возвращает название библиотеки
        public string GetLibraryName()
        {
            return libraryName;
        }

        // 3. Изменяет ФИО главного библиотекаря, только если он есть в списке
        public void SetChiefLibrarian(string fullname)
        {
            if (staff.Contains(fullname))
            {
                chiefLibrarian = fullname;
                Console.WriteLine($"Главный библиотекарь изменен на: {fullname}");
            }
            else
            {
                Console.WriteLine($"Ошибка: Сотрудника '{fullname}' нет в списке!");
            }
        }

        // 4. Формирует код книги вида CAT_number
        public string GenerateBookCode(string category, int number)
        {
            // Генерируем случайный номер (для примера от 100 до 999)
            Random rnd = new Random();
            int randomNum = rnd.Next(100, 1000);

            // Формат: CAT_123
            return $"{category}_{randomNum}";
        }

        // 5. Возвращает список сотрудников
        public List<string> GetStaff()
        {
            return staff;
        }

        // 6. Добавляет нового сотрудника
        public void AddStaff(string newStaff)
        {
            staff.Add(newStaff);
            Console.WriteLine($"Сотрудник '{newStaff}' успешно добавлен.");
        }
    }
}