namespace TestePraticoDevCSharp.Infra.Session
{
    public static class UserSession
    {
        public static int? UsuarioId { get; private set; }
        public static string UsuarioNome { get; private set; }

        public static bool IsAuthenticated
        {
            get { return UsuarioId.HasValue; }
        }

        public static void Authenticate(int usuarioId, string usuarioNome)
        {
            UsuarioId = usuarioId;
            UsuarioNome = usuarioNome;
        }

        public static void SignOut()
        {
            UsuarioId = null;
            UsuarioNome = null;
        }
    }
}
