using AplicacaoBanco.Controllers;
using AplicacaoBanco.Models;

namespace AplicacaoBanco.Repository.Contract
{
    public interface IUsuarioRepository
    {
        // CRUD = Create, Read, Update, Delete

        IEnumerable<Usuario> ObterTodosUsuarios();
        // retorna uma lista de todos os usuários do banco

        void Cadastrar(Usuario usuario);
        // insere um novo usuário

        void Atualizar(Usuario usuario);
        // atualiza os dados de um usuário existente

        Usuario ObterUsuario(int Id);
        // retorna um único usuário com base no ID

        void Excluir(int Id);
        // remove um usuário pelo ID

        void Cadastrar(UsuarioController usuario);
        // método estranho/duplicado (recebe Controller ao invés de Model)
        // provavelmente não deveria existir ou ainda não foi implementado direito
    }
}
