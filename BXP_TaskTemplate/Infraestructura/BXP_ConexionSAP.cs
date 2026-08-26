using System;
using BXP_TaskTemplate.DTO;
using SAPbobsCOM;

namespace BXP_TaskTemplate
{
    internal static class BXP_ConexionSAP
    {
        public static Company Conectar(BXP_DTO_DatosConexionSAP oDatos)
        {

            Company oCompany = new Company();

            if (string.IsNullOrWhiteSpace(oDatos.Servidor)) throw new Exception("Config faltante: BXP_DI_Server");
            if (string.IsNullOrWhiteSpace(oDatos.BaseDatos)) throw new Exception("Config faltante: BXP_DI_CompanyDB");
            if (string.IsNullOrWhiteSpace(oDatos.UsuarioSAP)) throw new Exception("Config faltante: BXP_DI_User");
            if (string.IsNullOrWhiteSpace(oDatos.PasswordSAP)) throw new Exception("Config faltante: BXP_DI_Password");
            if (string.IsNullOrWhiteSpace(oDatos.UsuarioDB)) throw new Exception("Config faltante: BXP_DI_DbUser");
            if (string.IsNullOrWhiteSpace(oDatos.PasswordDB)) throw new Exception("Config faltante: BXP_DI_DbPassword");

            oCompany.DbServerType = oDatos.IsHana
                ? BoDataServerTypes.dst_HANADB
                : BoDataServerTypes.dst_MSSQL2019;

            oCompany.Server = oDatos.Servidor;
            oCompany.CompanyDB = oDatos.BaseDatos;
            oCompany.UserName = oDatos.UsuarioSAP;
            oCompany.Password = oDatos.PasswordSAP;
            oCompany.DbUserName = oDatos.UsuarioDB;
            oCompany.DbPassword = oDatos.PasswordDB;

            int iResultado = oCompany.Connect();

            if (iResultado != 0)
            {
                oCompany.GetLastError(out int iErrorCode, out string sErrorMensaje);
                throw new Exception($"DI Connect error: {iErrorCode} - {sErrorMensaje}");
            }

            return oCompany;
        }

        public static void Desconectar(Company oCompany)
        {
            try
            {
                if (oCompany != null && oCompany.Connected)
                {
                    oCompany.Disconnect();
                    BXP_Global.LogInfo("Conexión SAP cerrada.");
                }
            }
            catch (Exception ex)
            {
                BXP_Global.LogWarn($"No se pudo cerrar la conexión SAP: {ex.Message}");
            }
        }
    }
}