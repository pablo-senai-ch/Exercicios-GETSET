namespace exercícios_getset
{
    public class Temperatura
    {
        private double valorEmCelsius;

        public void SetCelsius(double valor)
        {
            valorEmCelsius = valor;
        }

        public double GetCelsius()
        {
            return valorEmCelsius;
        }

        public double GetFahrenheit()
        {
            return (valorEmCelsius * 9 / 5) + 32;
        }
    }
}