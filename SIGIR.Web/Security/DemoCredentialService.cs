using System.Security.Cryptography;
using System.Text;

namespace SIGIR.Web.Security;

// Solo para demo académica. Usuarios fijos en memoria y claves desde variables
// de entorno. En producción usar ASP.NET Core Identity + almacenamiento seguro.
public sealed class DemoCredentialService
{
    private readonly Dictionary<string, (string Role, byte[] Salt, byte[] Hash)> _cuentas =
        new(StringComparer.OrdinalIgnoreCase);

    public DemoCredentialService()
    {
        Add("admin", "Administrador", "SIGIR_ADMIN_PASSWORD");
        Add("vendedor", "Vendedor", "SIGIR_VENDEDOR_PASSWORD");
    }

    private void Add(string user, string role, string variable)
    {
        var password = Environment.GetEnvironmentVariable(variable);
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            throw new InvalidOperationException($"Configurá {variable} con al menos 8 caracteres antes de iniciar SIGIR.");
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 150_000, HashAlgorithmName.SHA256, 32);
        _cuentas[user] = (role, salt, hash);
    }

    public string? Validar(string usuario, string clave)
    {
        if (!_cuentas.TryGetValue(usuario.Trim(), out var cuenta)) return null;
        var hash = Rfc2898DeriveBytes.Pbkdf2(clave, cuenta.Salt, 150_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(hash, cuenta.Hash) ? cuenta.Role : null;
    }
}
