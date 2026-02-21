
using Dapper;
using FuncionarioApp.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FuncionarioApp.Repositories {
    public class FuncionarioRepository {

        private string _connectionString =
            "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BDFuncionarios;Integrated Security=True;";


        public void Inserir(Funcionario funcionario) {

            using (var connection = new SqlConnection(_connectionString)) {

                var query = """
                    SP_FUNCRIONARIO_INSERIR
                    """;

                connection.Execute(query, new {
                    @ID = funcionario.Id,
                    @NOME = funcionario.Nome,
                    @MATRICULA = funcionario.Matricula,
                    @CPF = funcionario.Cpf
                }, commandType: CommandType.StoredProcedure

                );

            }

        }
    }
}