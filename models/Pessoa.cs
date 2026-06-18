namespace exercícios_getset
{
    public class Pessoa
    {
        private int _idade;

        public int Idade
        {
            get { return _idade; }
            set
            {
                _idade = value;

                if (_idade >= 18)
                {
                    Console.WriteLine("Maior de idade");
                }
                else
                {
                    Console.WriteLine("Menor de idade");
                }
            }
        }
    }
}