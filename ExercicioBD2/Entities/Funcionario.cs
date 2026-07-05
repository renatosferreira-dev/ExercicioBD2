using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioBD2.Entities
{
    public class Funcionario
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public String Nome { get; set; } = String.Empty;
        public String Cpf { get; set; } = String.Empty;
        public DateTime DataHoraCadastro { get; set; } = DateTime.Now;
    }
}
