using AplicacaoBanco.Models;
using AplicacaoBanco.Repository.Contract;
using Microsoft.AspNetCore.Mvc;

namespace AplicacaoBanco.Controllers
{
    public class UsuarioController : Controller
    {
        private IUsuarioRepository _usuarioRepository;
        // interface do repository (injeção de dependência)

        public UsuarioController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
            // recebe o repository já pronto pelo ASP.NET
        }

        [HttpGet]
        public IActionResult CadastrarUsuario()
        {
            return View();
            // abre a tela de cadastro
        }

        [HttpPost]
        public IActionResult CadastrarUsuario(Usuario usuario)
        {
            if (ModelState.IsValid)
            // valida os dados com base no Model (Required, etc)
            {
                _usuarioRepository.Cadastrar(usuario);
                // salva no banco

                return RedirectToAction("Index", "Home");
                // redireciona após cadastro
            }

            return View(usuario);
            // se der erro, volta com os dados preenchidos
        }

        public IActionResult Index()
        {
            return View(_usuarioRepository.ObterTodosUsuarios());
            // lista todos os usuários na tela
        }

        [HttpGet]
        public IActionResult AtualizarUsuario(int id)
        {
            return View(_usuarioRepository.ObterUsuario(id));
            // carrega os dados do usuário no formulário
        }

        [HttpPost]
        public IActionResult AtualizarUsuario(Usuario usuario)
        {
            _usuarioRepository.Atualizar(usuario);
            // atualiza no banco

            return RedirectToAction(nameof(Index));
            // volta pra lista
        }

        public IActionResult ExcluirUsuario(int id)
        {
            _usuarioRepository.Excluir(id);
            // remove usuário

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult DetalhesUsuario(int id)
        {
            return View(_usuarioRepository.ObterUsuario(id));
            // mostra os detalhes do usuário
        }

        [HttpPost]
        public IActionResult DetalhesUsuario(Usuario usuario)
        {
            _usuarioRepository.Atualizar(usuario);
            // estranho: detalhes não deveria atualizar 🤨

            return RedirectToAction(nameof(Index));
        }
    }
}