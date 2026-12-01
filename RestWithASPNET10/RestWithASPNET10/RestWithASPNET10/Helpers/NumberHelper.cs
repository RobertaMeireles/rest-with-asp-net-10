
// Esta classe lida com a conversão e a validação de números.
namespace RestWithASPNET10.Helpers
{
    public static class NumberHelper
    {
        public static decimal ConvertToDecimal(string strNumber)
        {
            // TryParse tenta converter o texto para decimal, mas não lança uma exceção quando não consegue. Devolve um valor booleano
            //A palavra out permite que o método TryParse() coloque o resultado da conversão diretamente dentro da variável decimalValue.
            decimal decimalValue;
            if (decimal.TryParse(
                strNumber,
                System.Globalization.NumberStyles.Any,
                System.Globalization.NumberFormatInfo.InvariantInfo,
                out decimalValue))
            {
                return decimalValue;
            }
            return 0;
        }

        public static bool IsNumeric(string strNumber)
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