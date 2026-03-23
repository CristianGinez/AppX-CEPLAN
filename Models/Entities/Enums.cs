namespace AppX.Models.Entities;

public enum TipoDocumento
{
    DNI = 1,
    CE  = 2   // Carné de Extranjería
}

public enum EstadoUsuario
{
    Activo   = 1,
    Inactivo = 2
}

public enum Sexo
{
    Masculino = 1,
    Femenino  = 2
}

public enum TipoContratacion
{
    CAS       = 1,  // Contrato Administrativo de Servicios
    Nombrado  = 2,  // Régimen 276
    Decreto   = 3,  // Régimen 728
    Locador   = 4,  // Locación de servicios
    SNP       = 5   // Servicios No Personales
}
