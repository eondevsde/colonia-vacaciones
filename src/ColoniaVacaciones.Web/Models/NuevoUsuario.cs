namespace ColoniaVacaciones.Web.Models;

public class NuevoUsuario
{
    public string Usuario { get; set; } = "";
    public string Password { get; set; } = "";
    public List<string> Roles { get; set; } = new() { "Cargador" };
    public bool ReflejarExcepcionesEnCaja { get; set; } = true;
}
