using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LoginHome : System.Web.UI.Page
{
    // ---- EDIT THESE: the page each button should open ----
    //private const string CRFL_URL = "~/CRFL/Default.aspx";
    //private const string GSFIS_URL = "~/GSFIS/Default.aspx";
    //private const string FC_URL = "~/FC/Default.aspx";
    //private const string ARANYABHOOMI_URL = "~/AranyaBhoomi/Default.aspx";
    //private const string LOGIN_URL = "~/SignIn.aspx";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        if (Session["OfficerName"] != null)
            lblOfficerName.Text = Server.HtmlEncode(Session["OfficerName"].ToString());

        if (Session["Designation"] != null)
        {
            string role = Session["Designation"].ToString();
            if (Session["RangeDivision"] != null)
                role += " · " + Session["RangeDivision"];
            lblOfficerRole.Text = Server.HtmlEncode(role);
        }
    }

    // ---------- Application buttons ----------
    protected void btnGsfis_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Gsfis.aspx");
    }

    protected void btnCrfl_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Crfl.aspx");
    }

    protected void btnAranyabhoomi_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Aranyabhoomi.aspx");
    }

    protected void btnAranyaVyapti_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Find.aspx");
    }

    protected void btnPendingPdfs_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/PendingPdfs.aspx");
    }

    // ---------- Logout ----------
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();
        Response.Redirect("~/SignIn.aspx");
    }
}
