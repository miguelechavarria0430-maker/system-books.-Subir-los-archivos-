using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SystemBooks.Data;
using SystemBooks.Models;
using SystemBooks.Repositories.Interfaces;

namespace SystemBooks.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    public int Agregar(Usuario usuario)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO usuarios (documento, nombre, correo, telefono, activo)
            VALUES ($documento, $nombre, $correo, $telefono, $activo)
            RETURNING id;
            """;

        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$correo", usuario.Correo);
        command.Parameters.AddWithValue("$telefono", usuario.Telefono);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        int id = Convert.ToInt32(command.ExecuteScalar());
        usuario.Id = id;
        return id;
    }

    public bool Actualizar(Usuario usuario)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE usuarios
            SET documento = $documento,
                nombre = $nombre,
                correo = $correo,
                telefono = $telefono,
                activo = $activo
            WHERE id = $id;
            """;

        command.Parameters.AddWithValue("$id", usuario.Id);
        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$correo", usuario.Correo);
        command.Parameters.AddWithValue("$telefono", usuario.Telefono);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = "DELETE FROM usuarios WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    public List<Usuario> ObtenerTodos()
    {
        return EjecutarConsulta(
            "SELECT * FROM usuarios ORDER BY id;");
    }

    public Usuario? BuscarPorId(int id)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = "SELECT * FROM usuarios WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }

    public List<Usuario> BuscarPorNombre(string nombre)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT * FROM usuarios
            WHERE nombre LIKE $nombre COLLATE NOCASE
            ORDER BY id;
            """;

        command.Parameters.AddWithValue("$nombre", "%" + nombre + "%");

        using var reader = command.ExecuteReader();
        var usuarios = new List<Usuario>();

        while (reader.Read())
            usuarios.Add(MapearUsuario(reader));

        return usuarios;
    }

    public List<Usuario> OrdenarPorNombre()
    {
        return EjecutarConsulta(
            "SELECT * FROM usuarios ORDER BY nombre COLLATE NOCASE;");
    }

    public int TotalUsuarios() =>
        Contar("SELECT COUNT(*) FROM usuarios;");

    public int TotalActivos() =>
        Contar("SELECT COUNT(*) FROM usuarios WHERE activo = 1;");

    public int TotalInactivos() =>
        Contar("SELECT COUNT(*) FROM usuarios WHERE activo = 0;");

    private int Contar(string sql)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private List<Usuario> EjecutarConsulta(string sql)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;

        using var reader = command.ExecuteReader();
        var usuarios = new List<Usuario>();

        while (reader.Read())
            usuarios.Add(MapearUsuario(reader));

        return usuarios;
    }

    private static Usuario MapearUsuario(SqliteDataReader reader)
    {
        return new Usuario
        {
            Id = reader.GetInt32(reader.GetOrdinal("id")),
            Documento = reader.GetString(reader.GetOrdinal("documento")),
            Nombre = reader.GetString(reader.GetOrdinal("nombre")),
            Correo = reader.GetString(reader.GetOrdinal("correo")),
            Telefono = reader.GetString(reader.GetOrdinal("telefono")),
            Activo = reader.GetInt32(reader.GetOrdinal("activo")) == 1
        };
    }
}
