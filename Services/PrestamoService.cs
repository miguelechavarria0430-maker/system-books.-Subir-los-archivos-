using System;
using System.Collections.Generic;
using System.Linq;
using SystemBooks.Models;
using SystemBooks.Repositories.Interfaces;

namespace SystemBooks.Services;

public class PrestamoService
{
    private readonly IPrestamoRepository _repositorio;

    public PrestamoService(IPrestamoRepository repositorio)
    {
        _repositorio = repositorio
            ?? throw new ArgumentNullException(nameof(repositorio));
    }

    // ==========================================
    // REGISTRAR PRÉSTAMO
    // ==========================================
    public bool RegistrarPrestamo(Prestamo prestamo)
    {
        if (prestamo == null)
            throw new ArgumentNullException(nameof(prestamo));

        if (prestamo.Usuario == null || prestamo.Libro == null)
            throw new ArgumentException(
                "El préstamo debe tener un usuario y un libro.");

        if (!prestamo.Usuario.Activo || !prestamo.Libro.Disponible)
            return false;

        prestamo.Estado = EstadoPrestamo.Activo;
        prestamo.FechaPrestamo = DateTime.Today;

        if (prestamo.FechaVencimiento.Date <= DateTime.Today)
            prestamo.FechaVencimiento = DateTime.Today.AddDays(15);

        return _repositorio.RegistrarPrestamo(prestamo);
    }

    // ==========================================
    // ELIMINAR PRÉSTAMO
    // ==========================================
    public bool EliminarPrestamo(int id)
    {
        Prestamo? prestamo = BuscarPorId(id);

        if (prestamo == null ||
            prestamo.Estado != EstadoPrestamo.Devuelto)
            return false;

        return _repositorio.EliminarPrestamo(id);
    }

    // ==========================================
    // CONSULTAR PRÉSTAMOS
    // ==========================================
    public Prestamo? BuscarPorId(int id)
    {
        return _repositorio.BuscarPorId(id);
    }

    public List<Prestamo> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos();
    }

    public List<Prestamo> BuscarPorUsuario(int usuarioId)
    {
        return _repositorio.BuscarPorUsuario(usuarioId);
    }

    public List<Prestamo> BuscarPorLibro(int libroId)
    {
        return _repositorio.BuscarPorLibro(libroId);
    }

    // ==========================================
    // REGISTRAR DEVOLUCIÓN
    // ==========================================
    public bool RegistrarDevolucion(int id)
    {
        Prestamo? prestamo = BuscarPorId(id);

        if (prestamo == null || prestamo.FechaDevolucion != null)
            return false;

        return _repositorio.RegistrarDevolucion(id, DateTime.Today);
    }

    // ==========================================
    // RENOVAR PRÉSTAMO
    // ==========================================
    public bool RenovarPrestamo(int id, int diasAdicionales)
    {
        if (diasAdicionales <= 0)
            return false;

        Prestamo? prestamo = BuscarPorId(id);

        if (prestamo == null)
            return false;

        if (!prestamo.Renovar(diasAdicionales))
            return false;

        return _repositorio.RenovarPrestamo(
            id,
            prestamo.FechaVencimiento);
    }

    // ==========================================
    // CONSULTAS POR ESTADO
    // ==========================================
    public List<Prestamo> ObtenerActivos()
    {
        return _repositorio.ObtenerActivos();
    }

    public List<Prestamo> ObtenerVencidos()
    {
        return _repositorio.ObtenerVencidos();
    }

    public List<Prestamo> ObtenerDevueltos()
    {
        return _repositorio.ObtenerDevueltos();
    }

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        if (estado == EstadoPrestamo.Vencido)
            return ObtenerVencidos();

        if (estado == EstadoPrestamo.Devuelto)
            return ObtenerDevueltos();

        return ObtenerActivos();
    }

    // ==========================================
    // ESTADÍSTICAS Y KPIs
    // ==========================================
    public int TotalPrestamos()
    {
        return _repositorio.TotalPrestamos();
    }

    public int TotalActivos()
    {
        return _repositorio.TotalActivos();
    }

    public int TotalVencidos()
    {
        return _repositorio.TotalVencidos();
    }

    public int TotalDevueltos()
    {
        return _repositorio.TotalDevueltos();
    }

    public double PromedioDiasPrestamo()
    {
        return _repositorio.PromedioDiasPrestamo();
    }

    // ==========================================
    // ORDENAR PRÉSTAMOS
    // ==========================================
    public List<Prestamo> OrdenarPorFechaVencimiento()
    {
        return _repositorio.OrdenarPorFechaVencimiento();
    }
}