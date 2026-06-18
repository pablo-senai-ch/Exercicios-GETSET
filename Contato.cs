namespace exercícios_getset
{
    public class Contato
    {
        private string _nome = "";
        private string _telefone = "";

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        public string Telefone
        {
            get { return _telefone; }
            set { _telefone = value; }
        }
    }
}