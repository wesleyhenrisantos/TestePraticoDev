using System;
using System.Windows.Forms;
using TestePraticoDevCSharp.Forms;
using TestePraticoDevCSharp.Infra.Services;

namespace TestePraticoDevCSharp
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            Application.Run(new MasterForm());
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            try
            {
                AppServices.Logger.Error("Erro não tratado na UI (ThreadException).", e.Exception);
            }
            catch { }

            MessageBox.Show("Ocorreu um erro inesperado. Consulte o log para mais detalhes.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                var ex = e.ExceptionObject as Exception;
                AppServices.Logger.Error("Erro não tratado no domínio (UnhandledException).", ex);
            }
            catch { }
        }
    }
}
