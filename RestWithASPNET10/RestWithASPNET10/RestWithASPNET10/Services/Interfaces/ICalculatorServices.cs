//  Esta é a interface. Ela define quais operações o serviço deve implementar.

namespace RestWithASPNET10.Services.Interfaces
{
    public interface ICalculatorServices
    {
        decimal Sum(decimal firstNumber, decimal secondNumber);

        decimal Subtract(decimal firstNumber, decimal secondNumber);

        decimal Division(decimal firstNumber, decimal secondNumber);

        decimal Multiply(decimal firstNumber, decimal secondNumber);

        decimal Average(decimal firstNumber, decimal secondNumber);

        double SquareRoot(decimal number);
    }
}
