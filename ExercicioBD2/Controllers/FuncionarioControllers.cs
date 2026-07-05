using ExercicioBD2.Entities; 
using ExercicioBD2.Repositories; 
using System; 
using System.Collections.Generic; 
using System.Text; 

namespace ExercicioBD2.Controllers
{
    public class FuncionarioControllers
    {
        /// <summary> 
        /// Controlador para executar as ações do sistema 
        /// interagindo com o usuário do prompt 
        /// </summary> 
        public class FuncionarioController
        {
            public void CadastrarFuncionario()
            {
                Console.WriteLine("\n*** CADASTRO DE FUNCIONÁRIO *** \n");

                var funcionario = new Funcionario();

                Console.Write("NOME DO FUNCIONÁRIO...: ");
                funcionario.Nome = Console.ReadLine() ?? string.Empty;

                Console.Write("CPF...................: ");
                funcionario.Cpf = Console.ReadLine() ?? string.Empty;

            
                var funcionarioRepository = new FuncionarioRepository();

                funcionarioRepository.Inserir(funcionario);

                Console.WriteLine("\nFUNCIONÁRIO CADASTRADO COM SUCESSO!");
            }
        }
    }

}

