using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using BXP_TaskTemplate.DTO;

namespace BXP_TaskTemplate
{
    internal static class BXP_Correo
    {
        public static void Enviar(string sAsunto = "", string sMensaje = "", string sArchivoAdjunto = "")
        {
            BXP_DTO_DatosCorreo oDatosCorreo = BXP_Global.oConfiguracion.oDatosCorreo;

            if (oDatosCorreo == null)
                throw new Exception("No se encontró la configuración de correo.");

            if (!oDatosCorreo.Activo)
            {
                BXP_Global.LogInfo("Envío de correo desactivado por configuración.");
                return;
            }

            ValidarConfiguracion(oDatosCorreo);

            string sAsuntoFinal = string.IsNullOrWhiteSpace(sAsunto)
                ? oDatosCorreo.Asunto
                : sAsunto.Trim();

            string sMensajeFinal = string.IsNullOrWhiteSpace(sMensaje)
                ? oDatosCorreo.Mensaje
                : sMensaje.Trim();

            MailMessage oMailMessage = null;
            SmtpClient oSmtpClient = null;

            try
            {
                oMailMessage = new MailMessage();

                if (!string.IsNullOrWhiteSpace(oDatosCorreo.NombreEmisor))
                    oMailMessage.From = new MailAddress(oDatosCorreo.CuentaEmisor, oDatosCorreo.NombreEmisor);
                else
                    oMailMessage.From = new MailAddress(oDatosCorreo.CuentaEmisor);

                AgregarDestinatarios(oMailMessage, oDatosCorreo.Receptor);

                oMailMessage.Subject = sAsuntoFinal;
                oMailMessage.Body = sMensajeFinal;
                oMailMessage.IsBodyHtml = false;

                if (!string.IsNullOrWhiteSpace(sArchivoAdjunto))
                {
                    if (!File.Exists(sArchivoAdjunto))
                        throw new Exception($"No existe el archivo adjunto: {sArchivoAdjunto}");

                    Attachment oAttachment = new Attachment(sArchivoAdjunto);
                    oMailMessage.Attachments.Add(oAttachment);
                }

                oSmtpClient = new SmtpClient(oDatosCorreo.ServidorCorreo, oDatosCorreo.PuertoSMTP);
                oSmtpClient.EnableSsl = oDatosCorreo.ActivaSSL;
                oSmtpClient.Credentials = new NetworkCredential(
                    oDatosCorreo.UsuarioEmisor,
                    oDatosCorreo.Password
                );

                if (oDatosCorreo.TiempoEspera > 0)
                    oSmtpClient.Timeout = oDatosCorreo.TiempoEspera;

                BXP_Global.LogInfo($"Enviando correo a: {oDatosCorreo.Receptor}");
                oSmtpClient.Send(oMailMessage);
                BXP_Global.LogInfo("Correo enviado correctamente.");
            }
            catch (Exception ex)
            {
                BXP_Global.LogError("Error al enviar correo.", ex);
                throw;
            }
            finally
            {
                if (oMailMessage != null)
                    oMailMessage.Dispose();

                if (oSmtpClient != null)
                    oSmtpClient.Dispose();
            }
        }

        private static void ValidarConfiguracion(BXP_DTO_DatosCorreo oDatosCorreo)
        {
            if (string.IsNullOrWhiteSpace(oDatosCorreo.ServidorCorreo))
                throw new Exception("Config faltante: BXP_SMTP_HOST");

            if (oDatosCorreo.PuertoSMTP <= 0)
                throw new Exception("Config inválida: BXP_SMTP_PORT");

            if (string.IsNullOrWhiteSpace(oDatosCorreo.CuentaEmisor))
                throw new Exception("Config faltante: BXP_MAIL_FROM");

            if (string.IsNullOrWhiteSpace(oDatosCorreo.UsuarioEmisor))
                throw new Exception("Config faltante: BXP_SMTP_USER");

            if (string.IsNullOrWhiteSpace(oDatosCorreo.Password))
                throw new Exception("Config faltante: BXP_SMTP_PASSWORD");

            if (string.IsNullOrWhiteSpace(oDatosCorreo.Receptor))
                throw new Exception("Config faltante: BXP_MAIL_TO");
        }

        private static void AgregarDestinatarios(MailMessage oMailMessage, string sReceptores)
        {
            if (string.IsNullOrWhiteSpace(sReceptores))
                throw new Exception("No se especificaron destinatarios.");

            string[] aDestinatarios = sReceptores.Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string sDestino in aDestinatarios)
            {
                string sCorreo = sDestino.Trim();

                if (!string.IsNullOrWhiteSpace(sCorreo))
                    oMailMessage.To.Add(sCorreo);
            }

            if (oMailMessage.To.Count == 0)
                throw new Exception("No se encontraron destinatarios válidos.");
        }
    }
}