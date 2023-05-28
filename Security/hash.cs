using System.Text;
using System.Security.Cryptography;
using Konscious.Security.Cryptography;

namespace Authenticate
{
    public static class HashTool
    {
        public static string GenerateArgon2Hash(string input, byte[] salt) // valor padrão é de 32 bytes
        {
            // Configuração do Argon2
            Argon2id argon2 = new Argon2id(Encoding.UTF8.GetBytes(input))
            {
                Salt = salt,
                DegreeOfParallelism = 4, //threads do processador usados
                Iterations = 12,
                MemorySize = 1024 * 1024 * 512 // 512MB de memória
            };

            // Gera o hash
            byte[] hash = argon2.GetBytes(SS);

            // Concatena o hash com o salt > formato = [SALT_HASH]
            string saltedHash = ConvertToString(salt.Concat(hash).ToArray());

            return saltedHash;
        }

        public static bool ValidateArgon2Hash(string senhaCrua, string senhaHash)
        {
            // Decodifica a senha hasheada para obter o salt e o hash
            byte[] saltedHashBytes = Convert.FromBase64String(senhaHash);
            byte[] salt = new byte[32]; // Tamanho do salt
            byte[] hash = new byte[saltedHashBytes.Length - salt.Length];

            Buffer.BlockCopy(saltedHashBytes, 0, salt, 0, salt.Length);
            Buffer.BlockCopy(saltedHashBytes, salt.Length, hash, 0, hash.Length);

            // Gera o hash novamente usando a senha crua e o salt extraído
            string hashGerado = GenerateArgon2Hash(senhaCrua, salt);

            // Compara os hashes gerados
            return senhaHash.Equals(hashGerado);
        }

        private static byte[] GerarSalt()
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] salt = new byte[32];
                rng.GetNonZeroBytes(salt);
                return salt;
            }
        }

        private static string ConvertToString(byte[] bytes)
        {
            string result = Encoding.UTF8.GetString(bytes);
            return result;
        }

        private static int SS = 32; // Tamanho padrão do salt

    }

}