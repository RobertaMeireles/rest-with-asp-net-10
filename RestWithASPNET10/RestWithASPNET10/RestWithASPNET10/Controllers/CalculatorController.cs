using Microsoft.AspNetCore.Mvc;
using MyCalculator.Services;
using RestWithASPNET10.Helpers;
using RestWithASPNET10.Services.Interfaces;
using System.Runtime.Intrinsics.X86;


namespace RestWithASPNET10.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {

        // Injeção de independência.
        // O ASP.NET Core percebe que precisas de um objeto que implemente ICalculatorService e fornece-o automaticamente.
        // Não precisas de escrever new CalculatorService() dentro de cada método Exemplo:  _calculatorService = new CalculatorService();
        // Precisa indicar no Program.cs que quandpo utilizar ICalculatorService o serviço utilizado é CalculatorService: builder.Services.AddScoped<ICalculatorService, CalculatorService>();
        // Desvantagens de não utilizar a Injeção de independência:
            // O Controller fica responsável por criar o Service.
            // Fica fortemente dependente de uma implementação específica.
            // Se quiseres trocar o Service, tens de alterar o Controller.
            // Torna os testes mais difíceis.
        private readonly ICalculatorService _calculatorService;

        public CalculatorController(ICalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
        }

        // -----------------------------------------------------------

        [HttpGet("sum/{firstNumber}/{secondNumber}")]
        public IActionResult Sum(string firstNumber, string secondNumber)
        {
            // Quando é um método static como o Helpers (IsNumeric e ConvertToDecimal) não precisa instanciar. Está disponível  em todo o código a qualquer hora. 
            if (!NumberHelper.IsNumeric(firstNumber) ||
                !NumberHelper.IsNumeric(secondNumber))
                return BadRequest("Invalid numbers");

            var result = _calculatorService.Sum(
                NumberHelper.ConvertToDecimal(firstNumber),
                NumberHelper.ConvertToDecimal(secondNumber));

            return Ok(result);
        }


        // -----------------------------------------------------------

        [HttpGet("subtract/{firstNumber}/{secondNumber}")]
        public IActionResult Subtract(string firstNumber, string secondNumber)
        {
            if (!NumberHelper.IsNumeric(firstNumber) ||
                !NumberHelper.IsNumeric(secondNumber))
                return BadRequest("Invalid numbers");

            var result = _calculatorService.Subtract(
                NumberHelper.ConvertToDecimal(firstNumber),
                NumberHelper.ConvertToDecimal(secondNumber));

            return Ok(result);
        }


        // -----------------------------------------------------------

        [HttpGet("division/{firstNumber}/{secondNumber}")]
        public IActionResult Division(string firstNumber, string secondNumber)
        {
            if (!NumberHelper.IsNumeric(firstNumber) ||
                !NumberHelper.IsNumeric(secondNumber))
                return BadRequest("Invalid numbers");

            var result = _calculatorService.Division(
                NumberHelper.ConvertToDecimal(firstNumber),
                NumberHelper.ConvertToDecimal(secondNumber));

            return Ok(result);
        }

        // -----------------------------------------------------------

        [HttpGet("multiply/{firstNumber}/{secondNumber}")]
        public IActionResult Multiply(string firstNumber, string secondNumber)
        {
            if (!NumberHelper.IsNumeric(firstNumber) ||
                !NumberHelper.IsNumeric(secondNumber))
                return BadRequest("Invalid numbers");

            var result = _calculatorService.Multiply(
                NumberHelper.ConvertToDecimal(firstNumber),
                NumberHelper.ConvertToDecimal(secondNumber));

            return Ok(result);
        }

        // -----------------------------------------------------------

        [HttpGet("average/{firstNumber}/{secondNumber}")]
        public IActionResult Average(string firstNumber, string secondNumber)
        {
            if (!NumberHelper.IsNumeric(firstNumber) ||
                !NumberHelper.IsNumeric(secondNumber))
                return BadRequest("Invalid numbers");

            var result = _calculatorService.Average(
                NumberHelper.ConvertToDecimal(firstNumber),
                NumberHelper.ConvertToDecimal(secondNumber));

            return Ok(result);
        }


        // -----------------------------------------------------------

        [HttpGet("squareRoot/{number}")]
        public IActionResult SquareRoot(string number)
        {
            if (!NumberHelper.IsNumeric(number))
                return BadRequest("Invalid number");

            var value = NumberHelper.ConvertToDecimal(number);

            if (value < 0)
                return BadRequest("Cannot calculate square root of a negative number");

            var result = _calculatorService.SquareRoot(value);

            return Ok(result);
        }
    }
}