using System;
using System.Collections.Generic;
using SystemBooks.Models;
using SystemBooks.Repositories.Interfaces;

namespace SystemBooks.Services;

public class LibroService
{
    private readonly ILibroRepository repositorio;

    public LibroService(ILibroRepository repositorio)
    {
        this.repositorio = repositorio
            ?? throw new ArgumentNullException(nameof(repositorio));
    }

    public void AgregarLibro(Libro libro)
    {
        if (libro == null)
            throw new ArgumentNullException(nameof(libro));

        repositorio.Agregar(libro);
    }

    public bool ActualizarLibro(Libro libro)
    {
        if (libro == null)
            throw new ArgumentNullException(nameof(libro));

        return repositorio.Actualizar(libro);
    }

    public bool EliminarLibro(int id)
    {
        return repositorio.Eliminar(id);
    }

    public List<Libro> ObtenerTodos()
    {
        return repositorio.ObtenerTodos();
    }

    public List<Libro> ObtenerDisponibles()
    {
        return repositorio.ObtenerDisponibles();
    }

    public List<Libro> ObtenerPrestados()
    {
        return repositorio.ObtenerPrestados();
    }

    public Libro? BuscarPorId(int id)
    {
        return repositorio.BuscarPorId(id);
    }

    public Libro? BuscarPorISBN(string isbn)
    {
        return repositorio.BuscarPorISBN(isbn);
    }

    public List<Libro> BuscarPorTitulo(string titulo)
    {
        return repositorio.BuscarPorTitulo(titulo);
    }

    public List<Libro> BuscarPorAutor(string autor)
    {
        return repositorio.BuscarPorAutor(autor);
    }

    public List<Libro> OrdenarPorTitulo()
    {
        return repositorio.OrdenarPorTitulo();
    }

    public int TotalLibros()
    {
        return repositorio.TotalLibros();
    }

    public int TotalDisponibles()
    {
        return repositorio.TotalDisponibles();
    }

    public int TotalPrestados()
    {
        return repositorio.TotalPrestados();
    }
}
