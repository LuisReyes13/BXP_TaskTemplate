using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BXP_TaskTemplate.Seguridad
{
    internal static class BXP_Criptografia
    {
        public static string Descifrar(string sTexto)
        {
            if (string.IsNullOrWhiteSpace(sTexto))
                return "";

            try
            {
                var oSeguridad = new BXP_Seguridad.Criptografia();
                return oSeguridad.DesEncriptar(sTexto);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al descifrar valor de configuración.", ex);
            }
        }
    }
}
