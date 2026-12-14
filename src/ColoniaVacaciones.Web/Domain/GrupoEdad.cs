namespace ColoniaVacaciones.Web.Domain;

/// <summary>Grupo de edad de la colonia (ej. 4/5, 6/7, 8/9, 10/11/12).</summary>
public class GrupoEdad
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    public int EdadMin { get; set; }

    public int EdadMax { get; set; }

    public int Orden { get; set; }

    public bool Activo { get; set; } = true;
}
