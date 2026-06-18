namespace exercícios_getset
{
    public class Carro
    {
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";

        private int _ano;

        public int Ano
        {
            get
            {
                return _ano;
            }
            set
            {
                if (value >= 1886)
                {
                    _ano = value;
                }
            }
        }
    }
}