//  Aqui implementamos as operações matemáticas.

using RestWithASPNET10.Services.Interfaces;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RestWithASPNET10.Services
{
    public class CalculatorService : ICalculatorServices
    {
        public decimal Sum(decimal firstNumber, decimal secondNumber)
        {
            return firstNumber + secondNumber;
        }

        // -----------------------------------------------------------

        public decimal Subtract(decimal firstNumber, decimal secondNumber)
        {
            return Math.Abs(firstNumber - secondNumber);
        }

        // -----------------------------------------------------------
        public decimal Division(decimal firstNumber, decimal secondNumber)
        {
            if (secondNumber == 0)
                throw new DivideByZeroException("Division by zero is not allowed");

            return (firstNumber / secondNumber);
        }

        // -----------------------------------------------------------
        public decimal Average(decimal firstNumber, decimal secondNumber)
        {
            return (firstNumber + secondNumber) / 2;
        }

        // -----------------------------------------------------------
        public decimal Multiply(decimal firstNumber, decimal secondNumber)
        {
            return (firstNumber * secondNumber);
        }

        // -----------------------------------------------------------
        public double SquareRoot(decimal number)
        {
            if (number < 0)
                throw new ArgumentException("Cannot calculate square root of a negative number.");

            return Math.Sqrt((double)number);
        }
    }
}