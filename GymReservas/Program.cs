using System;
using System.Windows.Forms;
using GymReservas.UI;

namespace GymReservas
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;   // cerro el login: salir
                }

                var principal = new FrmPrincipal();
                Application.Run(principal);
                if (!principal.CerrarSesionSolicitada) break;            // cerro la ventana: salir
            }
        }
    }
}
