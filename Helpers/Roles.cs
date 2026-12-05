namespace API.Helpers
{
    // Nombres de rol tal como están en la tabla rol (producción: Administrador,
    // Odontologo, Secretaria). Lo nuevo compara contra estas constantes, no contra
    // texto suelto. Misma lista en el frontend: src/app/shared/roles.ts.
    public static class Roles
    {
        public const string Administrador = "Administrador";
        public const string Odontologo    = "Odontologo";
        public const string OdontologoConTilde = "Odontólogo";
        public const string Secretaria    = "Secretaria";

        // P20 (S-025): quién ve, escribe y borra notas personales del paciente.
        // Decisión por defecto mientras el doctor responde la pregunta 35.
        public static readonly string[] NotasPersonales = { Administrador, Odontologo, OdontologoConTilde };

        public static bool Es(string? rol, params string[] permitidos)
            => rol is not null && permitidos.Any(p => p.Equals(rol.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
