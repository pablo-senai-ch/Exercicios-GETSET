namespace exercícios_getset
{
    public class Retangulo
    {
        private double _base;
        private double _altura;

        public double Base
        {
            get { return _base; }
            set { _base = value; }
        }

        public double Altura
        {
            get { return _altura; }
            set { _altura = value; }
        }

        public double CalcularArea()
        {
            return _base * _altura;
        }
    }
}