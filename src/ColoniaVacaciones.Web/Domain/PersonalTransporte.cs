namespace ColoniaVacaciones.Web.Domain;

/// <summary>Chofer o ayudante (misma estructura, distinto rol).</summary>
public class PersonalTransporte
{
    public int Id { get; set; }

    public RolTransporte Rol { get; set; }

    public string Dni { get; set; } = "";

    public string Apellido { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string TelefonoCelular { get; set; } = "";

    public bool Activo { get; set; } = true;
}
