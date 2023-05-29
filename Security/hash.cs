using System.Text;
using System.Security.Cryptography;
using Konscious.Security.Cryptography;

namespace Authenticate
{
    public static class HashTool
    {
        private static readonly int SaltSize = 16; //tamanho do salt gerado no algoritmo

        public static string GenerateArgon2Hash(string input, string salt)
        {
            byte[] saltBytes = Encoding.UTF8.GetBytes(salt);

            // Configuração do Argon2
            Argon2id argon2 = new Argon2id(Encoding.UTF8.GetBytes(input))
            {
                Salt = saltBytes,
                DegreeOfParallelism = 4, //threads do processador usados
                Iterations = 12,
                MemorySize = 1024 * 1024 * 512 // 512MB de memória
            };

            // Gera o hash
            string hash = Convert.ToBase64String(argon2.GetBytes(32));

            return hash;
        }

        public static bool ValidateArgon2Hash(string senhaCrua, string senhaHash)
        {
            // Extrai o hash gerado pelo algoritmo Argon2
            string hash = senhaHash.Substring(0, 24); // VALORES CONSIDERANDO UM SALT DE TAMANHO FIXO = 16 BYTES

            // Gera o hash novamente usando a senha crua e o salt incluído no valor armazenado
            string hashGerado = GenerateArgon2Hash(senhaCrua, senhaHash);

            // Compara os hashes gerados
            return hash.Equals(hashGerado);
        }

        public static string GerarSalt()
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] salt = new byte[SaltSize];
                rng.GetNonZeroBytes(salt);
                return Convert.ToBase64String(salt);
            }
        }

    }

}