using System;
using System.Collections.Generic;
using SystemBooks.Models;

namespace SystemBooks.Repositories.Interfaces;

public interface IPrestamoRepository
{
    // Registrar un préstamo y actualizar la disponibilidad del libro.
    bool RegistrarPrestamo(Prestamo prestamo);

    // Consultar préstamos.
    List<Prestamo> ObtenerTodos();
    Prestamo? BuscarPorId(int id);
    List<Prestamo> BuscarPorUsuario(int usuarioId);
    List<Prestamo> BuscarPorLibro(int libroId);

    // Actualizar préstamos.
    bool RegistrarDevolucion(int id, DateTime fechaDevolucion);
    bool RenovarPrestamo(int id, DateTime nuevaFechaVencimiento);

    // Eliminar préstamos.
    bool EliminarPrestamo(int id);

    // Consultas por estado.
    List<Prestamo> ObtenerActivos();
    List<Prestamo> ObtenerVencidos();
    List<Prestamo> ObtenerDevueltos();
    List<Prestamo> BuscarPorEstado(EstadoPrestamo estado);

    // Ordenamientos.
    List<Prestamo> OrdenarPorFechaVencimiento();

    // Indicadores (KPIs).
    int TotalPrestamos();
    int TotalActivos();
    int TotalVencidos();
    int TotalDevueltos();
    double PromedioDiasPrestamo();
}