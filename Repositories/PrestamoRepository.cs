using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SystemBooks.Data;
using SystemBooks.Models;
using SystemBooks.Repositories.Interfaces;

namespace SystemBooks.Repositories;

public class PrestamoRepository : IPrestamoRepository
{
    // ==========================================
    // REGISTRAR PRÉSTAMO CON TRANSACCIÓN
    // ==========================================
    public bool RegistrarPrestamo(Prestamo prestamo)
    {
        using var connection = Database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            // Verificar que el usuario esté activo.
            using (var usuarioCommand = connection.CreateCommand())
            {
                usuarioCommand.Transaction = transaction;
                usuarioCommand.CommandText = """
                    SELECT activo
                    FROM usuarios
                    WHERE id = $usuarioId;
                    """;

                usuarioCommand.Parameters.AddWithValue(
                    "$usuarioId", prestamo.Usuario.Id);

                object? activo = usuarioCommand.ExecuteScalar();

                if (activo == null || Convert.ToInt32(activo) != 1)
                {
                    transaction.Rollback();
                    return false;
                }
            }

            // Marcar el libro como no disponible.
            using (var libroCommand = connection.CreateCommand())
            {
                libroCommand.Transaction = transaction;
                libroCommand.CommandText = """
                    UPDATE libros
                    SET disponible = 0
                    WHERE id = $libroId
                    AND disponible = 1;
                    """;

                libroCommand.Parameters.AddWithValue(
                    "$libroId", prestamo.Libro.Id);

                if (libroCommand.ExecuteNonQuery() != 1)
                {
                    transaction.Rollback();
                    return false;
                }
            }

            // Insertar el préstamo.
            using (var command = connection.CreateCommand())
            {
                command.Transaction = transaction;
                command.CommandText = """
                    INSERT INTO prestamos
                    (
                        libro_id,
                        usuario_id,
                        fecha_prestamo,
                        fecha_vencimiento,
                        fecha_devolucion,
                        estado
                    )
                    VALUES
                    (
                        $libroId,
                        $usuarioId,
                        $fechaPrestamo,
                        $fechaVencimiento,
                        NULL,
                        $estado
                    )
                    RETURNING id;
                    """;

                command.Parameters.AddWithValue(
                    "$libroId", prestamo.Libro.Id);

                command.Parameters.AddWithValue(
                    "$usuarioId", prestamo.Usuario.Id);

                command.Parameters.AddWithValue(
                    "$fechaPrestamo",
                    prestamo.FechaPrestamo.ToString("O"));

                command.Parameters.AddWithValue(
                    "$fechaVencimiento",
                    prestamo.FechaVencimiento.ToString("O"));

                command.Parameters.AddWithValue(
                    "$estado", prestamo.Estado.ToString());

                prestamo.Id = Convert.ToInt32(command.ExecuteScalar());
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // ==========================================
    // REGISTRAR DEVOLUCIÓN CON TRANSACCIÓN
    // ==========================================
    public bool RegistrarDevolucion(int id, DateTime fechaDevolucion)
    {
        using var connection = Database.GetConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            int libroId;

            // Consultar el libro asociado al préstamo.
            using (var consulta = connection.CreateCommand())
            {
                consulta.Transaction = transaction;
                consulta.CommandText = """
                    SELECT libro_id
                    FROM prestamos
                    WHERE id = $id
                    AND fecha_devolucion IS NULL;
                    """;

                consulta.Parameters.AddWithValue("$id", id);

                object? resultado = consulta.ExecuteScalar();

                if (resultado == null)
                {
                    transaction.Rollback();
                    return false;
                }

                libroId = Convert.ToInt32(resultado);
            }

            // Actualizar el préstamo.
            using (var prestamoCommand = connection.CreateCommand())
            {
                prestamoCommand.Transaction = transaction;
                prestamoCommand.CommandText = """
                    UPDATE prestamos
                    SET fecha_devolucion = $fecha,
                        estado = $estado
                    WHERE id = $id
                    AND fecha_devolucion IS NULL;
                    """;

                prestamoCommand.Parameters.AddWithValue(
                    "$fecha", fechaDevolucion.ToString("O"));

                prestamoCommand.Parameters.AddWithValue(
                    "$estado", EstadoPrestamo.Devuelto.ToString());

                prestamoCommand.Parameters.AddWithValue("$id", id);

                if (prestamoCommand.ExecuteNonQuery() != 1)
                {
                    transaction.Rollback();
                    return false;
                }
            }

            // Marcar el libro como disponible.
            using (var libroCommand = connection.CreateCommand())
            {
                libroCommand.Transaction = transaction;
                libroCommand.CommandText = """
                    UPDATE libros
                    SET disponible = 1
                    WHERE id = $libroId;
                    """;

                libroCommand.Parameters.AddWithValue(
                    "$libroId", libroId);

                libroCommand.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // ==========================================
    // CONSULTAS
    // ==========================================
    public List<Prestamo> ObtenerTodos()
    {
        return ConsultarPrestamos("""
            ORDER BY p.id;
            """);
    }

    public Prestamo? BuscarPorId(int id)
    {
        return ConsultarPrestamos("""
            WHERE p.id = $id;
            """, id).FirstOrDefault();
    }

    public List<Prestamo> BuscarPorUsuario(int usuarioId)
    {
        return ConsultarPrestamos("""
            WHERE p.usuario_id = $id
            ORDER BY p.id;
            """, usuarioId);
    }

    public List<Prestamo> BuscarPorLibro(int libroId)
    {
        return ConsultarPrestamos("""
            WHERE p.libro_id = $id
            ORDER BY p.id;
            """, libroId);
    }

    public List<Prestamo> ObtenerActivos()
    {
        return ConsultarPrestamos("""
            WHERE p.fecha_devolucion IS NULL
            AND p.fecha_vencimiento >= $hoy
            ORDER BY p.fecha_vencimiento;
            """, null, true);
    }

    public List<Prestamo> ObtenerVencidos()
    {
        return ConsultarPrestamos("""
            WHERE p.fecha_devolucion IS NULL
            AND p.fecha_vencimiento < $hoy
            ORDER BY p.fecha_vencimiento;
            """, null, true);
    }

    public List<Prestamo> ObtenerDevueltos()
    {
        return ConsultarPrestamos("""
            WHERE p.fecha_devolucion IS NOT NULL
            ORDER BY p.fecha_devolucion DESC;
            """);
    }

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        return ConsultarPrestamos("""
            WHERE p.estado = $estado
            ORDER BY p.id;
            """, null, false, estado.ToString());
    }

    public List<Prestamo> OrdenarPorFechaVencimiento()
    {
        return ConsultarPrestamos("""
            ORDER BY p.fecha_vencimiento;
            """);
    }

    // ==========================================
    // RENOVAR PRÉSTAMO
    // ==========================================
    public bool RenovarPrestamo(int id, DateTime nuevaFechaVencimiento)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE prestamos
            SET fecha_vencimiento = $fecha
            WHERE id = $id
            AND estado = $estado
            AND fecha_devolucion IS NULL;
            """;

        command.Parameters.AddWithValue(
            "$fecha", nuevaFechaVencimiento.ToString("O"));

        command.Parameters.AddWithValue("$id", id);

        command.Parameters.AddWithValue(
            "$estado", EstadoPrestamo.Activo.ToString());

        return command.ExecuteNonQuery() > 0;
    }

    // ==========================================
    // ELIMINAR PRÉSTAMO
    // ==========================================
    public bool EliminarPrestamo(int id)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM prestamos
            WHERE id = $id
            AND fecha_devolucion IS NOT NULL;
            """;

        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    // ==========================================
    // INDICADORES KPI
    // ==========================================
    public int TotalPrestamos()
    {
        return ObtenerConteo("SELECT COUNT(*) FROM prestamos;");
    }

    public int TotalActivos()
    {
        return ObtenerConteo("""
            SELECT COUNT(*)
            FROM prestamos
            WHERE fecha_devolucion IS NULL
            AND fecha_vencimiento >= $hoy;
            """, true);
    }

    public int TotalVencidos()
    {
        return ObtenerConteo("""
            SELECT COUNT(*)
            FROM prestamos
            WHERE fecha_devolucion IS NULL
            AND fecha_vencimiento < $hoy;
            """, true);
    }

    public int TotalDevueltos()
    {
        return ObtenerConteo("""
            SELECT COUNT(*)
            FROM prestamos
            WHERE fecha_devolucion IS NOT NULL;
            """);
    }

    public double PromedioDiasPrestamo()
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT AVG(
                julianday(fecha_devolucion) -
                julianday(fecha_prestamo)
            )
            FROM prestamos
            WHERE fecha_devolucion IS NOT NULL;
            """;

        object? resultado = command.ExecuteScalar();

        return resultado == null || resultado == DBNull.Value
            ? 0
            : Convert.ToDouble(resultado);
    }

    // ==========================================
    // MÉTODOS PRIVADOS DE APOYO
    // ==========================================
    private int ObtenerConteo(string sql, bool incluirHoy = false)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = sql;

        if (incluirHoy)
        {
            command.Parameters.AddWithValue(
                "$hoy", DateTime.Today.ToString("O"));
        }

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private List<Prestamo> ConsultarPrestamos(
        string condicion,
        int? id = null,
        bool usarFecha = false,
        string? estado = null)
    {
        var prestamos = new List<Prestamo>();

        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                p.id AS prestamo_id,
                p.fecha_prestamo,
                p.fecha_vencimiento,
                p.fecha_devolucion,
                p.estado,

                l.id AS libro_id,
                l.titulo,
                l.autor,
                l.isbn,
                l.anio_publicacion,
                l.disponible,

                u.id AS usuario_id,
                u.documento,
                u.nombre,
                u.correo,
                u.telefono,
                u.activo

            FROM prestamos p
            INNER JOIN libros l ON p.libro_id = l.id
            INNER JOIN usuarios u ON p.usuario_id = u.id
            """ + condicion;

        if (id.HasValue)
            command.Parameters.AddWithValue("$id", id.Value);

        if (usarFecha)
        {
            command.Parameters.AddWithValue(
                "$hoy", DateTime.Today.ToString("O"));
        }

        if (estado != null)
            command.Parameters.AddWithValue("$estado", estado);

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            prestamos.Add(MapearPrestamo(reader));
        }

        return prestamos;
    }

    private Prestamo MapearPrestamo(SqliteDataReader reader)
    {
        var libro = new Libro
        {
            Id = Convert.ToInt32(reader["libro_id"]),
            Titulo = reader["titulo"].ToString()!,
            Autor = reader["autor"].ToString()!,
            ISBN = reader["isbn"].ToString()!,
            AnioPublicacion = Convert.ToInt32(reader["anio_publicacion"]),
            Disponible = Convert.ToInt32(reader["disponible"]) == 1
        };

        var usuario = new Usuario
        {
            Id = Convert.ToInt32(reader["usuario_id"]),
            Documento = reader["documento"].ToString()!,
            Nombre = reader["nombre"].ToString()!,
            Correo = reader["correo"].ToString()!,
            Telefono = reader["telefono"].ToString()!,
            Activo = Convert.ToInt32(reader["activo"]) == 1
        };

        return new Prestamo
        {
            Id = Convert.ToInt32(reader["prestamo_id"]),
            Libro = libro,
            Usuario = usuario,

            FechaPrestamo = DateTime.Parse(
                reader["fecha_prestamo"].ToString()!,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind),

            FechaVencimiento = DateTime.Parse(
                reader["fecha_vencimiento"].ToString()!,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind),

            FechaDevolucion = reader["fecha_devolucion"] == DBNull.Value
                ? null
                : DateTime.Parse(
                    reader["fecha_devolucion"].ToString()!,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind),

            Estado = Enum.Parse<EstadoPrestamo>(
                reader["estado"].ToString()!)
        };
    }
}