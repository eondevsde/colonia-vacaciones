namespace ColoniaVacaciones.Web.Domain;

/// <summary>Familia de la excepción, para poder agrupar las estadísticas.</summary>
public enum CategoriaExcepcion { Cobro = 0, Edad = 1 }

/// <summary>
/// Catálogo parametrizable de tipos de excepción (beca, sin costo, convenio, edad...).
/// Sirve para clasificar igual todas las excepciones y poder sacar estadísticas de recaudación.
/// </summary>
public class TipoExcepcionCatalogo
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public CategoriaExcepcion Categoria { get; set; } = CategoriaExcepcion.Cobro;

    public bool Activo { get; set; } = true;
}
