using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace пр12._3
{
     class ObjectCounter 
    {
        private static int cont = 0; 
        public ObjectCounter() { cont++; }
        public static void ShowCount()
        {
            Console.WriteLine($"Количество созданных объектов {cont}");
        }
        }
        class Program
    { 
        static void Main(string[] args)
        {
            ObjectCounter objCounter = new ObjectCounter();
            ObjectCounter objCounter2 = new ObjectCounter();
            ObjectCounter objCounter3 = new ObjectCounter();
            ObjectCounter.ShowCount();
            Console.ReadLine();

        }
    }
}
