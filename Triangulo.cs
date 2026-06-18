namespace exercícios_getset
{
    public class Triangulo
    {
        private double _ladoA;
        private double _ladoB;
        private double _ladoC;

        public double LadoA
        {
            get { return _ladoA; }
            set
            {
                if (EhTriangulo(value, _ladoB, _ladoC))
                {
                    _ladoA = value;
                }
                else
                {
                    Console.WriteLine("Lado A inválido.");
                }
            }
        }

        public double LadoB
        {
            get { return _ladoB; }
            set
            {
                if (EhTriangulo(_ladoA, value, _ladoC))
                {
                    _ladoB = value;
                }
                else
                {
                    Console.WriteLine("Lado B inválido.");
                }
            }
        }

        public double LadoC
        {
            get { return _ladoC; }
            set
            {
                if (EhTriangulo(_ladoA, _ladoB, value))
                {
                    _ladoC = value;
                }
                else
                {
                    Console.WriteLine("Lado C inválido.");
                }
            }
        }

        private bool EhTriangulo(double a, double b, double c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
                return false;

            return (a + b > c) &&
                   (a + c > b) &&
                   (b + c > a);
        }
    }
}