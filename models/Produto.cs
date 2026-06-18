using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace exercícios_getset
{
   
    public class Produto
    {
         private double _PrecoPositivo;
       public string Nome { get; set; } = "";
        public double Preco {
            get
            {
                return _PrecoPositivo;

            }
            set
            {
                if (_PrecoPositivo > 0);
                _PrecoPositivo = value;
            } }
        public int Quantidade { get; set; }
    }
}