using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;

namespace AranyaVyapti
{
    public class Autocomplete : IHttpHandler
    {
        private static readonly HashSet<string> UnitLevels =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "CIRCLE","WPC","WPD","FSO","DIV","SUBDIV","DRFO","FG","RANGE","ICTRFO",
                "DIVE","DIVLS","WP","RFO WP","PCCF","DIVICTRFO","DIVFOC","KCDC","KFDC","LR"
            };

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            var result = new List<string>();
            string pre = context.Request["pre"];
            string level = context.Request["loginType"];

            if (!string.IsNullOrWhiteSpace(pre) && !string.IsNullOrEmpty(level) && level != "0")
            {
                string sql = UnitLevels.Contains(level)
                    ? "select distinct top 20 Upper(WorkingUnitName) as UserName " +
                      "from tbl_KFDEmployeesDetails " +
                      "where WorkingUnitName like @SearchText + '%' and UserLevel=@UserLevel and Upto is null " +
                      "order by UserName"
                    : "select distinct top 20 Upper(UserName) as UserName " +
                      "from tbl_UserMaster U inner join tbl_UserDetail UD on UD.UserId=U.UserID " +
                      "where UserName like @SearchText + '%' and UserLevel=@UserLevel " +
                      "order by UserName";

                try
                {
                    using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConStr"].ConnectionString))
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@SearchText", pre.Trim());
                        cmd.Parameters.AddWithValue("@UserLevel", level);
                        conn.Open();
                        using (var r = cmd.ExecuteReader())
                            while (r.Read()) result.Add(r["UserName"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.TraceError("Autocomplete: " + ex);
                    result.Clear();
                }
            }

            context.Response.Write(new JavaScriptSerializer().Serialize(result));
        }

        public bool IsReusable { get { return true; } }
    }
}