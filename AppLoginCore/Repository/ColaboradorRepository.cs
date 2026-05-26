using AppLoginCore.Models;
using AppLoginCore.Models.Constant;
using AppLoginCore.Repository.Contract;
using MySql.Data.MySqlClient;
using System.Data;
using System.Reflection.Metadata;

namespace AppLoginCore.Repository
{
    public class Colaboradorrepository : IColaboradorRepository
    {

        private readonly string _conexaoMySQL;

        public Colaboradorrepository(IConfiguration conf)
        {
            _conexaoMySQL = conf.GetConnectionString("ConexaoMySQL");
        }

        public void Atualizar(Colaborador colaborador)
        {

            string Tipo = ColaboradorTipoConstant.Comum;

            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "update Colaborador set Nome=@Nome, " +
                    "Email=@Email, Senha=@Senha, Tipo=@Tipo where Id=@Id",
                    conexao);

                cmd.Parameters.Add("@Id", MySqlDbType.VarChar).Value = colaborador.Id;
                cmd.Parameters.Add("@Nome", MySqlDbType.VarChar).Value = colaborador.Nome;
                cmd.Parameters.Add("@Email", MySqlDbType.VarChar).Value = colaborador.Email;
                cmd.Parameters.Add("@Senha", MySqlDbType.VarChar).Value = colaborador.Senha;
                cmd.Parameters.Add("@Tipo", MySqlDbType.VarChar).Value = Tipo;

                cmd.ExecuteNonQuery();

                conexao.Close();
            }
        }

        public void AtualizarSenha(Colaborador colaborador)
        {
            throw new NotImplementedException();
        }

        public void Cadastrar(Colaborador colaborador)
        {
            
            using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("isert into Colaborador(Nome, CPF, Telefone, Emai, Senha, Tipo) " +
                                                      "values (@Nome, @CPF, @Telefone, @Emai, @Senha, @Tipo)", conexao);




            }
        }

        public void Excluir(int Id)
        {
            throw new NotImplementedException();
        }

        public Colaborador Login(string email, string senha)
        {
            throw new NotImplementedException();
        }

        public Colaborador ObterColaborador(int Id)
        {
            {
                using (var conexao = new MySqlConnection(_conexaoMySQL))
                {
                    conexao.Open();

                    MySqlCommand cmd = new MySqlCommand(
                        "select * from Colaborador WHERE Id=@Id",
                        conexao
                    );

                    cmd.Parameters.AddWithValue("@Id", Id);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    MySqlDataReader dr;

                    Colaborador colaborador = new Colaborador();

                    dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

                    while (dr.Read())
                    {
                        colaborador.Id = (Int32)(dr["Id"]);
                        colaborador.Nome = (string)(dr["Nome"]);
                        colaborador.Email = (string)(dr["Email"]);
                        colaborador.Senha = (string)(dr["Senha"]);
                        colaborador.Tipo = (string)(dr["Tipo"]);
                    }

                    return colaborador;
                }
            }
        }

        public List<Colaborador> ObterColaboradorPorEmail(string email)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ColaboradorTipoConstant> ObterTodosColaboradores()
        {
            
                List<Colaborador> colabList = new List<Colaborador>();
                using (var conexao = new MySqlConnection(_conexaoMySQL))
            {
                conexao.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM COLABORADOR", conexao);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);
                conexao.Close();

                foreach (DataRow dr in dt.Rows)
                {
                    colabList.Add(
                        new Colaborador
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            Nome = (string)(dr["Nome"]),
                            Email = (string)(dr["Email"]),
                            Senha = (string)(dr["Senha"]),
                            Tipo = (string)(dr["Tipo"]),
                        });
                }
                return colabList;
            }
                 
        }
    };
}
   

