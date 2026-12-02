
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SystemBooks.Models;
using SystemBooks.Data;
using SystemBooks.Repositories.Interfaces;

namespace SystemBooks.Repositories;

public class LibroRepository : ILibroRepository
{
    public int Agregar(Libro libro)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO libros
                (titulo, autor, isbn, anio, anio_publicacion, disponible)
            VALUES
                ($titulo, $autor, $isbn, $anio, $anio, $disponible)
            RETURNING id;
            """;

        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$isbn", libro.ISBN);
        command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

        int id = Convert.ToInt32(command.ExecuteScalar());
        libro.Id = id;

        return id;
    }

    public bool Actualizar(Libro libro)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE libros
            SET titulo = $titulo,
                autor = $autor,
                isbn = $isbn,
                anio = $anio,
                anio_publicacion = $anio,
                disponible = $disponible
            WHERE id = $id;
            """;

        command.Parameters.AddWithValue("$id", libro.Id);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$isbn", libro.ISBN);
        command.Parameters.AddWithValue("$anio", libro.AnioPublicacion);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM libros
            WHERE id = $id AND disponible = 1;
            """;

        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public List<Libro> ObtenerTodos()
    {
        return EjecutarConsulta("SELECT * FROM libros ORDER BY id;");
    }

    public List<Libro> ObtenerDisponibles()
    {
        return EjecutarConsulta(
            "SELECT * FROM libros WHERE disponible = 1 ORDER BY id;");
    }

    public List<Libro> ObtenerPrestados()
    {
        return EjecutarConsulta(
            "SELECT * FROM libros WHERE disponible = 0 ORDER BY id;");
    }

    public Libro? BuscarPorId(int id)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM libros WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();

        return reader.Read() ? MapearLibro(reader) : null;
    }

    public Libro? BuscarPorISBN(string isbn)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            "SELECT * FROM libros WHERE isbn = $isbn COLLATE NOCASE;";
        command.Parameters.AddWithValue("$isbn", isbn);

        using var reader = command.ExecuteReader();

        return reader.Read() ? MapearLibro(reader) : null;
    }

    public List<Libro> BuscarPorTitulo(string titulo)
    {
        return BuscarTexto("titulo", titulo);
    }

    public List<Libro> BuscarPorAutor(string autor)
    {
        return BuscarTexto("autor", autor);
    }

    private List<Libro> BuscarTexto(string columna, string texto)
    {
        string columnaPermitida = columna == "titulo" ? "titulo" : "autor";

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText =
            $"SELECT * FROM libros WHERE {columnaPermitida} LIKE $texto COLLATE NOCASE ORDER BY id;";

        command.Parameters.AddWithValue("$texto", "%" + texto + "%");

        using var reader = command.ExecuteReader();
        var libros = new List<Libro>();

        while (reader.Read())
            libros.Add(MapearLibro(reader));

        return libros;
    }

    public List<Libro> OrdenarPorTitulo()
    {
        return EjecutarConsulta(
            "SELECT * FROM libros ORDER BY titulo COLLATE NOCASE;");
    }

    public int TotalLibros()
    {
        return Contar("SELECT COUNT(*) FROM libros;");
    }

    public int TotalDisponibles()
    {
        return Contar("SELECT COUNT(*) FROM libros WHERE disponible = 1;");
    }

    public int TotalPrestados()
    {
        return Contar("SELECT COUNT(*) FROM libros WHERE disponible = 0;");
    }

    private int Contar(string sql)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = sql;

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private List<Libro> EjecutarConsulta(string sql)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = sql;

        using var reader = command.ExecuteReader();
        var libros = new List<Libro>();

        while (reader.Read())
            libros.Add(MapearLibro(reader));

        return libros;
    }

    private static Libro MapearLibro(SqliteDataReader reader)
    {
        return new Libro
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            Titulo = reader.GetString(reader.GetOrdinal("titulo")),
            Autor = reader.GetString(reader.GetOrdinal("autor")),
            ISBN = reader.GetString(reader.GetOrdinal("isbn")),
            AnioPublicacion = reader.GetInt32(
                reader.GetOrdinal("anio_publicacion")),
            Disponible = reader.GetInt32(
                reader.GetOrdinal("disponible")) == 1
        };
    }
}
