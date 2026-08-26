using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading.Tasks;
using BXP_TaskTemplate.Core;
using BXP_TaskTemplate.DTO;
using BXP_TaskTemplate.DTO.SAP;
using Sap.Data.Hana;

namespace BXP_TaskTemplate.Infraestructura.SAP
{
    internal sealed class BXP_SapClientDirectoDb : IBXP_SapClient
    {
        private readonly BXP_DTO_DatosConexionSAP oDatos;
        private bool bConectado;

        public BXP_SapClientDirectoDb(BXP_DTO_DatosConexionSAP oDatos)
        {
            this.oDatos = oDatos ?? throw new ArgumentNullException(nameof(oDatos));
        }

        public Task ConnectAsync()
        {
            string sError = ValidarConexion();

            if (!string.IsNullOrWhiteSpace(sError))
                throw new Exception(sError);

            bConectado = true;
            BXP_Global.LogInfo("Conexión directa a BD validada correctamente.");
            return Task.CompletedTask;
        }

        public Task DisconnectAsync()
        {
            bConectado = false;
            return Task.CompletedTask;
        }

        public Task<List<BXP_DTO_SocioNegocio>> ObtenerSociosNegocioProveedoresAsync()
        {
            ValidarSesion();

            string sConsulta = BXP_Consultas.ObtenerSociosNegocioProveedores(oDatos.IsHana);
            DataTable oTabla = EjecutarConsultaTabla(sConsulta, "SociosNegocio");

            List<BXP_DTO_SocioNegocio> oLista = new List<BXP_DTO_SocioNegocio>();

            foreach (DataRow oRow in oTabla.Rows)
            {
                oLista.Add(new BXP_DTO_SocioNegocio
                {
                    CardCode = LeerString(oRow, "CardCode"),
                    CardName = LeerString(oRow, "CardName"),
                    LicTradNum = LeerString(oRow, "LicTradNum"),
                    Phone1 = LeerString(oRow, "Phone1"),
                    EMail = LeerString(oRow, "EMail"),
                    Currency = LeerString(oRow, "Currency"),
                    Balance = LeerDouble(oRow, "Balance"),
                    FrozenFor = LeerString(oRow, "FrozenFor"),
                    ValidFor = LeerString(oRow, "ValidFor")
                });
            }

            return Task.FromResult(oLista);
        }

        public Task<List<BXP_DTO_FacturasAbiertas>> ObtenerFacturasAbiertasAsync()
        {
            ValidarSesion();

            string sConsulta = BXP_Consultas.ObtenerFacturasAbiertas(oDatos.IsHana);
            DataTable oTabla = EjecutarConsultaTabla(sConsulta, "FacturasAbiertas");

            List<BXP_DTO_FacturasAbiertas> oLista = new List<BXP_DTO_FacturasAbiertas>();

            foreach (DataRow oRow in oTabla.Rows)
            {
                double dDocTotal = LeerDouble(oRow, "DocTotal");
                double dPaidToDate = LeerDouble(oRow, "PaidToDate");

                oLista.Add(new BXP_DTO_FacturasAbiertas
                {
                    DocEntry = LeerInt(oRow, "DocEntry"),
                    DocNum = LeerInt(oRow, "DocNum"),
                    CardCode = LeerString(oRow, "CardCode"),
                    CardName = LeerString(oRow, "CardName"),
                    DocDate = LeerFechaYyyyMMdd(oRow, "DocDate"),
                    DocDueDate = LeerFechaYyyyMMdd(oRow, "DocDueDate"),
                    DocCur = LeerString(oRow, "DocCur"),
                    DocTotal = dDocTotal,
                    PaidToDate = dPaidToDate,
                    SaldoPendiente = dDocTotal - dPaidToDate
                });
            }

            return Task.FromResult(oLista);
        }

        private void ValidarSesion()
        {
            if (!bConectado)
                throw new Exception("No existe una conexión BD validada. Debes ejecutar ConnectAsync() primero.");
        }

        private string ValidarConexion()
        {
            IDbConnection oConexion = null;

            try
            {
                ValidarConfiguracionConexion();

                string sCadenaConexion = ConstruirCadenaConexion();
                oConexion = CrearObjetoConexion(sCadenaConexion);
                oConexion.Open();

                return string.Empty;
            }
            catch (HanaException ex)
            {
                return TraducirErrorHana(ex);
            }
            catch (SqlException ex)
            {
                return TraducirErrorSql(ex);
            }
            catch (Exception ex)
            {
                return $"No se pudo validar la conexión a BD: {ex.Message}";
            }
            finally
            {
                if (oConexion != null)
                {
                    if (oConexion.State == ConnectionState.Open)
                        oConexion.Close();

                    oConexion.Dispose();
                }
            }
        }

