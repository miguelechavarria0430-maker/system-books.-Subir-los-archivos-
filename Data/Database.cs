
using Microsoft.Data.Sqlite;

namespace SystemBooks.Data;

/// <summary>
/// Administra la conexión y la inicialización de la base de datos SQLite.
/// </summary>
public static class Database
{
    private static readonly string DatabasePath = GetDatabasePath();

    private static string GetDatabasePath()
    {
        string localAppData = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        string applicationFolder = Path.Combine(
            localAppData, "SystemBooks");

        Directory.CreateDirectory(applicationFolder);

        return Path.Combine(applicationFolder, "biblioteca.db");
    }

    public static SqliteConnection GetConnection()
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        };

        var connection = new SqliteConnection(
            connectionString.ToString());

        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public static void Initialize()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS libros (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                titulo TEXT NOT NULL CHECK (length(trim(titulo)) > 0),
                autor TEXT NOT NULL CHECK (length(trim(autor)) > 0),
                isbn TEXT NOT NULL UNIQUE CHECK (length(trim(isbn)) > 0),
                anio_publicacion INTEGER NOT NULL DEFAULT 0
                    CHECK (anio_publicacion >= 0),
                disponible INTEGER NOT NULL DEFAULT 1
                    CHECK (disponible IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS usuarios (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                documento TEXT NOT NULL UNIQUE
                    CHECK (length(trim(documento)) > 0),
                nombre TEXT NOT NULL CHECK (length(trim(nombre)) > 0),
                correo TEXT NOT NULL CHECK (length(trim(correo)) > 0),
                telefono TEXT NOT NULL CHECK (length(trim(telefono)) > 0),
                activo INTEGER NOT NULL DEFAULT 1
                    CHECK (activo IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS prestamos (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                libro_id INTEGER NOT NULL,
                usuario_id INTEGER NOT NULL,
                fecha_prestamo TEXT NOT NULL,
                fecha_vencimiento TEXT NOT NULL,
                fecha_devolucion TEXT,
                estado TEXT NOT NULL
                    CHECK (estado IN ('Activo', 'Devuelto', 'Vencido')),

                FOREIGN KEY (libro_id)
                    REFERENCES libros(id)
                    ON DELETE RESTRICT,

                FOREIGN KEY (usuario_id)
                    REFERENCES usuarios(id)
                    ON DELETE RESTRICT,

                CHECK (
                    fecha_devolucion IS NULL
                    OR fecha_devolucion >= fecha_prestamo
                )
            ) STRICT;
            """;

        command.ExecuteNonQuery();

        AsegurarColumnaAnio(connection);
        AsegurarColumnaAnioAntiguo(connection);
        SincronizarAnios(connection);
    }

    private static void AsegurarColumnaAnio(
        SqliteConnection connection)
    {
        bool existeColumna = false;

        using (var consulta = connection.CreateCommand())
        {
            consulta.CommandText = "PRAGMA table_info(libros);";

            using var reader = consulta.ExecuteReader();

            while (reader.Read())
            {
                string nombreColumna =
                    reader.GetString(reader.GetOrdinal("name"));

                if (nombreColumna == "anio_publicacion")
                {
                    existeColumna = true;
                    break;
                }
            }
        }

        if (!existeColumna)
        {
            using var alteracion = connection.CreateCommand();

            alteracion.CommandText = """
                ALTER TABLE libros
                ADD COLUMN anio_publicacion INTEGER NOT NULL DEFAULT 0
                CHECK (anio_publicacion >= 0);
                """;

            alteracion.ExecuteNonQuery();
        }
    }

    private static void AsegurarColumnaAnioAntiguo(
        SqliteConnection connection)
    {
        bool existeColumna = false;

        using (var consulta = connection.CreateCommand())
        {
            consulta.CommandText = "PRAGMA table_info(libros);";

            using var reader = consulta.ExecuteReader();

            while (reader.Read())
            {
                string nombreColumna =
                    reader.GetString(reader.GetOrdinal("name"));

                if (nombreColumna == "anio")
                {
                    existeColumna = true;
                    break;
                }
            }
        }

        if (!existeColumna)
        {
            using var alteracion = connection.CreateCommand();

            alteracion.CommandText = """
                ALTER TABLE libros
                ADD COLUMN anio INTEGER NOT NULL DEFAULT 0;
                """;

            alteracion.ExecuteNonQuery();
        }
    }

    private static void SincronizarAnios(
        SqliteConnection connection)
    {
        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE libros
            SET anio_publicacion = anio
            WHERE anio_publicacion = 0 AND anio > 0;

            UPDATE libros
            SET anio = anio_publicacion
            WHERE anio = 0 AND anio_publicacion > 0;
            """;

        command.ExecuteNonQuery();
    }
}
