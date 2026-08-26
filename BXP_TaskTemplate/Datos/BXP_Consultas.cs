using System.Text;

namespace BXP_TaskTemplate
{
    internal static class BXP_Consultas
    {
        public static string ObtenerSociosNegocioProveedores(bool bIsHana)
        {
            StringBuilder oSql = new StringBuilder();

            if (bIsHana)
            {
                oSql.AppendLine("SELECT ");
                oSql.AppendLine("  T0.\"CardCode\" AS \"CardCode\", ");
                oSql.AppendLine("  T0.\"CardName\" AS \"CardName\", ");
                oSql.AppendLine("  COALESCE(T0.\"LicTradNum\", '') AS \"LicTradNum\", ");
                oSql.AppendLine("  COALESCE(T0.\"Phone1\", '') AS \"Phone1\", ");
                oSql.AppendLine("  COALESCE(T0.\"E_Mail\", '') AS \"EMail\", ");
                oSql.AppendLine("  COALESCE(T0.\"Currency\", '') AS \"Currency\", ");
                oSql.AppendLine("  COALESCE(T0.\"Balance\", 0) AS \"Balance\", ");
                oSql.AppendLine("  COALESCE(T0.\"FrozenFor\", 'N') AS \"FrozenFor\", ");
                oSql.AppendLine("  COALESCE(T0.\"validFor\", 'N') AS \"ValidFor\" ");
                oSql.AppendLine("FROM OCRD T0 ");
                oSql.AppendLine("WHERE T0.\"CardType\" = 'S' ");
                oSql.AppendLine("ORDER BY T0.\"CardCode\" ");
            }
            else
            {
                oSql.AppendLine("SELECT ");
                oSql.AppendLine("  T0.[CardCode] AS [CardCode], ");
                oSql.AppendLine("  T0.[CardName] AS [CardName], ");
                oSql.AppendLine("  ISNULL(T0.[LicTradNum], '') AS [LicTradNum], ");
                oSql.AppendLine("  ISNULL(T0.[Phone1], '') AS [Phone1], ");
                oSql.AppendLine("  ISNULL(T0.[E_Mail], '') AS [EMail], ");
                oSql.AppendLine("  ISNULL(T0.[Currency], '') AS [Currency], ");
                oSql.AppendLine("  ISNULL(T0.[Balance], 0) AS [Balance], ");
                oSql.AppendLine("  ISNULL(T0.[FrozenFor], 'N') AS [FrozenFor], ");
                oSql.AppendLine("  ISNULL(T0.[validFor], 'N') AS [ValidFor] ");
                oSql.AppendLine("FROM OCRD T0 ");
                oSql.AppendLine("WHERE T0.[CardType] = 'S' ");
                oSql.AppendLine("ORDER BY T0.[CardCode] ");
            }

            return oSql.ToString();
        }

        public static string ObtenerFacturasAbiertas(bool bIsHana)
        {
            StringBuilder oSql = new StringBuilder();

            if (bIsHana)
            {
                oSql.AppendLine("SELECT ");
                oSql.AppendLine("  T0.\"DocEntry\" AS \"DocEntry\", ");
                oSql.AppendLine("  T0.\"DocNum\" AS \"DocNum\", ");
                oSql.AppendLine("  T0.\"CardCode\" AS \"CardCode\", ");
                oSql.AppendLine("  T0.\"CardName\" AS \"CardName\", ");
                oSql.AppendLine("  TO_NVARCHAR(T0.\"DocDate\", 'YYYYMMDD') AS \"DocDate\", ");
                oSql.AppendLine("  TO_NVARCHAR(T0.\"DocDueDate\", 'YYYYMMDD') AS \"DocDueDate\", ");
                oSql.AppendLine("  T0.\"DocCur\" AS \"DocCur\", ");
                oSql.AppendLine("  COALESCE(T0.\"DocTotal\", 0) AS \"DocTotal\", ");
                oSql.AppendLine("  COALESCE(T0.\"PaidToDate\", 0) AS \"PaidToDate\", ");
                oSql.AppendLine("  (COALESCE(T0.\"DocTotal\", 0) - COALESCE(T0.\"PaidToDate\", 0)) AS \"SaldoPendiente\" ");
                oSql.AppendLine("FROM OINV T0 ");
                oSql.AppendLine("WHERE T0.\"DocStatus\" = 'O' ");
                oSql.AppendLine("ORDER BY T0.\"DocEntry\" ");
            }
            else
            {
                oSql.AppendLine("SELECT ");
                oSql.AppendLine("  T0.[DocEntry] AS [DocEntry], ");
                oSql.AppendLine("  T0.[DocNum] AS [DocNum], ");
                oSql.AppendLine("  T0.[CardCode] AS [CardCode], ");
                oSql.AppendLine("  T0.[CardName] AS [CardName], ");
                oSql.AppendLine("  CONVERT(VARCHAR(8), T0.[DocDate], 112) AS [DocDate], ");
                oSql.AppendLine("  CONVERT(VARCHAR(8), T0.[DocDueDate], 112) AS [DocDueDate], ");
                oSql.AppendLine("  T0.[DocCur] AS [DocCur], ");
                oSql.AppendLine("  ISNULL(T0.[DocTotal], 0) AS [DocTotal], ");
                oSql.AppendLine("  ISNULL(T0.[PaidToDate], 0) AS [PaidToDate], ");
                oSql.AppendLine("  (ISNULL(T0.[DocTotal], 0) - ISNULL(T0.[PaidToDate], 0)) AS [SaldoPendiente] ");
                oSql.AppendLine("FROM OINV T0 ");
                oSql.AppendLine("WHERE T0.[DocStatus] = 'O' ");
                oSql.AppendLine("ORDER BY T0.[DocEntry] ");
            }

            return oSql.ToString();
        }

        public static string Escape(string sValor)
        {
            return (sValor ?? "").Replace("'", "''");
        }
    }
}