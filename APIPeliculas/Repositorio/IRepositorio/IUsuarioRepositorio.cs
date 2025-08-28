using APIPeliculas.Models;
using APIPeliculas.Models.Dtos;

namespace APIPeliculas.Repositorio.IRepositorio
{
    public interface IUsuarioRepositorio
    {
        ICollection<Usuario> GetUsuario();

        Usuario GetUsuario(int usuarioId);

        bool IsUniqueUser(string usuario);

        Task<UsuarioLoginRespuestaDto> Login(UsuarioLoginDto usuarioLoginDto);

        Task<Usuario> Registro(UsuarioRegistroDto usuarioRegistoDto);
    }
}
