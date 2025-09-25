using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbonentApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Abonent abonent = new Abonent();

            abonent.EnterPhoneNumber();
            int digitSum = abonent.CalculateDigitSum();

            Console.WriteLine($"Сума цифр номера телефону: {digitSum}");

            Console.WriteLine("\nНатисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}
