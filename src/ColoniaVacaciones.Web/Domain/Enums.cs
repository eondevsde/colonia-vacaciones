namespace ColoniaVacaciones.Web.Domain;

public enum EstadoEvento { Borrador = 0, Abierto = 1, Cerrado = 2 }

public enum EstadoContingente { Activo = 1, Inactivo = 0 }

public enum EstadoInscripcion { Pendiente = 0, Confirmada = 1, Cancelada = 2, ListaEspera = 3 }

/// <summary>Estado del pago de la inscripción: se puede inscribir sin haber pagado.</summary>
public enum EstadoPago { Pendiente = 0, Pagado = 1 }

public enum TipoSujetoExcepcion { Socio = 0, Particular = 1 }

public enum OrigenNino { Socio = 0, Particular = 1 }

public enum RolTransporte { Chofer = 0, Ayudante = 1 }
