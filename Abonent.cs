using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbonentApp
{
    public class Abonent
    {
        
        private string _phoneNumber;

        
        public void EnterPhoneNumber()
        {
            Console.Write("Введiть номер телефону (тiльки цифри): ");
            _phoneNumber = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(_phoneNumber) || !IsAllDigits(_phoneNumber))
            {
                Console.Write("Некоректний ввід. Введіть номер телефону ще раз (лише цифри): ");
                _phoneNumber = Console.ReadLine();
            }
        }

        
        public int CalculateDigitSum()
        {
            int sum = 0;
            foreach (char digit in _phoneNumber)
            {
                sum += digit - '0';
            }
            return sum;
        }

        
        private bool IsAllDigits(string input)
        {
            foreach (char c in input)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }
    }
}