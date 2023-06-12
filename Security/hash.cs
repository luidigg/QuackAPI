using System.Text;
using System.Security.Cryptography;
using Konscious.Security.Cryptography;

namespace Quack.Authenticate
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
                Iterations = 8,
                MemorySize = 1024 * 512 // > VALOR ATUALIZADO
            };

            // Gera o hash
            string hash = Convert.ToBase64String(argon2.GetBytes(32));

            return hash;
        }

        public static bool ValidateArgon2Hash(string senhaCrua, string senhaHash)
        {
            // Extrai o salt gerado pelo algoritmo Argon2
            string salt = senhaHash.Substring(0, 24); // VALORES CONSIDERANDO UM SALT DE TAMANHO FIXO = 16 BYTES
            string hash = senhaHash.Substring(24);

            // Gera o hash novamente usando a senha crua e o salt incluído no valor armazenado
            string hashGerado = GenerateArgon2Hash(senhaCrua, salt);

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