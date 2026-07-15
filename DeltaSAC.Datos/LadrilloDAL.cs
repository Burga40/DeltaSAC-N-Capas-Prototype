// ============================================================================
// CAPA DE DATOS (DAL) - DeltaSAC.Datos
// Archivo: LadrilloDAL.cs
// Descripción: Capa de Acceso a Datos que simula la persistencia mediante
//              colecciones estáticas en memoria (Mocking / Sin Base de Datos).
//              Reemplaza las consultas SQL o Entity Framework por listas en C#.
// Empresa: Delta SAC - Fabricante y Comercializadora de Materiales de Construcción
// ============================================================================

using System.Collections.Generic;
using DeltaSAC.Entidades;

namespace DeltaSAC.Datos
{
    /// <summary>
    /// Data Access Layer (DAL) para la entidad Ladrillo.
    /// Utiliza una lista estática precargada para simular una tabla de base de datos.
    /// Expone métodos de lectura que serán consumidos por la Capa de Negocio (BLL).
    /// </summary>
    public class LadrilloDAL
    {
        // --------------------------------------------------------------------
        // DATOS EN MEMORIA (MOCKING)
        // Simula la tabla "Ladrillos" de una base de datos relacional.
        // Se utiliza 'static' para que los datos persistan durante toda la
        // ejecución de la aplicación, compartidos entre todas las instancias.
        // --------------------------------------------------------------------

        /// <summary>
        /// Colección estática que simula la tabla de ladrillos en la base de datos.
        /// Precargada con el catálogo de productos de Delta SAC.
        /// Nota: El ladrillo "Bloquer 20" tiene stock 0 para demostrar el filtrado
        /// de productos agotados en la capa de negocio.
        /// </summary>
        private static readonly List<Ladrillo> _ladrillos = new List<Ladrillo>
        {
            // Producto 1: Ladrillo King Kong 18 huecos - El más vendido para muros portantes
            new Ladrillo(
                idLadrillo: 1,
                nombre: "King Kong 18 Huecos",
                categoria: "Muros Portantes",
                precioPorMillar: 620.00m,
                stockMillares: 150
            ),

            // Producto 2: Ladrillo Pandereta - Usado para tabiquería y divisiones
            new Ladrillo(
                idLadrillo: 2,
                nombre: "Pandereta Lisa",
                categoria: "Tabiquería",
                precioPorMillar: 480.00m,
                stockMillares: 200
            ),

            // Producto 3: Ladrillo Techo 12 - Para losas aligeradas
            new Ladrillo(
                idLadrillo: 3,
                nombre: "Techo 12",
                categoria: "Techos",
                precioPorMillar: 750.00m,
                stockMillares: 85
            ),

            // Producto 4: Ladrillo Bloquer 20 - AGOTADO (stock = 0)
            // Este registro permite validar la regla de negocio que filtra
            // productos sin stock para la vista del cliente.
            new Ladrillo(
                idLadrillo: 4,
                nombre: "Bloquer 20",
                categoria: "Muros Portantes",
                precioPorMillar: 900.00m,
                stockMillares: 0
            ),

            // Producto 5: Ladrillo King Kong Caravista - Acabado decorativo
            new Ladrillo(
                idLadrillo: 5,
                nombre: "King Kong Caravista",
                categoria: "Revestimiento",
                precioPorMillar: 1100.00m,
                stockMillares: 45
            ),

            // Producto 6: Ladrillo Pandereta Acanalada - Variante con textura
            new Ladrillo(
                idLadrillo: 6,
                nombre: "Pandereta Acanalada",
                categoria: "Tabiquería",
                precioPorMillar: 520.00m,
                stockMillares: 0
            )
        };

        // --------------------------------------------------------------------
        // MÉTODOS DE ACCESO A DATOS
        // --------------------------------------------------------------------

        /// <summary>
        /// Obtiene todos los registros de ladrillos almacenados en memoria.
        /// Equivale a un SELECT * FROM Ladrillos en SQL.
        /// </summary>
        /// <returns>Lista completa de todos los ladrillos del inventario.</returns>
        public List<Ladrillo> ObtenerTodos()
        {
            // Retorna una nueva lista para evitar modificaciones externas
            // a la colección original (principio de encapsulamiento).
            return new List<Ladrillo>(_ladrillos);
        }
    }
}