        private DataTable EjecutarConsultaTabla(string sConsulta, string sNombreTabla)
        {
            IDbConnection oConexion = null;
            IDbDataAdapter oAdaptador = null;

            try
            {
                string sCadenaConexion = ConstruirCadenaConexion();

                oConexion = CrearObjetoConexion(sCadenaConexion);
                oConexion.Open();

                DataSet oDatos = new DataSet();
                oAdaptador = CrearObjetoDataAdapterConsulta(sConsulta, oConexion);
                oAdaptador.SelectCommand.CommandTimeout = 0;
                oAdaptador.Fill(oDatos);

                if (oDatos.Tables.Count == 0)
                    return new DataTable(sNombreTabla);

                oDatos.Tables[0].TableName = sNombreTabla;
                return oDatos.Tables[0];
            }
            catch (Exception ex)
            {
                BXP_Global.LogError($"Error ejecutando consulta directa a BD. Query: {sConsulta}", ex);
                throw;
            }
            finally
            {
                if (oConexion != null)
                {
                    if (oConexion.State == ConnectionState.Open)
                        oConexion.Close();

                    oConexion.Dispose();
                }
            }
        }

        private void ValidarConfiguracionConexion()
        {
            if (string.IsNullOrWhiteSpace(oDatos.Servidor))
                throw new Exception("Config faltante: Servidor");

            if (string.IsNullOrWhiteSpace(oDatos.BaseDatos))
                throw new Exception("Config faltante: BaseDatos");

            if (string.IsNullOrWhiteSpace(oDatos.UsuarioDB))
                throw new Exception("Config faltante: UsuarioDB");

            if (string.IsNullOrWhiteSpace(oDatos.PasswordDB))
                throw new Exception("Config faltante: PasswordDB");
        }

        private string ConstruirCadenaConexion()
        {
            if (oDatos.IsHana)
            {
                return
                    $"Server={oDatos.Servidor};" +
                    $"UserID={oDatos.UsuarioDB};" +
                    $"Password={oDatos.PasswordDB};" +
                    $"Current Schema=\"{oDatos.BaseDatos}\";";
            }

            return
                $"Data Source={oDatos.Servidor};" +
                $"Initial Catalog={oDatos.BaseDatos};" +
                $"User ID={oDatos.UsuarioDB};" +
                $"Password={oDatos.PasswordDB};";
        }

        private IDbConnection CrearObjetoConexion(string sCadenaConexion)
        {
            if (oDatos.IsHana)
                return new HanaConnection(sCadenaConexion);

            return new SqlConnection(sCadenaConexion);
        }

        private IDbDataAdapter CrearObjetoDataAdapterConsulta(string sConsulta, IDbConnection oConexion)
        {
            if (oDatos.IsHana)
                return new HanaDataAdapter(sConsulta, (HanaConnection)oConexion);

            return new SqlDataAdapter(sConsulta, (SqlConnection)oConexion);
        }

        private string TraducirErrorHana(HanaException ex)
        {
            switch (ex.NativeError)
            {
                case 362:
                    return "La base de datos no existe.";
                case 10:
                    return "La contraseña es incorrecta o el usuario no existe.";
                case -10709:
                    return "No es correcto el servidor.";
                default:
                    return $"Error HANA: {ex.Message}";
            }
        }

        private string TraducirErrorSql(SqlException ex)
        {
            switch (ex.Number)
            {
                case 4060:
                    return "La base de datos no existe.";
                case 18456:
                    return "La contraseña es incorrecta o el usuario no existe.";
                case -1:
                case 2:
                    return "No es correcto el servidor.";
                default:
                    return $"Error SQL: {ex.Message}";
            }
        }

        private static string LeerString(DataRow oRow, string sColumna)
        {
            if (!oRow.Table.Columns.Contains(sColumna) || oRow[sColumna] == DBNull.Value)
                return string.Empty;

            return Convert.ToString(oRow[sColumna], CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static int LeerInt(DataRow oRow, string sColumna)
        {
            if (!oRow.Table.Columns.Contains(sColumna) || oRow[sColumna] == DBNull.Value)
                return 0;

            return Convert.ToInt32(oRow[sColumna], CultureInfo.InvariantCulture);
        }

        private static double LeerDouble(DataRow oRow, string sColumna)
        {
            if (!oRow.Table.Columns.Contains(sColumna) || oRow[sColumna] == DBNull.Value)
                return 0;

            return Convert.ToDouble(oRow[sColumna], CultureInfo.InvariantCulture);
        }

        private static string LeerFechaYyyyMMdd(DataRow oRow, string sColumna)
        {
            return BXP_Global.Nz(oRow[sColumna].ToString());
        }

        public void Dispose()
        {
            bConectado = false;
        }
    }
}