using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Authenticate
{
    public class TokenService
    {
        private readonly string chaveSecreta = "QuackerPasser7903"; // Coloque a sua chave secreta aqui

        public TokenService(string chaveSecreta)
        {
            this.chaveSecreta = chaveSecreta;
        }

        public string GerarToken(int idUsuario)
        {
            var chaveSimetrica = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(chaveSecreta));

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, idUsuario.ToString())
                }),
                Expires = DateTime.UtcNow.AddDays(7), // Defina a expiração do token, se desejar
                SigningCredentials = new SigningCredentials(chaveSimetrica, SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

    }
}