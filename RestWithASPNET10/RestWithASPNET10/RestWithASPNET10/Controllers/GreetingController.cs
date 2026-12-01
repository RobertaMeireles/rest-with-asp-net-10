// controller: responsável por receber os pedidos HTTP, executar a lógica e enviar os dados


using Microsoft.AspNetCore.Mvc; // Importa funcionalidades do ASP.NET Core MVC. ( controllerBase, ApiController, Router, 
using RestWithASPNET10.Model; // Permite utilizar as classes e os tipos que estão definidos no namespace RestWithASPNET10.Model

namespace RestWithASPNET10.Controllers
{
    [ApiController] // significa que a classe serve para servir respostas http atender api externas
    [Route("[controller]")] // utiliza o nome da classe sem Controller. Neste caso, Greeting: Nome da classe: GreetingController Retira: Controller Resultado: greeting
    public class GreetingController : ControllerBase
    {

        private static long _counter = 0;
        private static readonly string  _template = "hello {0}"; // Esta variável guarda um modelo de texto.


        [HttpGet]
        public Greeting Get([FromQuery] string name = "world")
        {
            // gerar um id, A palavra ref significa que estamos a passar uma referência à variável original.
            // Assim, o método altera diretamente o valor de _counter, em vez de trabalhar com uma cópia.
            // Interlocked.Increment() É um método da biblioteca.NET que incrementa um número de forma segura em ambientes com várias threads.
            var id = Interlocked.Increment(ref _counter);

            // string.Format() substitui os marcadores de posição pelos valores que fornecemos.
            var content = string.Format(_template, name);

            // cria um novo objeto utilizando o modelo Greeting em Model/Greeting.
            return new Greeting(id, content);
        }
    }
}
