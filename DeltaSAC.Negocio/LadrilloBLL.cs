// ============================================================================
// CAPA DE NEGOCIO (BLL) - DeltaSAC.Negocio
// Archivo: LadrilloBLL.cs
// Descripción: Capa de Lógica de Negocio que implementa las reglas empresariales.
//              Actúa como intermediario entre la Capa de Datos (DAL) y la
//              Capa de Presentación, aplicando filtros y validaciones.
// Empresa: Delta SAC - Fabricante y Comercializadora de Materiales de Construcción
// ============================================================================

using System.Collections.Generic;
using System.Linq;
using DeltaSAC.Entidades;
using DeltaSAC.Datos;

namespace DeltaSAC.Negocio
{
    /// <summary>
    /// Business Logic Layer (BLL) para la gestión de ladrillos.
    /// Consume la DAL y aplica reglas de negocio específicas de Delta SAC
    /// antes de entregar los datos a la capa de presentación.
    /// </summary>
    public class LadrilloBLL
    {
        // --------------------------------------------------------------------
        // DEPENDENCIA: Instancia de la Capa de Datos
        // La BLL depende de la DAL para obtener los datos crudos.
        // En un proyecto más avanzado, se inyectaría mediante IoC/DI.
        // --------------------------------------------------------------------

        /// <summary>
        /// Referencia a la capa de acceso a datos de ladrillos.
        /// </summary>
        private readonly LadrilloDAL _ladrilloDAL;

        // --------------------------------------------------------------------
        // CONSTRUCTOR
        // --------------------------------------------------------------------

        /// <summary>
        /// Inicializa la capa de negocio creando una instancia de la DAL.
        /// En una arquitectura más avanzada, esta dependencia se inyectaría
        /// mediante un contenedor de Inversión de Control (IoC).
        /// </summary>
        public LadrilloBLL()
        {
            _ladrilloDAL = new LadrilloDAL();
        }

        // --------------------------------------------------------------------
        // REGLAS DE NEGOCIO
        // --------------------------------------------------------------------

        /// <summary>
        /// REGLA 1: Obtener el inventario completo de la empresa.
        /// Uso: Panel administrativo interno (empresa.html).
        /// 
        /// Justificación: El personal administrativo necesita ver TODOS los
        /// productos, incluyendo los agotados, para tomar decisiones sobre
        /// planificación de producción y reabastecimiento.
        /// </summary>
        /// <returns>Lista completa de todos los ladrillos del inventario,
        /// incluyendo aquellos con stock igual a 0.</returns>
        public List<Ladrillo> ObtenerInventarioEmpresa()
        {
            // Se retornan todos los registros sin filtrar.
            // La capa de presentación se encargará de resaltar los agotados.
            return _ladrilloDAL.ObtenerTodos();
        }

        /// <summary>
        /// REGLA 2: Obtener el catálogo visible para el cliente.
        /// Uso: Tienda virtual / Catálogo público (cliente.html).
        /// 
        /// Justificación: El cliente final NO debe ver productos que no están
        /// disponibles para la venta. Mostrar productos agotados genera una
        /// mala experiencia de usuario y afecta la imagen de la empresa.
        /// Regla de filtrado: StockMillares > 0
        /// </summary>
        /// <returns>Lista filtrada de ladrillos con stock disponible (mayor a 0).</returns>
        public List<Ladrillo> ObtenerCatalogoCliente()
        {
            // Se obtienen todos los registros de la DAL
            List<Ladrillo> inventarioCompleto = _ladrilloDAL.ObtenerTodos();

            // Se aplica la regla de negocio: filtrar solo productos con stock > 0
            // Utilizamos LINQ para una sintaxis limpia y declarativa
            List<Ladrillo> catalogoDisponible = inventarioCompleto
                .Where(ladrillo => ladrillo.StockMillares > 0)
                .ToList();

            return catalogoDisponible;
        }
    }
}
