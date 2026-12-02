
using System;
using System.Collections.Generic;
using System.Linq;
using SystemBooks.Repositories.Interfaces;
using SystemBooks.Models;
using SystemBooks.Services;

namespace SystemBooks;

internal sealed class DemoLibroRepository : ILibroRepository
{
    private readonly List<Libro> libros = new();
    private int siguienteId = 1;

    public int Agregar(Libro libro)
    {
        libro.Id = siguienteId++;
        libros.Add(libro);
        return libro.Id;
    }

    public bool Actualizar(Libro libro)
    {
        int indice = libros.FindIndex(l => l.Id == libro.Id);
        if (indice < 0) return false;
        libros[indice] = libro;
        return true;
    }

    public bool Eliminar(int id)
    {
        Libro? libro = BuscarPorId(id);
        return libro != null && libro.Disponible && libros.Remove(libro);
    }

    public List<Libro> ObtenerTodos() => libros.ToList();

    public List<Libro> ObtenerDisponibles() =>
        libros.Where(l => l.Disponible).ToList();

    public List<Libro> ObtenerPrestados() =>
        libros.Where(l => !l.Disponible).ToList();

    public Libro? BuscarPorId(int id) =>
        libros.FirstOrDefault(l => l.Id == id);

    public Libro? BuscarPorISBN(string isbn) =>
        libros.FirstOrDefault(l =>
            l.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase));

    public List<Libro> BuscarPorTitulo(string titulo) =>
        libros.Where(l => l.Titulo.Contains(
            titulo, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Libro> BuscarPorAutor(string autor) =>
        libros.Where(l => l.Autor.Contains(
            autor, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Libro> OrdenarPorTitulo() =>
        libros.OrderBy(l => l.Titulo).ToList();

    public int TotalLibros() => libros.Count;

    public int TotalDisponibles() =>
        libros.Count(l => l.Disponible);

    public int TotalPrestados() =>
        libros.Count(l => !l.Disponible);
}

internal sealed class DemoUsuarioRepository : IUsuarioRepository
{
    private readonly List<Usuario> usuarios = new();
    private int siguienteId = 1;

    public int Agregar(Usuario usuario)
    {
        usuario.Id = siguienteId++;
        usuarios.Add(usuario);
        return usuario.Id;
    }

    public bool Actualizar(Usuario usuario)
    {
        int indice = usuarios.FindIndex(u => u.Id == usuario.Id);
        if (indice < 0) return false;
        usuarios[indice] = usuario;
        return true;
    }

    public bool Eliminar(int id)
    {
        Usuario? usuario = BuscarPorId(id);
        return usuario != null && usuarios.Remove(usuario);
    }

    public List<Usuario> ObtenerTodos() => usuarios.ToList();

    public Usuario? BuscarPorId(int id) =>
        usuarios.FirstOrDefault(u => u.Id == id);

    public List<Usuario> BuscarPorNombre(string nombre) =>
        usuarios.Where(u => u.Nombre.Contains(
            nombre, StringComparison.OrdinalIgnoreCase)).ToList();

    public List<Usuario> OrdenarPorNombre() =>
        usuarios.OrderBy(u => u.Nombre).ToList();

    public int TotalUsuarios() => usuarios.Count;

    public int TotalActivos() =>
        usuarios.Count(u => u.Activo);

    public int TotalInactivos() =>
        usuarios.Count(u => !u.Activo);
}

internal sealed class DemoPrestamoRepository : IPrestamoRepository
{
    private readonly List<Prestamo> prestamos = new();
    private int siguienteId = 1;

    public bool RegistrarPrestamo(Prestamo prestamo)
    {
        if (prestamo == null ||
            prestamo.Libro == null ||
            prestamo.Usuario == null ||
            !prestamo.Libro.Disponible ||
            !prestamo.Usuario.Activo)
            return false;

        prestamo.Id = siguienteId++;
        prestamo.Estado = EstadoPrestamo.Activo;
        prestamo.Libro.Disponible = false;

        prestamos.Add(prestamo);
        return true;
    }

    public List<Prestamo> ObtenerTodos() =>
        prestamos.ToList();

    public Prestamo? BuscarPorId(int id) =>
        prestamos.FirstOrDefault(p => p.Id == id);

    public List<Prestamo> BuscarPorUsuario(int usuarioId) =>
        prestamos.Where(p => p.Usuario.Id == usuarioId).ToList();

    public List<Prestamo> BuscarPorLibro(int libroId) =>
        prestamos.Where(p => p.Libro.Id == libroId).ToList();

    public bool RegistrarDevolucion(int id, DateTime fechaDevolucion)
    {
        Prestamo? prestamo = BuscarPorId(id);

        if (prestamo == null ||
            !prestamo.RegistrarDevolucion(fechaDevolucion))
            return false;

        prestamo.Libro.Disponible = true;
        return true;
    }

    public bool RenovarPrestamo(int id, DateTime nuevaFechaVencimiento)
    {
        Prestamo? prestamo = BuscarPorId(id);

        if (prestamo == null ||
            prestamo.Estado != EstadoPrestamo.Activo ||
            prestamo.FechaDevolucion != null)
            return false;

        prestamo.FechaVencimiento = nuevaFechaVencimiento;
        return true;
    }

    public bool EliminarPrestamo(int id)
    {
        Prestamo? prestamo = BuscarPorId(id);

        return prestamo != null && prestamos.Remove(prestamo);
    }

    public List<Prestamo> ObtenerActivos() =>
        prestamos.Where(p =>
            p.Estado == EstadoPrestamo.Activo &&
            !p.EstaVencido()).ToList();

    public List<Prestamo> ObtenerVencidos() =>
        prestamos.Where(p => p.EstaVencido()).ToList();

    public List<Prestamo> ObtenerDevueltos() =>
        prestamos.Where(p =>
            p.Estado == EstadoPrestamo.Devuelto).ToList();

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado) =>
        estado == EstadoPrestamo.Vencido
            ? ObtenerVencidos()
            : estado == EstadoPrestamo.Devuelto
                ? ObtenerDevueltos()
                : ObtenerActivos();

    public List<Prestamo> OrdenarPorFechaVencimiento() =>
        prestamos.OrderBy(p => p.FechaVencimiento).ToList();

    public int TotalPrestamos() =>
        prestamos.Count;

    public int TotalActivos() =>
        ObtenerActivos().Count;

    public int TotalVencidos() =>
        ObtenerVencidos().Count;

    public int TotalDevueltos() =>
        ObtenerDevueltos().Count;

    public double PromedioDiasPrestamo() =>
        prestamos.Count == 0
            ? 0
            : prestamos.Average(p => p.DiasTranscurridos());
}

public static class DemoServicios
{
    public static void Ejecutar()
    {
        LibroService libroService =
            new LibroService(new DemoLibroRepository());

        UsuarioService usuarioService =
            new UsuarioService(new DemoUsuarioRepository());

        PrestamoService prestamoService =
            new PrestamoService(new DemoPrestamoRepository());

        // ---------- 1. DATOS DE PRUEBA ----------
        Titulo("1. CREAR SERVICIOS Y AGREGAR DATOS DE PRUEBA");

        Libro l1 = new Libro(1, "Cien años de soledad", "Gabriel García Márquez", "978-0307474728", 1967);
        Libro l2 = new Libro(2, "El coronel no tiene quien le escriba", "Gabriel García Márquez", "978-0060753610", 1961);
        Libro l3 = new Libro(3, "Rayuela", "Julio Cortázar", "978-8437604572", 1963);
        Libro l4 = new Libro(4, "Don Quijote de la Mancha", "Miguel de Cervantes", "978-8420412146", 1605);

        libroService.AgregarLibro(l1);
        libroService.AgregarLibro(l2);
        libroService.AgregarLibro(l3);
        libroService.AgregarLibro(l4);

        Usuario u1 = new Usuario(1, "Luis Gómez", "luis@correo.com", "3004445566");
        Usuario u2 = new Usuario(2, "Ana Pérez", "ana@correo.com", "3001112233");
        Usuario u3 = new Usuario(3, "Carlos Ruiz", "carlos@correo.com", "3007778899");

        u3.CambiarEstado(false);

        usuarioService.AgregarUsuario(u1);
        usuarioService.AgregarUsuario(u2);
        usuarioService.AgregarUsuario(u3);

        Prestamo p1 = new Prestamo(0, l1, u1, DateTime.Today, DateTime.Today.AddDays(30));
        Prestamo p2 = new Prestamo(0, l3, u2, DateTime.Today, DateTime.Today.AddDays(5));
        Prestamo p3 = new Prestamo(0, l2, u3, DateTime.Today, DateTime.Today.AddDays(10));

        Console.WriteLine($"Préstamo 1 (Luis, Cien años...) registrado: {prestamoService.RegistrarPrestamo(p1)}");
        Console.WriteLine($"Préstamo 2 (Ana, Rayuela) registrado: {prestamoService.RegistrarPrestamo(p2)}");
        Console.WriteLine($"Préstamo 3 (Carlos inactivo) registrado: {prestamoService.RegistrarPrestamo(p3)} <- rechazado por usuario inactivo");
        Console.WriteLine($"Devolución del préstamo {p2.Id}: {prestamoService.RegistrarDevolucion(p2.Id)}");

        Mostrar("Libros en el orden en que se agregaron", libroService.ObtenerTodos());
        Mostrar("Usuarios en el orden en que se agregaron", usuarioService.ObtenerTodos());
        Mostrar("Préstamos en el orden en que se agregaron", prestamoService.ObtenerTodos());

        // ---------- 2. BÚSQUEDAS ----------
        Titulo("2. BÚSQUEDAS");

        Mostrar("Libros por título que contenga 'soledad'", libroService.BuscarPorTitulo("soledad"));
        Mostrar("Libros por autor que contenga 'márquez'", libroService.BuscarPorAutor("márquez"));

        Console.WriteLine();
        Console.WriteLine($"Libro por ISBN 978-8437604572: {libroService.BuscarPorISBN("978-8437604572")}");

        Mostrar("Usuarios por nombre que contenga 'ana'", usuarioService.BuscarPorNombre("ana"));

        Console.WriteLine();
        Console.WriteLine($"Usuario por ID 1: {usuarioService.BuscarPorId(1)}");

        Mostrar("Préstamos con estado Activo", prestamoService.BuscarPorEstado(EstadoPrestamo.Activo));
        Mostrar("Préstamos con estado Devuelto", prestamoService.BuscarPorEstado(EstadoPrestamo.Devuelto));

        // ---------- 3. ORDENACIONES ----------
        Titulo("3. ORDENACIONES");

        Mostrar("Libros ordenados por título (A-Z)", libroService.OrdenarPorTitulo());
        Mostrar("Usuarios ordenados por nombre (A-Z)", usuarioService.OrdenarPorNombre());
        Mostrar("Préstamos ordenados por fecha de vencimiento", prestamoService.OrdenarPorFechaVencimiento());

        // ---------- 4. KPIs ----------
        Titulo("4. ESTADÍSTICAS (KPIs)");

        Console.WriteLine("--- LibroService ---");
        Console.WriteLine($"Total de libros: {libroService.TotalLibros()}");
        Console.WriteLine($"Disponibles: {libroService.TotalDisponibles()} | Prestados: {libroService.TotalPrestados()}");

        Console.WriteLine();
        Console.WriteLine("--- UsuarioService ---");
        Console.WriteLine($"Total de usuarios: {usuarioService.TotalUsuarios()}");
        Console.WriteLine($"Activos: {usuarioService.TotalActivos()} | Inactivos: {usuarioService.TotalInactivos()}");

        Console.WriteLine();
        Console.WriteLine("--- PrestamoService ---");
        Console.WriteLine($"Total de préstamos: {prestamoService.TotalPrestamos()}");
        Console.WriteLine($"Activos: {prestamoService.TotalActivos()}");
        Console.WriteLine($"Vencidos: {prestamoService.TotalVencidos()}");
        Console.WriteLine($"Devueltos: {prestamoService.TotalDevueltos()}");
        Console.WriteLine($"Promedio de días de préstamo: {prestamoService.PromedioDiasPrestamo():F1}");
    }

    private static void Titulo(string texto)
    {
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine(texto);
        Console.WriteLine("==================================================");
    }

    private static void Mostrar<T>(string titulo, List<T> elementos)
    {
        Console.WriteLine();
        Console.WriteLine($"> {titulo}:");

        if (elementos.Count == 0)
        {
            Console.WriteLine("  (sin resultados)");
            return;
        }

        foreach (T elemento in elementos)
            Console.WriteLine($"  {elemento}");
    }
}
