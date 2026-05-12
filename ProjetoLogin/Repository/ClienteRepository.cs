using MySql.Data.MySqlClient;
using System.Data;
using ProjetoLogin.Models;
using ProjetoLogin.Repository.Contract;
using X.PagedList;

namespace AppLoginAspCore.Repository

{
    public class ClienteRepository : IClienteRepository
    {
        // Propriedade Privada para injetar a conexão com o banco de dados
        private readonly string _conexaoMySQL;

        // Método construtor da classe ClienteRepository
        public ClienteRepository(IConfiguration conf)
        {
            // Injeção de dependência do banco de dados
            _conexaoMySQL = conf.GetConnectionString("ConexaoMySQL");
        }

        public Cliente Login(string Email, string Senha)
        {
            {
                using (var conexao = new MySqlConnection(_conexaoMySQL))
                {
                    conexao.Open();

                    MySqlCommand cmd = new MySqlCommand("select * from cliente where Email = @Email and Senha = @Senha", conexao);
                    cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = Email;
                    cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = Senha;

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    MySqlDataReader dr;

                    Cliente cliente = new Cliente();
                    dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                    while (dr.Read())
                    {
                        cliente.Id = Convert.ToInt32(dr["Id"]);
                        cliente.Nome = Convert.ToString(dr["Nome"]);
                        cliente.Nascimento = Convert.ToDateTime(dr["Nascimento"]);

                        cliente.Sexo = Convert.ToString(dr["Sexo"]);
                        cliente.CPF = Convert.ToString(dr["CPF"]);
                        cliente.Telefone = Convert.ToString(dr["Telefone"]);
                        cliente.Situacao = Convert.ToString(dr["Status"]);

                        cliente.Email = Convert.ToString(dr["Email"]);
                        cliente.Senha = Convert.ToString(dr["Senha"]);
                    }

                    return cliente;
                }
            }
        }

        public IEnumerable<Cliente> ObterTodosClientes()
        {
            List<Cliente> cliList = new List<Cliente>();
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM CLIENTE", conexao);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                conexao.Close();

                foreach (DataRow dr in dt.Rows)
                {
                    cliList.Add(
                        new Cliente
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nome = Convert.ToString(dr["Nome"]),
                            Nascimento = Convert.ToDateTime(dr["Nascimento"]),
                            Sexo = Convert.ToString(dr["Sexo"]),
                            Senha = Convert.ToString(dr["Senha"]),
                            Situacao = Convert.ToString(dr["Status"])
                        });
                }
            }
            return cliList;
        }

        public void Atualizar(Cliente cliente)
        {
            throw new NotImplementedException();
        }

        public void Cadastrar(Cliente cliente)
        {
            throw new NotImplementedException();
        }

        public void Excluir(int Id)
        {
            throw new NotImplementedException();
        }

        public Cliente ObterCliente(int Id)
        {
            throw new NotImplementedException();
        }


        public IPagedList<Cliente> ObterTodosClientes(int pagina, string pesquisa)
        {
            throw new NotImplementedException();
        }
    }
}
