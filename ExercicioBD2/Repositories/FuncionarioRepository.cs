
using Dapper; 
using Microsoft.Data.SqlClient; 
using ExercicioBD2.Entities; 
using System; 
using System.Collections.Generic; 
using System.Data.SqlTypes; 
using System.Text; 

namespace ExercicioBD2.Repositories
{

    /// <summary>
    /// //REPOSITORIO PARA INSERIR, ALTERAR E CONSULTAR NO BANCO DE DADOS SQL SERVER
    /// </summary>
    public class FuncionarioRepository
    {

        /// ATRIBUTO
        /// 
        private readonly string _connectionString = "Server=localhost,1434;Database=BDFUNCIONARIO; User Id = sa; Password=Coti@2026;TrustServerCertificate=True;"
;

        /// <summary> 
        /// Inserir um funcionário no banco de dados 
        /// </summary> 
        /// <param name=" funcionario ">Objeto da entidade contendo os dados do funcionário</param>
        public void Inserir(Funcionario funcionario)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(""" 
                        INSERT INTO FUNCIONARIOS(ID, NOME, CPF, DATAHORACADASTRO) 
                        VALUES( @Id, @Nome, @Cpf, @DataHoraCadastro) 
                    """, funcionario);
            }
        }
        public void Atualizar(Funcionario funcionario)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(""" 
                        UPDATE FUNCIONARIOS 
                        SET 
                            NOME = @Nome, 
                            CPF = @Cpf, 
                            DATAADMISSAO = @DataHoraCadastro
                        WHERE 
                            ID = @Id 
                    """, funcionario);
            }
        }

        public void Excluir(Guid id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Execute(""" 
                        DELETE FROM FUNCIONARIOS 
                        WHERE ID = @Id 
                    """, new { id });
            }

        }
    }
    }
