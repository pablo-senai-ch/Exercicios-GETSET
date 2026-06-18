namespace exercícios_getset
{
    public class Circulo
    {
        public double Raio { get; set; }

        public double Diametro
        {
            get
            {
                return 2 * Raio;
            }
        }

        public double Area
        {
            get
            {
                return Math.PI * Raio * Raio;
            }
        }
    }
}