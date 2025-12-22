using proyecto_v1.Modelos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_v1
{
    internal class ConfiguracionApp
    {
        public static string IpServidor { get; private set; }
        public static int PuertoServidor { get; private set; }

        static ConfiguracionApp()
        {
            IpServidor = ConfigurationManager.AppSettings["IpServidor"];
            PuertoServidor = int.Parse(ConfigurationManager.AppSettings["PuertoServidor"]);
        }
    }

    public static class Extensiones
    {
        public static void ActivarDobleBuffer(this DataGridView dgv, bool setting)
        {
            Type dgvType = dgv.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
                BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(dgv, setting, null);
        }
    }

    public static class SesionUsuario
    {
        public static Usuario UsuarioActual { get; private set; }
        public static void IniciarSesion(Usuario usuario)
        {
            UsuarioActual = usuario;
        }
        public static void CerrarSesion()
        {
            UsuarioActual = null;
        }
    }
}
