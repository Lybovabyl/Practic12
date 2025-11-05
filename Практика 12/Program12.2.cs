using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр12._2
{
    class ProgramConifig
    {
        private const string Version = "9.0";
        private const string DeveloperName = "Любовь Рюмцева";
        public static void ShowInfo()
        {
            Console.WriteLine($"Версия программы: {Version}");
            Console.WriteLine($"Разработчик: {DeveloperName}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ProgramConifig.ShowInfo();
        }
    }
}
   
    

