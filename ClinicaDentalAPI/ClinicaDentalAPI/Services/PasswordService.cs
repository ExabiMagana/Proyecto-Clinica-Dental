using System.Security.Cryptography;

namespace ClinicaDentalAPI.Services;

public class PasswordService
{
    private const int SaltSize = 16;      // 128 bits
    private const int HashSize = 32;      // 256 bits
    private const int Iterations = 100_000;

    public (byte[] Hash, byte[] Salt) CrearHash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password: password,
            salt: salt,
            iterations: Iterations,
            hashAlgorithm: HashAlgorithmName.SHA256,
            outputLength: HashSize);

        return (hash, salt);
    }

    public bool Verificar(string password, byte[] hashGuardado, byte[] saltGuardado)
    {
        byte[] hashCalculado = Rfc2898DeriveBytes.Pbkdf2(
            password: password,
            salt: saltGuardado,
            iterations: Iterations,
            hashAlgorithm: HashAlgorithmName.SHA256,
            outputLength: HashSize);

        return CryptographicOperations.FixedTimeEquals(hashCalculado, hashGuardado);
    }
}