namespace Cryzo.Shared.Enums
{
    /// <summary>Roles del sistema — se persisten como claims en el JWT</summary>
    public enum RolUsuario
    {
        SuperAdmin = 1,   // Acceso total a todas las empresas
        AdminEmpresa = 2,   // Administra su propia empresa
        Operador = 3,   // Timbra y cancela CFDIs
        Consultor = 4,   // Solo lectura: busca, descarga, valida
    }
}
