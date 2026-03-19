using System;
using System.Collections.Generic;
using System.Text;

namespace zad5_3
{
    public class Car
    {
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        // Пустой конструктор
        public Car()
        {
        }

        public string GetInfo()
        {
            return $"Марка: {brand}, Модель: {model}, Год: {year}";
        }
    }
}
