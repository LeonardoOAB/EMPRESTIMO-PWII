using AppLoginCore.Models;
using AppLoginCore.Models.Constant;
using Mysqlx.Connection;
using System.Runtime.InteropServices.Marshalling;

namespace AppLoginCore.Repository.Contract
{
    public interface IColaboradorRepository
    {

        Colaborador Login(string email, string senha);

        void Cadastrar(Colaborador colaborador);

        void Atualizar(Colaborador colaborador);

        void AtualizarSenha(Colaborador colaborador);

        void Excluir(int Id);

        Colaborador ObterColaborador(int Id);

        List<Colaborador> ObterColaboradorPorEmail(string email);

        public IEnumerable<ColaboradorTipoConstant> ObterTodosColaboradores();
        // IPagedList<Colaborador> ObterColaboradores(int? 
        
    }
}
