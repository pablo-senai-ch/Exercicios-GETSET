namespace exercícios_getset
{
    public class Agenda
    {
        private Contato _contato = new Contato();

        public Contato Contato
        {
            get { return _contato; }
            set { _contato = value; }
        }
    }
}