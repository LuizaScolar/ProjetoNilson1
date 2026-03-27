using AplicacaoBanco.Controllers;
using AplicacaoBanco.Models;
using AplicacaoBanco.Repository.Contract;
using MySql.Data.MySqlClient;
using System.Data;

namespace AplicacaoBanco.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _conexaoMySQL; // string de conexão com o banco

        public UsuarioRepository(IConfiguration conf)
        {
            // pega a string de conexão do appsettings
            _conexaoMySQL = conf.GetConnectionString("ConexaoMySQL");
        }

        public void Atualizar(Usuario usuario)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL)) // cria conexão com o banco
            {
                conexao.Open(); // abre conexão

                // chama procedure para atualizar usuário
                MySqlCommand cmd = new MySqlCommand("call spAtualizarUsuario(@nomeUsu, @Cargo, @DataNasc, @CEP, @Estado, @Cidade, @Bairro, @Logradouro, @Complemento, @Numero, @IdUsu)", conexao);

                // adiciona os parâmetros com valores do objeto usuario
                cmd.Parameters.Add("@nomeUsu", MySqlDbType.VarChar).Value = usuario.nomeUsu;
                cmd.Parameters.Add("@Cargo", MySqlDbType.VarChar).Value = usuario.Cargo;
                cmd.Parameters.Add("@DataNasc", MySqlDbType.VarChar).Value = usuario.DataNasc.ToString("yyyy/MM/dd"); // formata data
                cmd.Parameters.Add("@IdUsu", MySqlDbType.VarChar).Value = usuario.IdUsu;
                cmd.Parameters.Add("@CEP", MySqlDbType.VarChar).Value = usuario.CEP;
                cmd.Parameters.Add("@Estado", MySqlDbType.VarChar).Value = usuario.Estado;
                cmd.Parameters.Add("@Cidade", MySqlDbType.VarChar).Value = usuario.Cidade;
                cmd.Parameters.Add("@Bairro", MySqlDbType.VarChar).Value = usuario.Bairro;
                cmd.Parameters.Add("@Logradouro", MySqlDbType.VarChar).Value = usuario.Logradouro;
                cmd.Parameters.Add("@Complemento", MySqlDbType.VarChar).Value = usuario.Complemento;
                cmd.Parameters.Add("@Numero", MySqlDbType.Int32).Value = usuario.Numero;

                cmd.ExecuteNonQuery(); // executa a procedure (sem retorno)
                conexao.Close(); // fecha conexão
            }
        }

        public void Cadastrar(Usuario usuario)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                // chama procedure para inserir usuário
                MySqlCommand cmd = new MySqlCommand("call spCriarUsuario(@nomeUsu, @Cargo, @DataNasc, @CEP, @Estado, @Cidade, @Bairro, @Logradouro, @Complemento, @Numero)", conexao);

                // parâmetros do usuário
                cmd.Parameters.Add("@nomeUsu", MySqlDbType.VarChar).Value = usuario.nomeUsu;
                cmd.Parameters.Add("@Cargo", MySqlDbType.VarChar).Value = usuario.Cargo;
                cmd.Parameters.Add("@DataNasc", MySqlDbType.VarChar).Value = usuario.DataNasc.ToString("yyyy/MM/dd");
                cmd.Parameters.Add("@CEP", MySqlDbType.VarChar).Value = usuario.CEP;
                cmd.Parameters.Add("@Estado", MySqlDbType.VarChar).Value = usuario.Estado;
                cmd.Parameters.Add("@Cidade", MySqlDbType.VarChar).Value = usuario.Cidade;
                cmd.Parameters.Add("@Bairro", MySqlDbType.VarChar).Value = usuario.Bairro;
                cmd.Parameters.Add("@Logradouro", MySqlDbType.VarChar).Value = usuario.Logradouro;
                cmd.Parameters.Add("@Complemento", MySqlDbType.VarChar).Value = usuario.Complemento;
                cmd.Parameters.Add("@Numero", MySqlDbType.Int32).Value = usuario.Numero;

                cmd.ExecuteNonQuery(); // executa insert
                conexao.Close();
            }
        }

        public void Cadastrar(UsuarioController usuario)
        {
            throw new NotImplementedException(); // método não implementado ainda
        }

        public void Excluir(int Id)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                // chama procedure para deletar usuário pelo ID
                MySqlCommand cmd = new MySqlCommand("call spDeletarUsuario(@IdUsu)", conexao);

                cmd.Parameters.AddWithValue("@IdUsu", Id); // passa o ID
                int i = cmd.ExecuteNonQuery(); // executa (retorna nº de linhas afetadas)

                conexao.Close();
            }
        }

        public IEnumerable<Usuario> ObterTodosUsuarios()
        {
            List<Usuario> UsuarioList = new List<Usuario>(); // lista para armazenar usuários

            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                // consulta na view do banco
                MySqlCommand cmd = new MySqlCommand("Select * from ViewUsu", conexao);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd); // adaptador para preencher DataTable
                DataTable dt = new DataTable();

                da.Fill(dt); // executa query e preenche tabela em memória
                conexao.Clone(); // (provavelmente erro, não faz sentido aqui)

                // percorre cada linha retornada
                foreach (DataRow dr in dt.Rows)
                {
                    UsuarioList.Add(
                        new Usuario
                        {
                            IdUsu = Convert.ToInt32(dr["Id"]),
                            nomeUsu = (string)dr["Nome"],
                            Cargo = (string)dr["Cargo"],
                            DataNasc = Convert.ToDateTime(dr["Data de Nascimento"]),
                            CEP = (string)(dr["CEP"]),
                            Estado = (string)(dr["Estado"]),
                            Cidade = (string)(dr["Cidade"]),
                            Bairro = (string)(dr["Bairro"]),
                            Logradouro = (string)(dr["Logradouro"]),
                            Complemento = Convert.ToString(dr["Complemento"]), // trata possível null
                            Numero = Convert.ToInt32(dr["Numero"])
                        });
                }

                return UsuarioList; // retorna lista completa
            }
        }

        public Usuario ObterUsuario(int Id)
        {
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                // busca usuário específico pelo ID
                MySqlCommand cmd = new MySqlCommand("Select * from ViewUsu where Id=@IdUsu", conexao);

                cmd.Parameters.AddWithValue("@IdUsu", Id);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                MySqlDataReader dr;

                Usuario usuario = new Usuario();

                // executa leitura linha por linha
                dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                while (dr.Read())
                {
                    usuario.IdUsu = Convert.ToInt32(dr["Id"]);
                    usuario.nomeUsu = (string)(dr["Nome"]);
                    usuario.Cargo = (string)(dr["Cargo"]);
                    usuario.DataNasc = Convert.ToDateTime(dr["Data de Nascimento"]);
                    usuario.CEP = (string)(dr["CEP"]);
                    usuario.Estado = (string)(dr["Estado"]);
                    usuario.Cidade = (string)(dr["Cidade"]);
                    usuario.Bairro = (string)(dr["Bairro"]);
                    usuario.Logradouro = (string)(dr["Logradouro"]);

                    // verifica se complemento não é null antes de atribuir
                    if (dr["Complemento"] != DBNull.Value)
                    {
                        usuario.Complemento = dr["Complemento"].ToString();
                    }

                    usuario.Numero = Convert.ToInt32(dr["Numero"]);
                }

                return usuario; // retorna o usuário encontrado
            }
        }
    }
}