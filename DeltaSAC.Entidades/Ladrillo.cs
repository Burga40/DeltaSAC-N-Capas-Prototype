// ============================================================================
// CAPA DE ENTIDADES - DeltaSAC.Entidades
// Archivo: Ladrillo.cs
// Descripción: Clase de entidad que representa un producto tipo ladrillo.
//              Define la estructura de datos del dominio de negocio.
// Empresa: Delta SAC - Fabricante y Comercializadora de Materiales de Construcción
// ============================================================================

namespace DeltaSAC.Entidades
{
    /// <summary>
    /// Entidad que representa un ladrillo dentro del catálogo de productos
    /// de la empresa Delta SAC. Contiene las propiedades esenciales para
    /// gestionar el inventario y la comercialización.
    /// </summary>
    public class Ladrillo
    {
        // --------------------------------------------------------------------
        // PROPIEDADES
        // --------------------------------------------------------------------

        /// <summary>
        /// Identificador único del ladrillo en el sistema.
        /// </summary>
        public int IdLadrillo { get; set; }

        /// <summary>
        /// Nombre comercial del ladrillo (ej. King Kong, Pandereta, Techo 12).
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Categoría de uso del ladrillo (ej. Muros, Techos, Revestimiento).
        /// Permite clasificar los productos para filtrados y reportes.
        /// </summary>
        public string Categoria { get; set; }

        /// <summary>
        /// Precio de venta por millar de unidades, expresado en Soles (S/).
        /// Se utiliza el tipo decimal para precisión monetaria.
        /// </summary>
        public decimal PrecioPorMillar { get; set; }

        /// <summary>
        /// Cantidad disponible en almacén, medida en millares.
        /// Un valor de 0 indica que el producto está agotado y requiere producción.
        /// </summary>
        public int StockMillares { get; set; }

        // --------------------------------------------------------------------
        // CONSTRUCTOR POR DEFECTO
        // --------------------------------------------------------------------

        /// <summary>
        /// Constructor vacío requerido para la serialización y el mapeo de datos.
        /// </summary>
        public Ladrillo() { }

        // --------------------------------------------------------------------
        // CONSTRUCTOR CON PARÁMETROS
        // --------------------------------------------------------------------

        /// <summary>
        /// Constructor que inicializa todas las propiedades del ladrillo.
        /// Facilita la creación de instancias con datos precargados (mocking).
        /// </summary>
        /// <param name="idLadrillo">Identificador único.</param>
        /// <param name="nombre">Nombre comercial del producto.</param>
        /// <param name="categoria">Categoría de clasificación.</param>
        /// <param name="precioPorMillar">Precio por millar en Soles.</param>
        /// <param name="stockMillares">Stock disponible en millares.</param>
        public Ladrillo(int idLadrillo, string nombre, string categoria,
                        decimal precioPorMillar, int stockMillares)
        {
            IdLadrillo = idLadrillo;
            Nombre = nombre;
            Categoria = categoria;
            PrecioPorMillar = precioPorMillar;
            StockMillares = stockMillares;
        }
    }
}
