using APIPeliculas.Models;

namespace APIPeliculas.Repositorio.IRepositorio
{
    public interface ICategoriaRepositorio
    {
        ICollection<Categoria> GetCategorias();

        Categoria GetCategoria(int categoriaId);

        bool ExisteCategoria(int categoriaId);

        bool ExisteCategoria(string nombre);

        bool CrearCategoria(Categoria categoria);

        bool ActualizarCategoria(Categoria categoria);

        bool EliminarCategoria(Categoria categoria);

        bool Guardar();
    }
}
