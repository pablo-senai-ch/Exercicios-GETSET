namespace exercícios_getset
{
    public class Paciente
    {
        public string Nome { get; set; } = "";

        private double _peso;

        public double Peso
        {
            get
            {
                return _peso;
            }
            set
            {
                if (value > 0)
                {
                    _peso = value;
                }
                else
                {
                    Console.WriteLine("Peso inválido. O peso deve ser maior que zero.");
                }
            }
        }
    }
}