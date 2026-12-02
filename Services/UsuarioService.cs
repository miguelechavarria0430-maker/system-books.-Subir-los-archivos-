using System;
using System.Collections.Generic;
using SystemBooks.Models;
using SystemBooks.Repositories.Interfaces;

namespace SystemBooks.Services;

public class UsuarioService
{
    private readonly IUsuarioRepository repositorio;

    public UsuarioService(IUsuarioRepository repositorio)
    {
        this.repositorio = repositorio
            ?? throw new ArgumentNullException(nameof(repositorio));
    }

    public void AgregarUsuario(Usuario usuario)
    {
        if (usuario == null)
            throw new ArgumentNullException(nameof(usuario));

        repositorio.Agregar(usuario);
    }

    public bool ActualizarUsuario(Usuario usuario)
    {
        if (usuario == null)
            throw new ArgumentNullException(nameof(usuario));

        return repositorio.Actualizar(usuario);
    }

    public bool EliminarUsuario(int id) =>
        repositorio.Eliminar(id);

    public List<Usuario> ObtenerTodos() =>
        repositorio.ObtenerTodos();

    public Usuario? BuscarPorId(int id) =>
        repositorio.BuscarPorId(id);

    public List<Usuario> BuscarPorNombre(string nombre) =>
        repositorio.BuscarPorNombre(nombre);

    public List<Usuario> OrdenarPorNombre() =>
        repositorio.OrdenarPorNombre();

    public int TotalUsuarios() =>
        repositorio.TotalUsuarios();

    public int TotalActivos() =>
        repositorio.TotalActivos();

    public int TotalInactivos() =>
        repositorio.TotalInactivos();
}
