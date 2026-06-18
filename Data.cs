namespace exercícios_getset
{
    public class Data
    {
        private int _dia;

        public int Dia
        {
            get { return _dia; }
            set
            {
                if (value >= 1 && value <= 31)
                {
                    _dia = value;
                }
            }
        }

        public int Mes { get; set; }
        public int Ano { get; set; }
    }
}