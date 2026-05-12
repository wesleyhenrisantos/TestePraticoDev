using System;
using TestePraticoDevCSharp.Data.Repositories;
using TestePraticoDevCSharp.Domain.Exceptions;
using TestePraticoDevCSharp.Infra.Services;
using TestePraticoDevCSharp.Infra.Session;
using TestePraticoDevCSharp.Services.Security;

namespace TestePraticoDevCSharp.Services.Auth
{
    public sealed class AuthService
    {
        private readonly UsuarioRepository _usuarioRepository;

        public AuthService()
        {
            _usuarioRepository = new UsuarioRepository();
        }

        public void Login(string login, string senha)
        {
            if (string.IsNullOrWhiteSpace(login)) throw new BusinessException("Informe o login.");
            if (string.IsNullOrWhiteSpace(senha)) throw new BusinessException("Informe a senha.");

            using (var conn = AppServices.ConnectionFactory.Create())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    var usuario = _usuarioRepository.GetByLogin(conn, tx, login);
                    if (usuario == null || !usuario.Ativo)
                    {
                        throw new BusinessException("Usuário ou senha inválidos.");
                    }

                    var senhaHash = PasswordHasher.Sha256(senha);
                    if (!string.Equals(usuario.SenhaHash, senhaHash, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new BusinessException("Usuário ou senha inválidos.");
                    }

                    UserSession.Authenticate(usuario.Id, usuario.Nome);

                    tx.Commit();
                }
            }
        }
    }
}
