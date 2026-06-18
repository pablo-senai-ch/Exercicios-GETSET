using System.Collections.Generic;

namespace exercícios_getset
{
    public class Empresa
    {
        public string Nome { get; set; } = "";

        private List<Funcionario> funcionarios = new List<Funcionario>();

        public void AdicionarFuncionario(Funcionario funcionario)
        {
            funcionarios.Add(funcionario);
        }

        public double FolhaPagamento
        {
            get
            {
                double total = 0;

                foreach (Funcionario funcionario in funcionarios)
                {
                    total += funcionario.Salario;
                }

                return total;
            }
        }
    }
}