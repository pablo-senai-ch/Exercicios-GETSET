namespace exercícios_getset
{
    public class Funcionario
    {
        public string Nome { get; set; } = "";

        private double _salario;

        public double Salario
        {
            get { return _salario; }
            set
            {
                if (value >= _salario)
                {
                    _salario = value;
                }
            }
        }
    }
}