using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnFind_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Find.aspx");
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string url = ResolveUrl("~/SignIn.aspx");

        ScriptManager.RegisterStartupScript(
            this,
            this.GetType(),
            "OpenNewTab",
            "window.open('" + url + "', '_blank');",
            true
        );
    }
}
