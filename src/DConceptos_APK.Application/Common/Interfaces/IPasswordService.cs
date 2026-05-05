namespace DConceptos_APK.Application.Common.Interfaces;


public interface IPasswordService
{
    /// <summary>
    /// Hashea una contraseña de forma segura.
    /// </summary>
    /// <param name="password">Contraseña en texto plano</param>
    /// <returns>Hash de la contraseña</returns>
    string HashPassword( string password);

    /// <summary>
    /// Verifica si una contraseña coincide con el hash almacenado.
    /// </summary>
    /// <param name="hashedPassword">Hash almacenado en la base de datos</param>
    /// <param name="providedPassword">Contraseña proporcionada por el usuario</param>
    /// <returns>True si la contraseña es correcta, False en caso contrario</returns>
    bool VerifyPassword( string hashedPassword, string providedPassword);
}
