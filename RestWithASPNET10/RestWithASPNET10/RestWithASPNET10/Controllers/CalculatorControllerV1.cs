using Microsoft.AspNetCore.Mvc;
using RestWithASPNET10.Model;
using System.Diagnostics.Metrics;

namespace RestWithASPNET10.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MathController : ControllerBase
    {

        [HttpGet ("sum/{firstNumber}/{secondNumber}")]

        // Com IActionResult, tens mais flexibilidade para devolver diferentes respostas HTTP como decimal, BadRequest("Invalid")
        public IActionResult Sum(string firstNumber, string secondNumber)
        {
            if(IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {
                var sum = ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber);
                return Ok(sum);
            }
            return BadRequest("Invalid");
        }

        // -----------------------------------------------------------

        [HttpGet("subtract/{firstNumber}/{secondNumber}")]

        // Com IActionResult, tens mais flexibilidade para devolver diferentes respostas HTTP como decimal, BadRequest("Invalid")
        public IActionResult Subtract(string firstNumber, string secondNumber)
        {
            if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {
                // Math.Abs para retornar um valor sempre positivo
                var subtract = Math.Abs(ConvertToDecimal(firstNumber) - ConvertToDecimal(secondNumber));
                return Ok(subtract);
            }
            return BadRequest("Invalid");
        }

        // -----------------------------------------------------------

        [HttpGet("multiply/{firstNumber}/{secondNumber}")]

        // Com IActionResult, tens mais flexibilidade para devolver diferentes respostas HTTP como decimal, BadRequest("Invalid")
        public IActionResult Multiply(string firstNumber, string secondNumber)
        {
            if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {

                var subtract = ConvertToDecimal(firstNumber) * ConvertToDecimal(secondNumber);
                return Ok(subtract);
            }
            return BadRequest("Invalid");
        }

        // -----------------------------------------------------------

        [HttpGet("divide/{firstNumber}/{secondNumber}")]

        // Com IActionResult, tens mais flexibilidade para devolver diferentes respostas HTTP como decimal, BadRequest("Invalid")
        public IActionResult Divide(string firstNumber, string secondNumber)
        {
            if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {
                // Math.Abs para retornar um valor sempre positivo
                var subtract = ConvertToDecimal(firstNumber) / ConvertToDecimal(secondNumber);
                return Ok(subtract);
            }
            return BadRequest("Invalid");
        }

        // -----------------------------------------------------------

        [HttpGet("average/{firstNumber}/{secondNumber}")]
        public IActionResult Average(string firstNumber, string secondNumber)
        {
            if (IsNumeric(firstNumber) && IsNumeric(secondNumber))
            {
                var average = (ConvertToDecimal(firstNumber) + ConvertToDecimal(secondNumber)) / 2;
                return Ok(average);
            }

            return BadRequest("Invalid");
        }

        // -----------------------------------------------------------

        [HttpGet("squareRoot/{number}")]
        public IActionResult SquareRoot(string number)
        {
            if (IsNumeric(number))
            {
                var value = ConvertToDecimal(number);

                if (value < 0)
                {
                    return BadRequest("Cannot calculate square root of a negative number");
                }

                // retirar a raiz quadrada
                var squareRoot = Math.Sqrt((double)value);
                return Ok(squareRoot);
            }

            return BadRequest("Invalid");
        }

        // -----------------------------------------------------------

        private decimal ConvertToDecimal(string strNumber)
        {
            // TryParse tenta converter o texto para decimal, mas não lança uma exceção quando não consegue. Devolve um valor booleano
            //A palavra out permite que o método TryParse() coloque o resultado da conversão diretamente dentro da variável decimalValue.
            decimal decimalValue;
            if(decimal.TryParse(
                strNumber,
                System.Globalization.NumberStyles.Any,
                System.Globalization.NumberFormatInfo.InvariantInfo,
                out decimalValue)) {
                return decimalValue;
            }
            return 0;
        }

        private bool IsNumeric(string strNumber)
        {
            decimal decimalValue;
            bool isNumber = decimal.TryParse(
                strNumber, 
                System.Globalization.NumberStyles.Any,
                System.Globalization.NumberFormatInfo.InvariantInfo,
                out decimalValue);
                return isNumber;
        }

    }
}
