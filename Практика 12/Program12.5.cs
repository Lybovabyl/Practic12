using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр12._5
{
    class Settings
    {
        private static readonly string configPath;
        static Settings()
        {
            configPath = "https://www.kinopoisk.ru/?utm_referrer=organic.kinopoisk.ru";
        }
        public static void ShowPath()
        {
            Console.WriteLine($"Путь к файлу конфигурации: {configPath}");
        }
        class Program
        {
            static void Main(string[] args)
            {
                Settings.ShowPath();
                Console.ReadLine();
            }
        }
    }
}


