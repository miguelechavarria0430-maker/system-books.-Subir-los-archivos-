using System.Collections.Generic;
using SystemBooks.Models;

namespace SystemBooks.Repositories.Interfaces;

public interface IUsuarioRepository
{
    int Agregar(Usuario usuario);
    bool Actualizar(Usuario usuario);
    bool Eliminar(int id);
    List<Usuario> ObtenerTodos();
    Usuario? BuscarPorId(int id);
    List<Usuario> BuscarPorNombre(string nombre);
    List<Usuario> OrdenarPorNombre();
    int TotalUsuarios();
    int TotalActivos();
    int TotalInactivos();
}
