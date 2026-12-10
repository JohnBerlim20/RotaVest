using Isopoh.Cryptography.Argon2;

namespace RotaVest.Services
{
    public class PasswordService
    {
        public string GerarHash(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new ArgumentException("A senha não pode estar vazia.", nameof(senha));
            }

            return Argon2.Hash(senha);
        }

        public bool VerificarSenha(string senhaInformada, string hashArmazenado)
        {
            if (string.IsNullOrWhiteSpace(senhaInformada) ||
                string.IsNullOrWhiteSpace(hashArmazenado))
            {
                return false;
            }

            return Argon2.Verify(hashArmazenado, senhaInformada);
        }
    }
}
