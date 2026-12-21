using Microsoft.AspNetCore.Identity;

namespace ColoniaVacaciones.Web.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Define si las excepciones económicas cobradas por un usuario
    /// ComisionDirectiva se reflejan en su caja general.
    /// </summary>
    public bool ReflejarExcepcionesEnCaja { get; set; } = true;
}
