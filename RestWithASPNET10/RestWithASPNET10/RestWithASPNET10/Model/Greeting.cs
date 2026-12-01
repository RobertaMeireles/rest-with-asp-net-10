//  Model define a estrutura desses dados.


namespace RestWithASPNET10.Model
{
    // Um record é um tipo de referência do C# especialmente útil para representar dados.
    // um record cria automaticamente um contrutor, propiedades,,,
    public record Greeting(long id, string content)
    {
    }
}
