namespace exercícios_getset
{
    public class Voo
    {
        public string NumeroVoo { get; set; } = "";

        private string _origem = "";
        private string _destino = "";

        public string Origem
        {
            get { return _origem; }
            set
            {
                if (value != _destino)
                {
                    _origem = value;
                }
                else
                {
                    Console.WriteLine("Origem e destino não podem ser iguais.");
                }
            }
        }

        public string Destino
        {
            get { return _destino; }
            set
            {
                _destino = value;
            }
        }
    }
}