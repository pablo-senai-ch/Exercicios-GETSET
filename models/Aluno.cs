namespace API
{
    public class Aluno
    {
        private int _nota;

        public string Nome { get; set; }

        public int Nota
        {
            get
            {
                return _nota;
            }
            set
            {
                if (value >= 0 && value <= 10)
                {
                    _nota = value;
                }
            }
        }

        public string Matricula { get; set; }
    }
}