using System;
using System.Windows.Forms;

namespace SolarSystemSim
{
    static class Program
    {
        /// <summary>
        /// O ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Habilita estilos visuais modernos para os controles
            Application.EnableVisualStyles();
            
            // Define a renderização de texto padrão
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Inicia o loop de mensagens da aplicação com a nossa classe Form1
            Application.Run(new Form1());
        }
    }
}