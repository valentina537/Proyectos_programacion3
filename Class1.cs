namespace operaciones_1
{
    public class Calculadora
    {
        public double sumar(double num1, double num2)
        {
            double resultado;
            resultado = num1 + num2;
            return resultado;
        }

        public double restar(double num1, double num2)
        {
            double resultado;
            resultado = num1 - num2;
            return resultado;
        }

        public double multiplicar(double num1, double num2)
        {
            double resultado;
            resultado = num1 * num2;
            return resultado;
        }

        public double dividir(double num1, double num2)
        {
            double resultado;
            if (num2 != 0)
            {
                resultado = num1 / num2;

            }
            else
            {
                resultado = 0;
            }
            return resultado;

        }
    }
}
