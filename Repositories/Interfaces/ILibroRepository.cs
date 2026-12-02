using System.Collections.Generic;
using SystemBooks.Models;

namespace SystemBooks.Repositories.Interfaces;

public interface ILibroRepository
{
    int Agregar(Libro libro);
    bool Actualizar(Libro libro);
    bool Eliminar(int id);

    List<Libro> ObtenerTodos();
    List<Libro> ObtenerDisponibles();
    List<Libro> ObtenerPrestados();

    Libro? BuscarPorId(int id);
    Libro? BuscarPorISBN(string isbn);
    List<Libro> BuscarPorTitulo(string titulo);
    List<Libro> BuscarPorAutor(string autor);
    List<Libro> OrdenarPorTitulo();

    int TotalLibros();
    int TotalDisponibles();
    int TotalPrestados();
}
