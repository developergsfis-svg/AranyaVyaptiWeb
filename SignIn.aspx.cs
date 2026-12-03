using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.IO;
using System.Web.Services;
using System.Web.Script.Services;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Mail;
using System.Net;
using System.Threading;
using AranyaVyapti.App_Code;


    public partial class SignIn : System.Web.UI.Page
    {

        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConStr"].ToString());
        SMSHttpPostClient objSMSHttpPostClient = new SMSHttpPostClient();
        Thread threadMail = null;
        Thread threadSms = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            string currentPage = System.IO.Path.GetFileName(Request.Url.AbsolutePath);
            if (!IsPostBack)
            {
                LoadLoginTypes();

                ddlLoginType.SelectedIndex = 0;
                txtUsername.Text = "";
                txtPassword.Text = "";
                hdnsearchVal.Value = "";
                lblError.Text = "";

                txtUsername.Visible = true;
                txtPassword.Visible = true;
                btnSubmit.Visible = false;
                btnOTPSubmit.Visible = false;
            }
        }

    private void LoadLoginTypes()
    {
        using (SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["constr"].ConnectionString))
        {
            string query = @"SELECT LogInType, ShortName
                         FROM tbl_LogInTypeMaster
                         ORDER BY LogInType";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                con.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    ddlLoginType.DataSource = dr;
                    ddlLoginType.DataTextField = "LogInType";
                    ddlLoginType.DataValueField = "ShortName";
                    ddlLoginType.DataBind();
                }
            }
        }

        ddlLoginType.Items.Insert(0,
            new ListItem("-- Select Login Type --", "0"));
    }
    //Code For Autocomplete Textboxes
    [WebMethod(EnableSession = true)]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public static List<string> SearchAutocomplete(string pre)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager
                        .ConnectionStrings["constr"].ConnectionString;
                using (SqlCommand cmd = new SqlCommand())
                {
                    string a = HttpContext.Current.Session["LoginType"].ToString();
                    if (HttpContext.Current.Session["LoginType"].ToString() != "CIRCLE" && HttpContext.Current.Session["LoginType"].ToString() != "WPC" && HttpContext.Current.Session["LoginType"].ToString() != "WPD" && HttpContext.Current.Session["LoginType"].ToString() != "FSO" && HttpContext.Current.Session["LoginType"].ToString() != "DIV" && HttpContext.Current.Session["LoginType"].ToString() != "SUBDIV" && HttpContext.Current.Session["LoginType"].ToString() != "DRFO" && HttpContext.Current.Session["LoginType"].ToString() != "FG" && HttpContext.Current.Session["LoginType"].ToString() != "RANGE" && HttpContext.Current.Session["LoginType"].ToString() != "ICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVE" && HttpContext.Current.Session["LoginType"].ToString() != "DIVLS" && HttpContext.Current.Session["LoginType"].ToString() != "WP" && HttpContext.Current.Session["LoginType"].ToString() != "RFO WP" && HttpContext.Current.Session["LoginType"].ToString() != "PCCF" && HttpContext.Current.Session["LoginType"].ToString() != "DIVICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVFOC" && HttpContext.Current.Session["LoginType"].ToString() != "KCDC" && HttpContext.Current.Session["LoginType"].ToString() != "KFDC")
                    {
                        cmd.CommandText = "select distinct Upper(UserName) as UserName from tbl_UserMaster U inner join tbl_UserDetail UD  on UD.UserId=U.UserID  where " +
                    "UserName like @SearchText + '%' and UserLevel=@UserLevel";

                        cmd.Parameters.AddWithValue("@SearchText", pre);
                        cmd.Parameters.AddWithValue("@UserLevel", HttpContext.Current.Session["LoginType"].ToString());
                    }
                    else
                    {
                        cmd.CommandText = "select distinct Upper(WorkingUnitName) as UserName from tbl_KFDEmployeesDetails where " +
                       "WorkingUnitName like @SearchText + '%' and UserLevel=@UserLevel and Upto is null";

                        cmd.Parameters.AddWithValue("@SearchText", pre);
                        cmd.Parameters.AddWithValue("@UserLevel", HttpContext.Current.Session["LoginType"].ToString());
                    }



                    cmd.Connection = conn;
                    conn.Open();
                    List<string> Search = new List<string>();
                    using (SqlDataReader sdr = cmd.ExecuteReader())
                    {

                        while (sdr.Read())
                        {
                            Search.Add(sdr["UserName"].ToString());
                        }


                    }
                    conn.Close();
                    return Search;
                }
            }
        }
        protected void ddlLoginType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLoginType.SelectedItem.Value == "0")
            {
                txtUsername.Visible = false;
                txtPassword.Visible = false;
                btnSubmit.Visible = false;

            }

            else
            {
                lnkGenerateOTP.Visible = false;
                txtUsername.Visible = true;
                txtPassword.Visible = true;
                btnSubmit.Visible = false;
                btnOTPSubmit.Visible = false;
                Session["LoginType"] = ddlLoginType.SelectedItem.Value;

          

            //txtPassword.Attributes["placeholder"] = "Password";
        }


        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblError.Visible = true;
            if (txtUsername.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('UserName Required');", true);
                return;
            }
            else if (txtPassword.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Password Required');", true);
                return;
            }
            if (ddlLoginType.SelectedItem.Value == "CIRCLE" || ddlLoginType.SelectedItem.Value == "DIV" || ddlLoginType.SelectedItem.Value == "SUBDIV" || ddlLoginType.SelectedItem.Value == "RANGE" || ddlLoginType.SelectedItem.Value == "DRFO" || ddlLoginType.SelectedItem.Value == "FG" || ddlLoginType.SelectedItem.Value == "ICTRFO" || ddlLoginType.SelectedItem.Value == "DIVE" || ddlLoginType.SelectedItem.Value == "DIVLS" || ddlLoginType.SelectedValue == "WP" || ddlLoginType.SelectedValue == "RFO WP" || ddlLoginType.SelectedValue == "ICTRFO" || ddlLoginType.SelectedValue == "WPD" || ddlLoginType.SelectedValue == "FSO" && ddlLoginType.SelectedValue == "DIVICTRFO")
            {
                if (ViewState["Mobile"] != null && ViewState["KGIDNO"] != null)
                {
                    if (ViewState["KGIDNO"].ToString() == txtPassword.Text.Trim())
                    {
                        string str1 = "select Password  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name and UserLevel=@level and Upto is null";
                        SqlCommand cmd1 = new SqlCommand(str1, con);
                        cmd1.Parameters.AddWithValue("@Name", txtUsername.Text);
                        cmd1.Parameters.AddWithValue("@level", ddlLoginType.SelectedItem.Value);
                        con.Open();
                        ViewState["pwd"] = cmd1.ExecuteScalar().ToString();
                        con.Close();
                    }


                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Invalid KGIDNO');", true);
                        txtPassword.Text = "";
                        return;
                    }
                }

                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Please Update Your Mobile Number');", true);
                    return;
                }



            }

            //if (Session["captcha"].ToString() != txtCaptcha.Text)
            //{
            //    lblError.Text = "Invalid Captcha Code";
            //}

            string UserType, str, WPCircleID;
            string query = "SP_LOGIN_DETAILS";
            SqlCommand com = new SqlCommand(query, con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@UserName", txtUsername.Text.ToString());
            if (ddlLoginType.SelectedItem.Value == "CIRCLE" || ddlLoginType.SelectedItem.Value == "WPC" || ddlLoginType.SelectedItem.Value == "WPD" || ddlLoginType.SelectedItem.Value == "FSO" || ddlLoginType.SelectedItem.Value == "DIV" || ddlLoginType.SelectedItem.Value == "SUBDIV" || ddlLoginType.SelectedItem.Value == "RANGE" || ddlLoginType.SelectedItem.Value == "DRFO" || ddlLoginType.SelectedItem.Value == "FG" || ddlLoginType.SelectedItem.Value == "ICTRFO" || ddlLoginType.SelectedItem.Value == "DCFESTABLISHMENT" || ddlLoginType.SelectedItem.Value == "DCFLS" || ddlLoginType.SelectedValue == "WP" || ddlLoginType.SelectedValue == "RFO WP" || ddlLoginType.SelectedValue == "DIVLS" || ddlLoginType.SelectedValue == "DIVICTRFO")
            {
                if (ViewState["Mobile"] != null)
                {
                    com.Parameters.AddWithValue("@UserPwd", ViewState["pwd"].ToString());
                }
                else
                {
                    com.Parameters.AddWithValue("@UserPwd", txtPassword.Text.ToString());
                }
            }
            else
            {
                com.Parameters.AddWithValue("@UserPwd", txtPassword.Text.ToString());
            }
            // com.Parameters.AddWithValue("@UserPwd", txtPassword.Text.ToString());
            com.Parameters.AddWithValue("@UserLevel", Session["LoginType"].ToString());
            if (HttpContext.Current.Session["LoginType"].ToString() != "CIRCLE" && HttpContext.Current.Session["LoginType"].ToString() != "WPD" && HttpContext.Current.Session["LoginType"].ToString() != "FSO" && HttpContext.Current.Session["LoginType"].ToString() != "DIV" && HttpContext.Current.Session["LoginType"].ToString() != "SUBDIV" && HttpContext.Current.Session["LoginType"].ToString() != "DRFO" && HttpContext.Current.Session["LoginType"].ToString() != "FG" && HttpContext.Current.Session["LoginType"].ToString() != "RANGE" && HttpContext.Current.Session["LoginType"].ToString() != "ICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVE" && HttpContext.Current.Session["LoginType"].ToString() != "DIVLS" && HttpContext.Current.Session["LoginType"].ToString() != "WP" && HttpContext.Current.Session["LoginType"].ToString() != "WPC" && HttpContext.Current.Session["LoginType"].ToString() != "RFO WP" && HttpContext.Current.Session["LoginType"].ToString() != "DIVICTRFO")
            {
                com.Parameters.AddWithValue("@UserType", "O");
                com.Parameters.AddWithValue("@LoginDate", DateTime.Now.ToString("dd-MM-yyyy"));
            }
            else
            {
                com.Parameters.AddWithValue("@UserType", "T");
                com.Parameters.AddWithValue("@LoginDate", DateTime.Now.ToString("dd-MM-yyyy"));
            }
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(com);
            sda.Fill(dt);

            //int usercount = (Int32)com.ExecuteScalar();

            if (dt.Rows.Count == 0)
            {
                lblError.Text = "Invalid userid or password";
                return;
            }

            if (dt.Rows.Count >= 1)
            {

                //Session["EmpName"] = dt.Rows[0]["EmployeeName"];
                // Session["EmpDesg"] = dt.Rows[0]["EmployeeDesignation"];


                Session["UserName"] = txtUsername.Text;
                Session["Pwd"] = txtPassword.Text;
                Session["Userid"] = dt.Rows[0]["Userid"];

                SqlCommand cmd = new SqlCommand();
                if (HttpContext.Current.Session["LoginType"].ToString() != "CIRCLE" && HttpContext.Current.Session["LoginType"].ToString() != "WPD" && HttpContext.Current.Session["LoginType"].ToString() != "FSO" && HttpContext.Current.Session["LoginType"].ToString() != "DIV" && HttpContext.Current.Session["LoginType"].ToString() != "SUBDIV" && HttpContext.Current.Session["LoginType"].ToString() != "DRFO" && HttpContext.Current.Session["LoginType"].ToString() != "FG" && HttpContext.Current.Session["LoginType"].ToString() != "RANGE" && HttpContext.Current.Session["LoginType"].ToString() != "ICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVE" && HttpContext.Current.Session["LoginType"].ToString() != "DIVLS" && HttpContext.Current.Session["LoginType"].ToString() != "WP" && HttpContext.Current.Session["LoginType"].ToString() != "WPC" && HttpContext.Current.Session["LoginType"].ToString() != "RFO WP" && HttpContext.Current.Session["LoginType"].ToString() != "DIVICTRFO")
                {
                    str = "Select * from tbl_UserDetail where UserId=@UserId";
                    cmd = new SqlCommand(str, con);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@UserId", Session["Userid"]);
                }
                else
                {
                    str = "select * from tbl_KFDEmployeesDetails where WorkingUnitName=@UserName and UserLevel=@UserLevel and UpTo is null";
                    cmd = new SqlCommand(str, con);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@UserName", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                }



                DataTable dtUserDetails = new DataTable();
                SqlDataAdapter sdaUserDetails = new SqlDataAdapter(cmd);
                sdaUserDetails.Fill(dtUserDetails);

                if (dtUserDetails.Rows.Count > 0)
                {
                    if (HttpContext.Current.Session["LoginType"].ToString() != "CIRCLE" && HttpContext.Current.Session["LoginType"].ToString() != "WPC" && HttpContext.Current.Session["LoginType"].ToString() != "WPD" && HttpContext.Current.Session["LoginType"].ToString() != "FSO" && HttpContext.Current.Session["LoginType"].ToString() != "DIV" && HttpContext.Current.Session["LoginType"].ToString() != "SUBDIV" && HttpContext.Current.Session["LoginType"].ToString() != "DRFO" && HttpContext.Current.Session["LoginType"].ToString() != "FG" && HttpContext.Current.Session["LoginType"].ToString() != "RANGE" && HttpContext.Current.Session["LoginType"].ToString() != "ICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVE" && HttpContext.Current.Session["LoginType"].ToString() != "DIVLS" && HttpContext.Current.Session["LoginType"].ToString() != "WP" && HttpContext.Current.Session["LoginType"].ToString() != "RFO WP" && HttpContext.Current.Session["LoginType"].ToString() != "DIVICTRFO")
                    {
                        Session["CircleID"] = dtUserDetails.Rows[0]["CircleId"];

                        Session["DivisionID"] = dtUserDetails.Rows[0]["DivisionId"];

                        Session["RangeID"] = dtUserDetails.Rows[0]["RangeId"];
                        Session["SubDivisionId"] = dtUserDetails.Rows[0]["SubDivisionId"];
                        // Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                        Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                        // Session["ContactNo"] = dtUserDetails.Rows[0]["ContactNo"];
                        UserType = dtUserDetails.Rows[0]["UserLevel"].ToString();
                        Session["UserLevel"] = UserType;
                        Session["Officername"] = dtUserDetails.Rows[0]["OfficerName"];

                    }
                    else
                    {
                        Session["CircleID"] = dtUserDetails.Rows[0]["Circle"];

                        Session["DivisionID"] = dtUserDetails.Rows[0]["Division"];

                        Session["RangeID"] = dtUserDetails.Rows[0]["Range"];
                        Session["SubDivisionId"] = dtUserDetails.Rows[0]["SubDivision"];
                        // Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                        Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                        // Session["ContactNo"] = dtUserDetails.Rows[0]["ContactNo"];
                        UserType = dtUserDetails.Rows[0]["UserLevel"].ToString();
                        Session["UserLevel"] = UserType;
                        Session["BeatID"] = dtUserDetails.Rows[0]["Beat"];
                        Session["SectionID"] = dtUserDetails.Rows[0]["Section"];
                        Session["WorkingUnitName"] = dtUserDetails.Rows[0]["WorkingUnitName"].ToString();

                        Session["Officername"] = dtUserDetails.Rows[0]["Name"];
                        Session["UserName"] = txtUsername.Text;

                        // Session["Name"] = txtLoginName.Text;
                        Session["Pwd"] = txtPassword.Text;
                        Session["Userid"] = dt.Rows[0]["Userid"];
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() != "")
                        {
                            SqlCommand cmd1 = new SqlCommand("insert into tbl_LoginLog (UserID,UserName,LoginDate,MobileNO) values(@UserID,@UserName,GETDATE(),@MobNO)", con);
                            cmd1.Parameters.AddWithValue("@UserID", Session["Userid"].ToString());
                            cmd1.Parameters.AddWithValue("@UserName", Session["UserName"].ToString());
                            cmd1.Parameters.AddWithValue("@MobNO", dtUserDetails.Rows[0]["MobileNO"].ToString());
                            con.Open();
                            cmd1.ExecuteNonQuery();
                            con.Close();
                            Session["RealOTP"] = txtPassword.Text;
                        }




                    }
                    //Session["OfficeID"] = dtUserDetails.Rows[0]["OfficeID"];


                    if (UserType == "Admin")
                    {


                        // Response.Redirect("~/Admin/AdminHome.aspx");

                        string redirectUrl = "~/Admin/AdminHome.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);


                    }
                    else if (UserType == "DRFO")
                    {
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            // Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //  Response.Redirect("~/Section/SecClassificationRegister.aspx");

                            string redirectUrl = "~/Section/HomePage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                    }
                    else if (UserType == "CIRCLE")
                    {
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            // Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);


                        }
                        else
                        {
                            Session["OfficeName"] = txtUsername.Text;
                            //  Response.Redirect("~/Circle/CircleClassificationRegister.aspx");
                            string redirectUrl = "~/Circle/HomePage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                    }
                    else if (UserType == "FG")
                    {
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            //  Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //  Response.Redirect("~/Beat/frmBeatClassificationRegister.aspx");

                            string redirectUrl = "~/Beat/HomePage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                    }
                    else if (UserType == "SuperAdmin")
                    {
                        // Response.Redirect("~/SuperAdmin/SuperAdminHome.aspx");
                        string redirectUrl = "~/SuperAdmin/SuperAdminHome.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }

                    else if (ddlLoginType.SelectedItem.Value == "ICTRRSC")
                    {

                        Session["OfficeName"] = "ICT RRSC";

                        //  Response.Redirect("~/ICTRRSC/RRSCDashboard.aspx");
                        string redirectUrl = "~/ICTRRSC/RRSCDashboard.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }
                    else if (ddlLoginType.SelectedItem.Value == "SSLR")
                    {

                        Session["OfficeName"] = "SSLR";

                        //  Response.Redirect("~/SSLR/SSLRInputsFromKFD.aspx");
                        string redirectUrl = "~/SSLR/SSLRInputsFromKFD.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }


                    else if (UserType == "kfdc")
                    {
                        Session["OfficeName"] = "kfdc";
                        // Response.Redirect("~/KFDC/frmViewLeaseRegister.aspx");

                        string redirectUrl = "~/KFDC/frmViewLeaseRegister.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }
                    else if (UserType == "kcdc")
                    {
                        Session["OfficeName"] = "kcdc";
                        //  Response.Redirect("~/KCDC/ViewKCDCLeaseData.aspx");

                        string redirectUrl = "~/KCDC/ViewKCDCLeaseData.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);


                    }
                    else if (UserType == "mpm")
                    {
                        Session["OfficeName"] = "mpm";
                        //  Response.Redirect("~/MPM/ViewMPMLeaseRegisterData.aspx");
                        string redirectUrl = "~/MPM/ViewMPMLeaseRegisterData.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }
                    else if (UserType == "LR")
                    {
                        Session["OfficeName"] = "Land Records";
                        //  Response.Redirect("~/LandRecords/frmViewClassificationRegister.aspx");
                        string redirectUrl = "~/LandRecords/frmViewClassificationRegister.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }


                    else if (UserType == "DIV")
                    {

                        //string strDiv;
                        //SqlCommand cmdDiv = new SqlCommand();
                        //con.Open();
                        //strDiv = "Select DIV_ID,DIV_ENAME from tbl_DivisionMaster where DIV_ID=@DIV_ID";
                        //cmdDiv = new SqlCommand(strDiv, con);
                        //cmdDiv.CommandType = CommandType.Text;
                        //cmdDiv.Parameters.AddWithValue("@DIV_ID", Session["DivisionID"]);

                        //DataTable dtDiv = new DataTable();
                        //SqlDataAdapter sdaDiv = new SqlDataAdapter(cmdDiv);
                        //sdaDiv.Fill(dtDiv);

                        //if (dtDiv.Rows.Count > 0)
                        //{

                        Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        //}
                        //else
                        //{

                        //}
                        //cmdDiv.Dispose();
                        //sdaDiv.Dispose();
                        //con.Close();
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;

                            // Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //   Response.Redirect("~/Division/DCFallDashboard.aspx");
                            string redirectUrl = "~/Division/HomePage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }
                    else if (UserType == "DIVE")
                    {


                        Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];

                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            //  Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else
                        {
                            // Response.Redirect("~/Division Establishment/DCFEstKFDEmployeesDetails.aspx");

                            string redirectUrl = "~/Division Establishment/DCFEstKFDEmployeesDetails.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }
                    else if (UserType == "DIVLS")
                    {


                        Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];

                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            //  Response.Redirect("UpdateUserProfile.aspx");

                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //Response.Redirect("~/DivisionLand Section/DCFLandallDashboard.aspx");
                            string redirectUrl = "~/DivisionLand Section/DCFLandallDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }
                    else if (UserType == "DIV")
                    {

                        //string strDiv;
                        //SqlCommand cmdDiv = new SqlCommand();
                        //con.Open();
                        //strDiv = "Select DIV_ID,DIV_ENAME from tbl_DivisionMaster where DIV_ID=@DIV_ID";
                        //cmdDiv = new SqlCommand(strDiv, con);
                        //cmdDiv.CommandType = CommandType.Text;
                        //cmdDiv.Parameters.AddWithValue("@DIV_ID", Session["DivisionID"]);

                        //DataTable dtDiv = new DataTable();
                        //SqlDataAdapter sdaDiv = new SqlDataAdapter(cmdDiv);
                        //sdaDiv.Fill(dtDiv);

                        //if (dtDiv.Rows.Count > 0)
                        //{

                        Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        //}
                        //else
                        //{

                        //}
                        //cmdDiv.Dispose();
                        //sdaDiv.Dispose();
                        //con.Close();
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            // Response.Redirect("UpdateUserProfile.aspx");

                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            // Response.Redirect("~/Division/DCFallDashboard.aspx");

                            string redirectUrl = "~/Division/HomePage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }
                    else if (UserType == "SUBDIV")
                    {


                        SqlCommand cmdDiv = new SqlCommand();
                        string strSubDiv, strDiv;
                        SqlCommand cmdSubdiv = new SqlCommand();
                        con.Open();
                        strSubDiv = "Select SUBDIV_ENAME,DIV_ID from tbl_SubDivisionMaster where SUBDIV_ID=@SUBDIV_ID";
                        cmdSubdiv = new SqlCommand(strSubDiv, con);
                        cmdSubdiv.CommandType = CommandType.Text;
                        cmdSubdiv.Parameters.AddWithValue("@SUBDIV_ID", Session["SubDivisionId"]);

                        DataTable dtSubdiv = new DataTable();
                        SqlDataAdapter sdaSubdiv = new SqlDataAdapter(cmdSubdiv);
                        sdaSubdiv.Fill(dtSubdiv);

                        if (dtSubdiv.Rows.Count > 0)
                        {
                            Session["OfficeName"] = dtSubdiv.Rows[0]["SUBDIV_ENAME"];
                            Session["DivisionID"] = dtSubdiv.Rows[0]["DIV_ID"];


                            strDiv = "Select DIV_ID,DIV_ENAME from tbl_DivisionMaster where DIV_ID=@DIV_ID";
                            cmdDiv = new SqlCommand(strDiv, con);
                            cmdDiv.CommandType = CommandType.Text;
                            cmdDiv.Parameters.AddWithValue("@DIV_ID", Session["DivisionID"]);

                            DataTable dtDiv = new DataTable();
                            SqlDataAdapter sdaDiv = new SqlDataAdapter(cmdDiv);
                            sdaDiv.Fill(dtDiv);

                            if (dtDiv.Rows.Count > 0)
                            {

                                Session["DivName"] = dtDiv.Rows[0]["DIV_ENAME"];
                            }
                            else
                            {

                            }
                            cmdDiv.Dispose();
                            sdaDiv.Dispose();


                        }
                        else
                        {

                        }

                        cmdSubdiv.Dispose();
                        sdaSubdiv.Dispose();
                        con.Close();
                        // Response.Redirect("~/InPutOTP.aspx");
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            // Response.Redirect("UpdateUserProfile.aspx");

                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //  Response.Redirect("~/SubDivision/ClassificationRegister.aspx");
                            string redirectUrl = "~/SubDivision/HomePage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }
                    else if (UserType == "RANGE")
                    {
                        string strrange;
                        SqlCommand cmdrange = new SqlCommand();
                        con.Open();
                        strrange = "Select RANGE_ENAME from tbl_RangeMaster where RANGE_ID=@RANGE_ID";
                        cmdrange = new SqlCommand(strrange, con);
                        cmdrange.CommandType = CommandType.Text;
                        cmdrange.Parameters.AddWithValue("@RANGE_ID", Session["RangeID"]);

                        DataTable dtrange = new DataTable();
                        SqlDataAdapter sdarange = new SqlDataAdapter(cmdrange);
                        sdarange.Fill(dtrange);
                        if (dtrange.Rows.Count > 0)
                        {
                            Session["OfficeName"] = dtrange.Rows[0]["RANGE_ENAME"];
                        }

                        cmdrange.Dispose();
                        sdarange.Dispose();
                        con.Close();
                        ////Response.Redirect("~/InPutOTP.aspx");
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            //  Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else
                        {
                            //  Response.Redirect("~/Range/RangeClassificationRegister.aspx");

                            string redirectUrl = "~/Range/HomePage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                    }
                    else if (UserType == "ICTRFO")
                    {
                        string strrange;
                        SqlCommand cmdrange = new SqlCommand();
                        con.Open();
                        strrange = "Select RANGE_ENAME from tbl_RangeMaster where RANGE_ID=@RANGE_ID";
                        cmdrange = new SqlCommand(strrange, con);
                        cmdrange.CommandType = CommandType.Text;
                        cmdrange.Parameters.AddWithValue("@RANGE_ID", Session["RangeID"]);

                        DataTable dtrange = new DataTable();
                        SqlDataAdapter sdarange = new SqlDataAdapter(cmdrange);
                        sdarange.Fill(dtrange);
                        if (dtrange.Rows.Count > 0)
                        {
                            Session["OfficeName"] = "RANGE ICT- " + dtrange.Rows[0]["RANGE_ENAME"];
                        }

                        cmdrange.Dispose();
                        sdarange.Dispose();
                        con.Close();
                        ////Response.Redirect("~/InPutOTP.aspx");
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            // Response.Redirect("UpdateUserProfile.aspx");

                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //Response.Redirect("~/ICTRFO/ICTRFOAllDashboard.aspx");

                            string redirectUrl = "~/ICTRFO/ICTRFOAllDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }



                    }
                    else if (UserType == "DIVICTRFO")
                    {
                        string strrange;
                        SqlCommand cmdrange = new SqlCommand();
                        con.Open();
                        strrange = "Select DIV_ENAME from tbl_DivisionMaster where DIV_ID=@DivID";
                        cmdrange = new SqlCommand(strrange, con);
                        cmdrange.CommandType = CommandType.Text;
                        cmdrange.Parameters.AddWithValue("@DivID", Session["DivisionID"]);

                        DataTable dtrange = new DataTable();
                        SqlDataAdapter sdarange = new SqlDataAdapter(cmdrange);
                        sdarange.Fill(dtrange);
                        if (dtrange.Rows.Count > 0)
                        {
                            Session["OfficeName"] = "DIVISION ICT RANGE- " + dtrange.Rows[0]["DIV_ENAME"];
                        }

                        cmdrange.Dispose();
                        sdarange.Dispose();
                        con.Close();
                        ////Response.Redirect("~/InPutOTP.aspx");
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            // Response.Redirect("UpdateUserProfile.aspx");

                            string redirectUrl = "ForestRegister.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //Response.Redirect("~/ICTRFO/ICTRFOAllDashboard.aspx");

                            string redirectUrl = "~/DIVICTRFO/ForestRegister.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }



                    }
                    else if (UserType == "WP" || UserType == "RFO WP")
                    {
                        string strWP;
                        SqlCommand cmdWP = new SqlCommand();
                        con.Open();
                        WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                        if (WPCircleID != "")
                        {
                            WPCircleID = WPCircleID.Substring(0, 3);
                        }

                        Session["WPCircleID"] = WPCircleID;

                        strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                        cmdWP = new SqlCommand(strWP, con);
                        cmdWP.CommandType = CommandType.Text;
                        cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                        DataTable dtWP = new DataTable();
                        SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                        sdaWP.Fill(dtWP);
                        if (dtWP.Rows.Count > 0)
                        {
                            Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                        }

                        cmdWP.Dispose();
                        sdaWP.Dispose();
                        con.Close();
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            //  Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            //Response.Redirect("~/WorkingPlan/CCFWPCCFICTDashboard.aspx");

                            string redirectUrl = "~/WorkingPlan/CCFWPCCFICTDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }
                    else if (UserType == "WPC")
                    {
                        string strWP;
                        SqlCommand cmdWP = new SqlCommand();
                        con.Open();
                        WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                        if (WPCircleID != "")
                        {
                            WPCircleID = WPCircleID.Substring(0, 3);
                        }

                        Session["WPCircleID"] = WPCircleID;

                        strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                        cmdWP = new SqlCommand(strWP, con);
                        cmdWP.CommandType = CommandType.Text;
                        cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                        DataTable dtWP = new DataTable();
                        SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                        sdaWP.Fill(dtWP);
                        if (dtWP.Rows.Count > 0)
                        {
                            Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                        }

                        cmdWP.Dispose();
                        sdaWP.Dispose();
                        con.Close();
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            // Response.Redirect("UpdateUserProfile.aspx");

                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            // Response.Redirect("~/WorkingPlanCircle/CCFWPCCFICTDashboard.aspx");
                            string redirectUrl = "~/WorkingPlanCircle/CCFWPCCFICTDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }

                    else if (UserType == "WPD")
                    {
                        string strWP;
                        SqlCommand cmdWP = new SqlCommand();
                        con.Open();
                        WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                        if (WPCircleID != "")
                        {
                            WPCircleID = WPCircleID.Substring(0, 3);
                        }

                        Session["WPCircleID"] = WPCircleID;

                        strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                        cmdWP = new SqlCommand(strWP, con);
                        cmdWP.CommandType = CommandType.Text;
                        cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                        DataTable dtWP = new DataTable();
                        SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                        sdaWP.Fill(dtWP);
                        if (dtWP.Rows.Count > 0)
                        {
                            Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                        }

                        cmdWP.Dispose();
                        sdaWP.Dispose();
                        con.Close();
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            //  Response.Redirect("UpdateUserProfile.aspx");
                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            // Response.Redirect("~/WorkingPlanDivision/CCFWPCCFICTDashboard.aspx");
                            string redirectUrl = "~/WorkingPlanDivision/CCFWPCCFICTDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }
                    else if (UserType == "FSO")
                    {
                        string strWP;
                        SqlCommand cmdWP = new SqlCommand();
                        con.Open();
                        WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                        if (WPCircleID != "")
                        {
                            WPCircleID = WPCircleID.Substring(0, 3);
                        }

                        Session["WPCircleID"] = WPCircleID;

                        strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                        cmdWP = new SqlCommand(strWP, con);
                        cmdWP.CommandType = CommandType.Text;
                        cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                        DataTable dtWP = new DataTable();
                        SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                        sdaWP.Fill(dtWP);
                        if (dtWP.Rows.Count > 0)
                        {
                            Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                        }

                        cmdWP.Dispose();
                        sdaWP.Dispose();
                        con.Close();
                        if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                        {
                            Session["un"] = txtUsername.Text;
                            Session["ul"] = ddlLoginType.SelectedItem.Value;
                            //  Response.Redirect("UpdateUserProfile.aspx");

                            string redirectUrl = "UpdateUserProfile.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }
                        else
                        {
                            // Response.Redirect("~/FSO/frmFSODashboard.aspx");
                            string redirectUrl = "~/FSO/frmFSODashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        }

                    }

                    else if (UserType == "HQ")
                    {
                        Session["OfficeName"] = "APCCF WORKING PLAN";
                        //  Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                        string redirectUrl = "~/HQ/APCCFNotificationVerification.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }

                    else if (UserType == "ICT")
                    {

                        Session["OfficeName"] = "ICTC";

                        //  Response.Redirect("~/InPutOTP.aspx");
                        //  Response.Redirect("~/ICT/ICTDashboard.aspx");
                        string redirectUrl = "~/ICT/ICTDashboard.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                        //}
                    }

                    else if (UserType == "RRSC")
                    {
                        Session["OfficeName"] = "RRSC";
                        //  Response.Redirect("~/RRSC/RRSCDashboard.aspx");
                        string redirectUrl = "~/RRSC/RRSCDashboard.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }
                    else if (UserType == "KSRSAC")
                    {
                        Session["OfficeName"] = "KSRSAC";
                        // Response.Redirect("~/KSRSAC/KSRSACAranyaSoochiDashBoard.aspx");
                        string redirectUrl = "~/KSRSAC/KSRSACAranyaSoochiDashBoard.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }

                    else if (UserType == "ICTWorks")
                    {

                        Session["OfficeName"] = "ICTC";

                        // Response.Redirect("~/ICT Works/ICTWorksDashboard.aspx");
                        string redirectUrl = "~/ICT Works/ICTWorksDashboard.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }

                    else if (UserType == "CCFICT")
                    {

                        Session["OfficeName"] = "CCF ICT";

                        // Response.Redirect("~/CCFICT/CCFICTForestCategoryExtentReport.aspx");
                        string redirectUrl = "~/CCFICT/CCFICTForestCategoryExtentReport.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                    }

                    else if (UserType == "PR")
                    {

                        Session["OfficeName"] = "APCCF P&R";

                        // Response.Redirect("~/APCCFPR/APCCFPRKFDEmployeeDetails.aspx");
                        string redirectUrl = "~/APCCFPR/APCCFPRKFDEmployeeDetails.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                    }

                }
                else
                {

                }
                cmd.Dispose();
                sdaUserDetails.Dispose();
                con.Close();

            }
        }

    private void RedirectToLoginHome()
    {
        Response.Redirect("~/LoginHome.aspx", true);
    }

    protected void btnOTPSubmit_Click(object sender, EventArgs e)
        {
            lblError.Visible = true;
            if (txtUsername.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('UserName Required');", true);
                return;
            }
            else if (txtPassword.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Password Required');", true);
                return;
            }
            if (ddlLoginType.SelectedItem.Value == "CIRCLE" || ddlLoginType.SelectedItem.Value == "DIV" || ddlLoginType.SelectedItem.Value == "SUBDIV" || ddlLoginType.SelectedItem.Value == "RANGE" || ddlLoginType.SelectedItem.Value == "DRFO" || ddlLoginType.SelectedItem.Value == "FG" || ddlLoginType.SelectedItem.Value == "ICTRFO" || ddlLoginType.SelectedItem.Value == "DIVE" || ddlLoginType.SelectedItem.Value == "DIVLS" || ddlLoginType.SelectedValue == "WP" || ddlLoginType.SelectedValue == "RFO WP" || ddlLoginType.SelectedValue == "ICTRFO" || ddlLoginType.SelectedValue == "WPD" || ddlLoginType.SelectedValue == "FSO" || ddlLoginType.SelectedValue == "PCCF" || ddlLoginType.SelectedValue == "KFDC" || ddlLoginType.SelectedValue == "LR" || ddlLoginType.SelectedValue == "DIVICTRFO" || ddlLoginType.SelectedValue == "DIVFOC" || ddlLoginType.SelectedValue == "KCDC")
            {
                if (ViewState["Mobile"] != null)
                {
                    string str12 = "select *  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name  and UserLevel=@UserLevel and upto is null";
                    SqlCommand cmd = new SqlCommand(str12, con);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    cmd.Parameters.AddWithValue("@Name", hdnsearchVal.Value);
                    cmd.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                    DataTable dt1 = new DataTable();
                    da.Fill(dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        //string UserLevel = dt.Rows[0]["UserLevel"].ToString();
                        string LoginDate = dt1.Rows[0]["LoginDate"].ToString();
                        string OTP = dt1.Rows[0]["OTP"].ToString();
                        //string MobileNO = dt.Rows[0]["MobileNO"].ToString();
                        string date1 = DateTime.Now.ToString("dd-MM-yyyy");
                        string result1 = (date1.Substring(0, date1.Length - 8).ToString());

                        if (LoginDate == date1)
                        {
                            //   int result2 = Convert.ToInt16(LoginDate.Substring(0, date1.Length - 8).ToString());


                            if (OTP != "")
                            {
                                if (OTP == txtPassword.Text)
                                {
                                    string str1 = "select Password  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name and UserLevel=@level and Upto is null";
                                    SqlCommand cmd1 = new SqlCommand(str1, con);
                                    cmd1.Parameters.AddWithValue("@Name", txtUsername.Text);
                                    cmd1.Parameters.AddWithValue("@level", ddlLoginType.SelectedItem.Value);
                                    con.Open();
                                    ViewState["pwd"] = cmd1.ExecuteScalar().ToString();
                                    con.Close();
                                }
                                else
                                {
                                    ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Invalid OTP')", true);
                                    return;
                                }
                            }



                        }
                    }

                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Plese Update Your Mobile Number');", true);
                        return;
                    }



                }

                //if (Session["captcha"].ToString() != txtCaptcha.Text)
                //{
                //    lblError.Text = "Invalid Captcha Code";
                //}

                string UserType, str, WPCircleID;
                string query = "SP_LOGIN_DETAILS";
                SqlCommand com = new SqlCommand(query, con);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@UserName", txtUsername.Text.ToString());
                if (ddlLoginType.SelectedItem.Value == "CIRCLE" || ddlLoginType.SelectedItem.Value == "KCDC" || ddlLoginType.SelectedItem.Value == "KFDC" || ddlLoginType.SelectedItem.Value == "WPC" || ddlLoginType.SelectedItem.Value == "WPD" || ddlLoginType.SelectedItem.Value == "FSO" || ddlLoginType.SelectedItem.Value == "DIV" || ddlLoginType.SelectedItem.Value == "SUBDIV" || ddlLoginType.SelectedItem.Value == "RANGE" || ddlLoginType.SelectedItem.Value == "DRFO" || ddlLoginType.SelectedItem.Value == "FG" || ddlLoginType.SelectedItem.Value == "ICTRFO" || ddlLoginType.SelectedItem.Value == "DCFESTABLISHMENT" || ddlLoginType.SelectedItem.Value == "DCFLS" || ddlLoginType.SelectedValue == "WP" || ddlLoginType.SelectedValue == "RFO WP" || ddlLoginType.SelectedValue == "DIVLS" || ddlLoginType.SelectedValue == "PCCF" || ddlLoginType.SelectedValue == "KFDC" || ddlLoginType.SelectedValue == "LR" || ddlLoginType.SelectedValue == "DIVICTRFO" || ddlLoginType.SelectedValue == "DIVFOC")
                {
                    if (ViewState["Mobile"] != null)
                    {
                        com.Parameters.AddWithValue("@UserPwd", ViewState["pwd"].ToString());
                    }
                    else
                    {
                        com.Parameters.AddWithValue("@UserPwd", txtPassword.Text.ToString());
                    }
                }
                else
                {
                    com.Parameters.AddWithValue("@UserPwd", txtPassword.Text.ToString());
                }
                // com.Parameters.AddWithValue("@UserPwd", txtPassword.Text.ToString());
                com.Parameters.AddWithValue("@UserLevel", Session["LoginType"].ToString());
                if (HttpContext.Current.Session["LoginType"].ToString() != "CIRCLE" && HttpContext.Current.Session["LoginType"].ToString() != "KCDC" && HttpContext.Current.Session["LoginType"].ToString() != "KFDC" && HttpContext.Current.Session["LoginType"].ToString() != "WPD" && HttpContext.Current.Session["LoginType"].ToString() != "FSO" && HttpContext.Current.Session["LoginType"].ToString() != "DIV" && HttpContext.Current.Session["LoginType"].ToString() != "SUBDIV" && HttpContext.Current.Session["LoginType"].ToString() != "DRFO" && HttpContext.Current.Session["LoginType"].ToString() != "FG" && HttpContext.Current.Session["LoginType"].ToString() != "RANGE" && HttpContext.Current.Session["LoginType"].ToString() != "ICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVE" && HttpContext.Current.Session["LoginType"].ToString() != "DIVLS" && HttpContext.Current.Session["LoginType"].ToString() != "WP" && HttpContext.Current.Session["LoginType"].ToString() != "WPC" && HttpContext.Current.Session["LoginType"].ToString() != "RFO WP" && HttpContext.Current.Session["LoginType"].ToString() != "PCCF" && HttpContext.Current.Session["LoginType"].ToString() != "kfdc" && HttpContext.Current.Session["LoginType"].ToString() != "LR" && HttpContext.Current.Session["LoginType"].ToString() != "DIVICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVFOC")
                {
                    com.Parameters.AddWithValue("@UserType", "O");
                    com.Parameters.AddWithValue("@LoginDate", DateTime.Now.ToString("dd-MM-yyyy"));
                }
                else
                {
                    com.Parameters.AddWithValue("@UserType", "T");
                    com.Parameters.AddWithValue("@LoginDate", DateTime.Now.ToString("dd-MM-yyyy"));
                }
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(com);
                sda.Fill(dt);

                //int usercount = (Int32)com.ExecuteScalar();

                if (dt.Rows.Count == 0)
                {
                    lblError.Text = "Invalid userid or password";
                    return;
                }

                if (dt.Rows.Count >= 1)
                {

                    //Session["EmpName"] = dt.Rows[0]["EmployeeName"];
                    // Session["EmpDesg"] = dt.Rows[0]["EmployeeDesignation"];


                    Session["UserName"] = txtUsername.Text;
                    Session["Pwd"] = txtPassword.Text;
                    Session["Userid"] = dt.Rows[0]["Userid"];

                    SqlCommand cmd = new SqlCommand();
                    if (HttpContext.Current.Session["LoginType"].ToString() != "CIRCLE" && HttpContext.Current.Session["LoginType"].ToString() != "KCDC" && HttpContext.Current.Session["LoginType"].ToString() != "KFDC" && HttpContext.Current.Session["LoginType"].ToString() != "WPD" && HttpContext.Current.Session["LoginType"].ToString() != "FSO" && HttpContext.Current.Session["LoginType"].ToString() != "DIV" && HttpContext.Current.Session["LoginType"].ToString() != "SUBDIV" && HttpContext.Current.Session["LoginType"].ToString() != "DRFO" && HttpContext.Current.Session["LoginType"].ToString() != "FG" && HttpContext.Current.Session["LoginType"].ToString() != "RANGE" && HttpContext.Current.Session["LoginType"].ToString() != "ICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVE" && HttpContext.Current.Session["LoginType"].ToString() != "DIVLS" && HttpContext.Current.Session["LoginType"].ToString() != "WP" && HttpContext.Current.Session["LoginType"].ToString() != "WPC" && HttpContext.Current.Session["LoginType"].ToString() != "RFO WP" && HttpContext.Current.Session["LoginType"].ToString() != "PCCF" && HttpContext.Current.Session["LoginType"].ToString() != "kfdc" && HttpContext.Current.Session["LoginType"].ToString() != "LR" && HttpContext.Current.Session["LoginType"].ToString() != "DIVICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVFOC")
                    {
                        str = "Select * from tbl_UserDetail where UserId=@UserId";
                        cmd = new SqlCommand(str, con);
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@UserId", Session["Userid"]);
                    }
                    else
                    {
                        str = "select * from tbl_KFDEmployeesDetails where WorkingUnitName=@UserName and UserLevel=@UserLevel and UpTo is null";
                        cmd = new SqlCommand(str, con);
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@UserName", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                    }



                    DataTable dtUserDetails = new DataTable();
                    SqlDataAdapter sdaUserDetails = new SqlDataAdapter(cmd);
                    sdaUserDetails.Fill(dtUserDetails);

                    if (dtUserDetails.Rows.Count > 0)
                    {
                        if (HttpContext.Current.Session["LoginType"].ToString() != "CIRCLE" && HttpContext.Current.Session["LoginType"].ToString() != "KCDC" && HttpContext.Current.Session["LoginType"].ToString() != "KFDC" && HttpContext.Current.Session["LoginType"].ToString() != "WPC" && HttpContext.Current.Session["LoginType"].ToString() != "WPD" && HttpContext.Current.Session["LoginType"].ToString() != "FSO" && HttpContext.Current.Session["LoginType"].ToString() != "DIV" && HttpContext.Current.Session["LoginType"].ToString() != "SUBDIV" && HttpContext.Current.Session["LoginType"].ToString() != "DRFO" && HttpContext.Current.Session["LoginType"].ToString() != "FG" && HttpContext.Current.Session["LoginType"].ToString() != "RANGE" && HttpContext.Current.Session["LoginType"].ToString() != "ICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVE" && HttpContext.Current.Session["LoginType"].ToString() != "DIVLS" && HttpContext.Current.Session["LoginType"].ToString() != "WP" && HttpContext.Current.Session["LoginType"].ToString() != "RFO WP" && HttpContext.Current.Session["LoginType"].ToString() != "PCCF" && HttpContext.Current.Session["LoginType"].ToString() != "kfdc" && HttpContext.Current.Session["LoginType"].ToString() != "LR" && HttpContext.Current.Session["LoginType"].ToString() != "DIVICTRFO" && HttpContext.Current.Session["LoginType"].ToString() != "DIVFOC")
                        {
                            Session["CircleID"] = dtUserDetails.Rows[0]["CircleId"];

                            Session["DivisionID"] = dtUserDetails.Rows[0]["DivisionId"];

                            Session["RangeID"] = dtUserDetails.Rows[0]["RangeId"];
                            Session["SubDivisionId"] = dtUserDetails.Rows[0]["SubDivisionId"];
                            // Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                            Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                            // Session["ContactNo"] = dtUserDetails.Rows[0]["ContactNo"];
                            UserType = dtUserDetails.Rows[0]["UserLevel"].ToString();
                            Session["UserLevel"] = UserType;
                            Session["Officername"] = dtUserDetails.Rows[0]["OfficerName"];

                        }
                        else
                        {
                            Session["CircleID"] = dtUserDetails.Rows[0]["Circle"];

                            Session["DivisionID"] = dtUserDetails.Rows[0]["Division"];

                            Session["RangeID"] = dtUserDetails.Rows[0]["Range"];
                            Session["SubDivisionId"] = dtUserDetails.Rows[0]["SubDivision"];
                            // Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                            Session["WPID"] = dtUserDetails.Rows[0]["WorkingPlanID"];
                            // Session["ContactNo"] = dtUserDetails.Rows[0]["ContactNo"];
                            UserType = dtUserDetails.Rows[0]["UserLevel"].ToString();
                            Session["UserLevel"] = UserType;
                            Session["BeatID"] = dtUserDetails.Rows[0]["Beat"];
                            Session["SectionID"] = dtUserDetails.Rows[0]["Section"];
                            Session["WorkingUnitName"] = dtUserDetails.Rows[0]["WorkingUnitName"].ToString();

                            Session["Officername"] = dtUserDetails.Rows[0]["Name"];
                            Session["UserName"] = txtUsername.Text;
                            Session["StateId"] = dtUserDetails.Rows[0]["StateId"];

                            // Session["Name"] = txtLoginName.Text;
                            Session["Pwd"] = txtPassword.Text;
                            Session["Userid"] = dt.Rows[0]["Userid"];
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() != "")
                            {
                                SqlCommand cmd1 = new SqlCommand("insert into tbl_LoginLog (UserID,UserName,LoginDate,MobileNO) values(@UserID,@UserName,GETDATE(),@MobNO)", con);
                                cmd1.Parameters.AddWithValue("@UserID", Session["Userid"].ToString());
                                cmd1.Parameters.AddWithValue("@UserName", Session["UserName"].ToString());
                                cmd1.Parameters.AddWithValue("@MobNO", dtUserDetails.Rows[0]["MobileNO"].ToString());
                                con.Open();
                                cmd1.ExecuteNonQuery();
                                con.Close();
                                Session["RealOTP"] = txtPassword.Text;
                            }




                        }
                        //Session["OfficeID"] = dtUserDetails.Rows[0]["OfficeID"];


                        if (UserType == "Admin")
                        {


                        Response.Redirect("~/LoginHome.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;

                        //Response.Redirect("~/Admin/AdminHome.aspx");
                        }
                        else if (UserType == "DRFO")
                        {
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                //  Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                            // Response.Redirect("~/Section/SecClassificationRegister.aspx");
                            // string redirectUrl = "~/Section/SecClassificationRegister.aspx";

                            Response.Redirect("~/LoginHome.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;

                            //string redirectUrl = "~/Section/HomePage.aspx";
                            //    string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            //    ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                        }
                        else if (UserType == "CIRCLE")
                        {
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                Session["OfficeName"] = txtUsername.Text;
                            //  Response.Redirect("~/Circle/CircleClassificationRegister.aspx");
                            // string redirectUrl = "~/Circle/CircleClassificationRegister.aspx";

                            Response.Redirect("~/LoginHome.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;

                            //string redirectUrl = "~/LoginHome.aspx";
                            //    string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            //    ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                        }
                        else if (UserType == "FG")
                        {
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "~/UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                // Response.Redirect("~/Beat/frmBeatClassificationRegister.aspx");
                                // string redirectUrl = "~/Beat/frmBeatClassificationRegister.aspx";
                                string redirectUrl = "~/Beat/HomePage.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                        }
                        else if (UserType == "SuperAdmin")
                        {
                            //  Response.Redirect("~/SuperAdmin/SuperAdminHome.aspx");
                            string redirectUrl = "~/SuperAdmin/SuperAdminHome.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }

                        else if (ddlLoginType.SelectedItem.Value == "ICTRRSC")
                        {

                            Session["OfficeName"] = "ICT RRSC";

                            // Response.Redirect("~/ICTRRSC/RRSCDashboard.aspx");
                            string redirectUrl = "~/ICTRRSC/RRSCDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (ddlLoginType.SelectedItem.Value == "SSLR")
                        {

                            Session["OfficeName"] = "SSLR";

                            //  Response.Redirect("~/SSLR/SSLRInputsFromKFD.aspx");
                            string redirectUrl = "~/SSLR/SSLRInputsFromKFD.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }



                        else if (UserType == "kfdc")
                        {
                            Session["OfficeName"] = "kfdc";
                            //  Response.Redirect("~/KFDC/frmViewLeaseRegister.aspx");
                            string redirectUrl = "~/KFDC/frmViewLeaseRegister.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (UserType == "kcdc")
                        {
                            Session["OfficeName"] = "kcdc";
                            //  Response.Redirect("~/KCDC/ViewKCDCLeaseData.aspx");
                            string redirectUrl = "~/KCDC/ViewKCDCLeaseData.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (UserType == "mpm")
                        {
                            Session["OfficeName"] = "mpm";
                            //  Response.Redirect("~/MPM/ViewMPMLeaseRegisterData.aspx");
                            string redirectUrl = "~/MPM/ViewMPMLeaseRegisterData.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);


                        }
                        else if (UserType == "LR")
                        {
                            Session["OfficeName"] = "Land Records";
                            //Response.Redirect("~/LandRecords/frmViewClassificationRegister.aspx");
                            string redirectUrl = "~/LandRecords/frmViewClassificationRegister.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }


                        //else if (UserType == "DIV")
                        //{

                        //    //string strDiv;
                        //    //SqlCommand cmdDiv = new SqlCommand();
                        //    //con.Open();
                        //    //strDiv = "Select DIV_ID,DIV_ENAME from tbl_DivisionMaster where DIV_ID=@DIV_ID";
                        //    //cmdDiv = new SqlCommand(strDiv, con);
                        //    //cmdDiv.CommandType = CommandType.Text;
                        //    //cmdDiv.Parameters.AddWithValue("@DIV_ID", Session["DivisionID"]);

                        //    //DataTable dtDiv = new DataTable();
                        //    //SqlDataAdapter sdaDiv = new SqlDataAdapter(cmdDiv);
                        //    //sdaDiv.Fill(dtDiv);

                        //    //if (dtDiv.Rows.Count > 0)
                        //    //{

                        //    Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        //    Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                        //    //}
                        //    //else
                        //    //{

                        //    //}
                        //    //cmdDiv.Dispose();
                        //    //sdaDiv.Dispose();
                        //    //con.Close();
                        //    if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                        //    {
                        //        Session["un"] = txtUsername.Text;
                        //        Session["ul"] = ddlLoginType.SelectedItem.Value;

                        //     //   Response.Redirect("UpdateUserProfile.aspx");
                        //        string redirectUrl = "UpdateUserProfile.aspx";
                        //        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        //        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        //    }
                        //    else
                        //    {
                        //        //Response.Redirect("~/Division/DCFallDashboard.aspx");
                        //        //string redirectUrl = "~/Division/DCFallDashboard.aspx";
                        //        string redirectUrl = "~/Division/HomePage.aspx";
                        //        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        //        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        //    }

                        //}
                        else if (UserType == "DIVE")
                        {


                            Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                            Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];

                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                //  Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                // Response.Redirect("~/Division Establishment/DCFEstKFDEmployeesDetails.aspx");
                                string redirectUrl = "~/Division Establishment/DCFEstKFDEmployeesDetails.aspx";

                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }

                        }
                        else if (UserType == "DIVLS")
                        {
                            Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                            Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];

                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                //Response.Redirect("~/DivisionLand Section/DCFLandallDashboard.aspx");
                                string redirectUrl = "~/DivisionLand Section/DCFLandallDashboard.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);

                            }

                        }
                        else if (UserType == "DIV")
                        {

                            //string strDiv;
                            //SqlCommand cmdDiv = new SqlCommand();
                            //con.Open();
                            //strDiv = "Select DIV_ID,DIV_ENAME from tbl_DivisionMaster where DIV_ID=@DIV_ID";
                            //cmdDiv = new SqlCommand(strDiv, con);
                            //cmdDiv.CommandType = CommandType.Text;
                            //cmdDiv.Parameters.AddWithValue("@DIV_ID", Session["DivisionID"]);

                            //DataTable dtDiv = new DataTable();
                            //SqlDataAdapter sdaDiv = new SqlDataAdapter(cmdDiv);
                            //sdaDiv.Fill(dtDiv);

                            //if (dtDiv.Rows.Count > 0)
                            //{

                            Session["OfficeName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                            Session["DivName"] = dtUserDetails.Rows[0]["WorkingUnitName"];
                            //}
                            //else
                            //{

                            //}
                            //cmdDiv.Dispose();
                            //sdaDiv.Dispose();
                            //con.Close();
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                            // Response.Redirect("~/Division/DCFallDashboard.aspx");

                            Response.Redirect("~/LoginHome.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;

                            //string redirectUrl = "~/Division/HomePage.aspx";
                            //    string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            //    ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }

                        }
                        else if (UserType == "SUBDIV")
                        {


                            SqlCommand cmdDiv = new SqlCommand();
                            string strSubDiv, strDiv;
                            SqlCommand cmdSubdiv = new SqlCommand();
                            con.Open();
                            strSubDiv = "Select SUBDIV_ENAME,DIV_ID from tbl_SubDivisionMaster where SUBDIV_ID=@SUBDIV_ID";
                            cmdSubdiv = new SqlCommand(strSubDiv, con);
                            cmdSubdiv.CommandType = CommandType.Text;
                            cmdSubdiv.Parameters.AddWithValue("@SUBDIV_ID", Session["SubDivisionId"]);

                            DataTable dtSubdiv = new DataTable();
                            SqlDataAdapter sdaSubdiv = new SqlDataAdapter(cmdSubdiv);
                            sdaSubdiv.Fill(dtSubdiv);

                            if (dtSubdiv.Rows.Count > 0)
                            {
                                Session["OfficeName"] = dtSubdiv.Rows[0]["SUBDIV_ENAME"];
                                Session["DivisionID"] = dtSubdiv.Rows[0]["DIV_ID"];


                                strDiv = "Select DIV_ID,DIV_ENAME from tbl_DivisionMaster where DIV_ID=@DIV_ID";
                                cmdDiv = new SqlCommand(strDiv, con);
                                cmdDiv.CommandType = CommandType.Text;
                                cmdDiv.Parameters.AddWithValue("@DIV_ID", Session["DivisionID"]);

                                DataTable dtDiv = new DataTable();
                                SqlDataAdapter sdaDiv = new SqlDataAdapter(cmdDiv);
                                sdaDiv.Fill(dtDiv);

                                if (dtDiv.Rows.Count > 0)
                                {

                                    Session["DivName"] = dtDiv.Rows[0]["DIV_ENAME"];
                                }
                                else
                                {

                                }
                                cmdDiv.Dispose();
                                sdaDiv.Dispose();


                            }
                            else
                            {

                            }

                            cmdSubdiv.Dispose();
                            sdaSubdiv.Dispose();
                            con.Close();
                            // Response.Redirect("~/InPutOTP.aspx");
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                // Response.Redirect("~/SubDivision/ClassificationRegister.aspx");
                                string redirectUrl = "~/SubDivision/HomePage.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }

                        }
                        else if (UserType == "RANGE")
                        {
                            string strrange;
                            SqlCommand cmdrange = new SqlCommand();
                            con.Open();
                            strrange = "Select RANGE_ENAME from tbl_RangeMaster where RANGE_ID=@RANGE_ID";
                            cmdrange = new SqlCommand(strrange, con);
                            cmdrange.CommandType = CommandType.Text;
                            cmdrange.Parameters.AddWithValue("@RANGE_ID", Session["RangeID"]);

                            DataTable dtrange = new DataTable();
                            SqlDataAdapter sdarange = new SqlDataAdapter(cmdrange);
                            sdarange.Fill(dtrange);
                            if (dtrange.Rows.Count > 0)
                            {
                                Session["OfficeName"] = dtrange.Rows[0]["RANGE_ENAME"];
                            }

                            cmdrange.Dispose();
                            sdarange.Dispose();
                            con.Close();
                            ////Response.Redirect("~/InPutOTP.aspx");
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "" || dtUserDetails.Rows[0]["BSNLMobNo"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                //Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                //Response.Redirect("~/Range/RangeClassificationRegister.aspx");

                            Response.Redirect("~/LoginHome.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                            return;

                            //string redirectUrl = "~/Range/HomePage.aspx";
                            //string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            //    ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                        }
                        else if (UserType == "ICTRFO")
                        {
                            string strrange;
                            SqlCommand cmdrange = new SqlCommand();
                            con.Open();
                            strrange = "Select RANGE_ENAME from tbl_RangeMaster where RANGE_ID=@RANGE_ID";
                            cmdrange = new SqlCommand(strrange, con);
                            cmdrange.CommandType = CommandType.Text;
                            cmdrange.Parameters.AddWithValue("@RANGE_ID", Session["RangeID"]);

                            DataTable dtrange = new DataTable();
                            SqlDataAdapter sdarange = new SqlDataAdapter(cmdrange);
                            sdarange.Fill(dtrange);
                            if (dtrange.Rows.Count > 0)
                            {
                                Session["OfficeName"] = "RANGE ICT- " + dtrange.Rows[0]["RANGE_ENAME"];
                            }

                            cmdrange.Dispose();
                            sdarange.Dispose();
                            con.Close();
                            ////Response.Redirect("~/InPutOTP.aspx");
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                //Response.Redirect("~/ICTRFO/ICTRFOAllDashboard.aspx");
                                string redirectUrl = "~/ICTRFO/ICTRFOKFDEmployeesDetails.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }



                        }
                        else if (UserType == "WP" || UserType == "RFO WP")
                        {
                            string strWP;
                            SqlCommand cmdWP = new SqlCommand();
                            con.Open();
                            WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                            if (WPCircleID != "")
                            {
                                WPCircleID = WPCircleID.Substring(0, 3);
                            }

                            Session["WPCircleID"] = WPCircleID;

                            strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                            cmdWP = new SqlCommand(strWP, con);
                            cmdWP.CommandType = CommandType.Text;
                            cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                            DataTable dtWP = new DataTable();
                            SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                            sdaWP.Fill(dtWP);
                            if (dtWP.Rows.Count > 0)
                            {
                                Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                            }

                            cmdWP.Dispose();
                            sdaWP.Dispose();
                            con.Close();
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                //  Response.Redirect("~/WorkingPlan/CCFWPCCFICTDashboard.aspx");
                                string redirectUrl = "~/WorkingPlan/CCFWPCCFICTDashboard.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }

                        }
                        else if (UserType == "WPC")
                        {
                            string strWP;
                            SqlCommand cmdWP = new SqlCommand();
                            con.Open();
                            WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                            if (WPCircleID != "")
                            {
                                WPCircleID = WPCircleID.Substring(0, 3);
                            }

                            Session["WPCircleID"] = WPCircleID;

                            strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                            cmdWP = new SqlCommand(strWP, con);
                            cmdWP.CommandType = CommandType.Text;
                            cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                            DataTable dtWP = new DataTable();
                            SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                            sdaWP.Fill(dtWP);
                            if (dtWP.Rows.Count > 0)
                            {
                                Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                            }

                            cmdWP.Dispose();
                            sdaWP.Dispose();
                            con.Close();
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                //   Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                //Response.Redirect("~/WorkingPlanCircle/CCFWPCCFICTDashboard.aspx");
                                string redirectUrl = "~/WorkingPlanCircle/FSOWPSurveyDemarcDetails.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }

                        }

                        else if (UserType == "WPD")
                        {
                            string strWP;
                            SqlCommand cmdWP = new SqlCommand();
                            con.Open();
                            WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                            if (WPCircleID != "")
                            {
                                WPCircleID = WPCircleID.Substring(0, 3);
                            }

                            Session["WPCircleID"] = WPCircleID;

                            strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                            cmdWP = new SqlCommand(strWP, con);
                            cmdWP.CommandType = CommandType.Text;
                            cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                            DataTable dtWP = new DataTable();
                            SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                            sdaWP.Fill(dtWP);
                            if (dtWP.Rows.Count > 0)
                            {
                                Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                            }

                            cmdWP.Dispose();
                            sdaWP.Dispose();
                            con.Close();
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                // Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                // Response.Redirect("~/WorkingPlanDivision/CCFWPCCFICTDashboard.aspx");
                                string redirectUrl = "~/WorkingPlanDivision/CCFWPCCFICTDashboard.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }

                        }
                        else if (UserType == "FSO")
                        {
                            string strWP;
                            SqlCommand cmdWP = new SqlCommand();
                            con.Open();
                            WPCircleID = dtUserDetails.Rows[0]["Circle"].ToString();
                            if (WPCircleID != "")
                            {
                                WPCircleID = WPCircleID.Substring(0, 3);
                            }

                            Session["WPCircleID"] = WPCircleID;

                            strWP = "Select WorkingPlanCircleName from tblWorkingPlanCircleMaster where WorkingPlanCircleId=@WPID";
                            cmdWP = new SqlCommand(strWP, con);
                            cmdWP.CommandType = CommandType.Text;
                            cmdWP.Parameters.AddWithValue("@WPID", Session["WPID"]);

                            DataTable dtWP = new DataTable();
                            SqlDataAdapter sdaWP = new SqlDataAdapter(cmdWP);
                            sdaWP.Fill(dtWP);
                            if (dtWP.Rows.Count > 0)
                            {
                                Session["OfficeName"] = dtWP.Rows[0]["WorkingPlanCircleName"];

                            }

                            cmdWP.Dispose();
                            sdaWP.Dispose();
                            con.Close();
                            if (dtUserDetails.Rows[0]["MobileNO"].ToString() == "" || dtUserDetails.Rows[0]["KGIDNO"].ToString() == "")
                            {
                                Session["un"] = txtUsername.Text;
                                Session["ul"] = ddlLoginType.SelectedItem.Value;
                                //Response.Redirect("UpdateUserProfile.aspx");
                                string redirectUrl = "UpdateUserProfile.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }
                            else
                            {
                                //  Response.Redirect("~/FSO/frmFSODashboard.aspx");
                                string redirectUrl = "~/FSO/frmFSODashboard.aspx";
                                string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            }

                        }

                        else if (UserType == "HQ")
                        {
                            Session["OfficeName"] = "APCCF WORKING PLAN";
                            // Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                            string redirectUrl = "~/HQ/APCCFNotificationVerification.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (UserType == "DIVFOC")
                        {

                            // Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                            string redirectUrl = "~/FOC/FOCAddEncroachmentData.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (UserType == "DIVICTRFO")
                        {

                            // Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                            string redirectUrl = "~/DIVICTRFO/ICTForestRegister.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (UserType == "PCCF")
                        {
                            Session["OfficeName"] = "PCCF (HOFF)";
                            // Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                            string redirectUrl = "~/PCCF/HelpPage.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (UserType == "WL")
                        {
                            Session["OfficeName"] = "WildLife Wing";
                            //  Response.Redirect("~/WL/PARegister.aspx");
                            string redirectUrl = "~/WL/PARegister.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }

                        else if (UserType == "ICT")
                        {

                            Session["OfficeName"] = "ICTC";

                            //  Response.Redirect("~/InPutOTP.aspx");
                            // Response.Redirect("~/ICT/ICTDashboard.aspx");
                            string redirectUrl = "~/ICT/ICTDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                            //}
                        }

                        else if (UserType == "RRSC")
                        {
                            Session["OfficeName"] = "RRSC";
                            // Response.Redirect("~/RRSC/RRSCDashboard.aspx");
                            string redirectUrl = "~/RRSC/RRSCDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }
                        else if (UserType == "KSRSAC")
                        {
                            Session["OfficeName"] = "KSRSAC";
                            // Response.Redirect("~/KSRSAC/KSRSACAranyaSoochiDashBoard.aspx");
                            string redirectUrl = "~/KSRSAC/KSRSACAranyaSoochiDashBoard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }

                        else if (UserType == "ICTWorks")
                        {

                            Session["OfficeName"] = "ICTC";

                            //  Response.Redirect("~/ICT Works/ICTWorksDashboard.aspx");
                            string redirectUrl = "~/ICT Works/ICTWorksDashboard.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }

                        else if (UserType == "CCFICT")
                        {

                            Session["OfficeName"] = "CCF ICT";

                            // Response.Redirect("~/CCFICT/CCFICTForestCategoryExtentReport.aspx");
                            string redirectUrl = "~/CCFICT/CCFICTForestCategoryExtentReport.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }

                        else if (UserType == "PR")
                        {

                            Session["OfficeName"] = "APCCF P&R";

                            // Response.Redirect("~/APCCFPR/APCCFPRKFDEmployeeDetails.aspx");
                            string redirectUrl = "~/APCCFPR/APCCFPRKFDEmployeeDetails.aspx";
                            string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                            ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                        }

                    }
                    else
                    {

                    }
                    cmd.Dispose();
                    sdaUserDetails.Dispose();
                    con.Close();


                }


            }
            if (ddlLoginType.SelectedValue == "HQ" || ddlLoginType.SelectedValue == "PR")
            {
                string UserType = "";
                SqlCommand cmd = new SqlCommand();
                string str = "Select * from tbl_UserMaster UM where UserName=@UserName and OTP=@UserPwd";
                cmd = new SqlCommand(str, con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@UserName", txtUsername.Text);
                cmd.Parameters.AddWithValue("@UserPwd", txtPassword.Text);
                DataTable dtWP = new DataTable();
                SqlDataAdapter sdaWP = new SqlDataAdapter(cmd);
                sdaWP.Fill(dtWP);
                if (dtWP.Rows.Count > 0)
                {
                    if (ddlLoginType.SelectedValue == "HQ")
                    {
                        Session["OfficeName"] = "APCCF WORKING PLAN";
                        // Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                        string redirectUrl = "~/HQ/APCCFNotificationVerification.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                    }
                    if (ddlLoginType.SelectedValue == "PR")
                    {
                        Session["OfficeName"] = "APCCF P&R";
                        // Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                        string redirectUrl = "~/APCCFPR/APCCFPRKFDEmployeeDetails.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                    }
                    if (ddlLoginType.SelectedValue == "LR")
                    {
                        Session["OfficeName"] = "LAND RECORDS";
                        // Response.Redirect("~/HQ/APCCFNotificationVerification.aspx");
                        string redirectUrl = "~/LandRecords/frmViewClassificationRegister.aspx";
                        string resolvedUrl = Page.ResolveUrl(redirectUrl); // Resolving the relative URL to absolute
                        ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", "openPageInNewTab('" + resolvedUrl + "');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Password is not valid');", true);
                    }
                }
            }
        }
        protected void lnkGenerateOTP_Click(object sender, EventArgs e)
        {
            if (ddlLoginType.SelectedItem.Text == "CIRCLE" || ddlLoginType.SelectedItem.Text == "FOREST SETTLEMENT OFFICE" || ddlLoginType.SelectedItem.Text == "DIVISION" || ddlLoginType.SelectedItem.Text == "SUBDIVISION" || ddlLoginType.SelectedItem.Text == "RANGE" || ddlLoginType.SelectedItem.Text == "SECTION" || ddlLoginType.SelectedItem.Text == "BEAT" || ddlLoginType.SelectedItem.Text == "WORKING PLAN UNIT" || ddlLoginType.SelectedItem.Text == "RANGE ICT" || ddlLoginType.SelectedItem.Value == "WPD" || ddlLoginType.SelectedItem.Value == "DIVLS" || ddlLoginType.SelectedItem.Value == "PCCF" || ddlLoginType.SelectedItem.Value == "KFDC" || ddlLoginType.SelectedItem.Text == "LAND RECORDS" || ddlLoginType.SelectedItem.Text == "DIVICTRFO" || ddlLoginType.SelectedItem.Text == "DIVFOC" || ddlLoginType.SelectedItem.Text == "KCDC UNIT" || ddlLoginType.SelectedItem.Text == "KFDC UNIT")
            {
                string str12 = "select *  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name  and UserLevel=@UserLevel and upto is null";
                SqlCommand cmd = new SqlCommand(str12, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@Name", hdnsearchVal.Value);
                cmd.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    //string UserLevel = dt.Rows[0]["UserLevel"].ToString();
                    string LoginDate = dt.Rows[0]["LoginDate"].ToString();
                    //string UserName = dt.Rows[0]["UserName"].ToString();
                    //string MobileNO = dt.Rows[0]["MobileNO"].ToString();
                    string date1 = DateTime.Now.ToString("dd-MM-yyyy");
                    string OTP = dt.Rows[0]["OTP"].ToString();
                    int result1 = Convert.ToInt16(date1.Substring(0, date1.Length - 8).ToString());
                    string strToPhNo = "";
                    //if (LoginDate != "")
                    //{
                    // int result2 = Convert.ToInt16(LoginDate.Substring(0, date1.Length - 8).ToString());


                    //if (ViewState["Mobile"].ToString() == "")
                    //    {
                    //        ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('Please Update Your BSNL Mobile Number.');", true);
                    //        Session["un"] = txtUsername.Text;
                    //        Session["ul"] = ddlLoginType.SelectedItem.Value;
                    //        Response.Redirect("UpdateUserProfile.aspx");
                    //    }
                    if (OTP == "" || LoginDate != date1)
                    {
                        lnkGenerateOTP.Visible = true;
                        btnOTPSubmit.Visible = false;
                        String username = "";
                        String password = "";
                        String senderid = "";
                        String template_id = "";

                        String secureKey = "7d307b28-2330-45c6-9ec8-2a44c6493f80"; ;


                        // password = "kfdict@1234";


                        string sms = "";
                        Random r = new Random();
                        int randNum = r.Next(1000000);
                        sms = randNum.ToString("D6");
                        string a = HttpContext.Current.Session["LoginType"].ToString();
                        string date = DateTime.Now.ToString("_dd-MM-yyyy_hh.mm.ss");
                        // int count = 0;
                        string Msg = "";
                        Msg = "OTP For GSFIS Login is " + sms + " .";
                        threadMail = new Thread(() => sendmail(ViewState["EmailID"].ToString(), Msg));
                        threadMail.Start();


                        string strMessage = "OTP for login to Karnataka Geo Spatial Forest Information System (KGSFIS) for UserName:" + txtUsername.Text + "" + " and OTP is" + "" + randNum + "" + "and" + "" + "DateTime:" + date + "." + "-KFDICT";

                        if (ViewState["Mobile"].ToString() != "" && ViewState["MobileStatus"].ToString() == "Active")
                        {
                            strToPhNo = ViewState["Mobile"].ToString();
                        }
                        if (ViewState["MobileStatus"].ToString() == "Inactive" && ViewState["EmpPersonalMobileNo"].ToString() != "")
                        {
                            strToPhNo = ViewState["EmpPersonalMobileNo"].ToString();
                        }
                        // string strToPhNo = "9164571555";
                        username = "Mobile_1-KFDICT";
                        password = "kfdict@1234";
                        senderid = "KFDICT";
                        secureKey = "7d307b28-2330-45c6-9ec8-2a44c6493f80";
                        template_id = "1107169908370433974"; // "1107166435639997501"; //'1107166765073074689'-LATEST 7 NOV


                        try
                        {
                            string smsresponse = ""; string IsSmsSuccess = "";
                            smsresponse = objSMSHttpPostClient.sendOTPMSG(username, password, senderid, strToPhNo, strMessage, secureKey, template_id);

                            if (smsresponse.Contains("402") == true)
                            {
                                IsSmsSuccess = "SMS is sent";

                                Session["IsSmsSuccess"] = IsSmsSuccess;

                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Page", "alert('SMS is sent to Concerned Officer!' );", true);
                            }
                            if (smsresponse.Contains("402") == false)
                            {
                                IsSmsSuccess = "SMS is not sent, please send it through resend_sms link below";
                            }
                            ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('OTP Successfully Sent To Your Mobile Number.');", true);
                            // sendSMS();
                            Session["OTP"] = sms;
                            Session["Msg"] = Msg;
                            // Session["Name"] = dt.Rows[0]["Name"].ToString();
                            Session["EmailID"] = ViewState["EmailID"].ToString();
                            Session["ContactNO"] = ViewState["Mobile"].ToString();
                            //// Session["KGIDNO"] = ViewState["KGIDNO"].ToString();
                            txtPassword.Visible = true;
                            //sendSMS();
                            btnOTPSubmit.Visible = true;
                            btnSubmit.Visible = false;
                            //   lnkGenerateOTP.Visible = false;
                            SqlCommand cmd1 = new SqlCommand("Update tbl_KFDEmployeesDetails set OTP=@OTP,LoginDate=@LoginDate where WorkingUnitName=@Name and UserLevel=@UserLevel and UpTo is null", con);
                            cmd1.CommandType = CommandType.Text;
                            con.Open();
                            cmd1.Parameters.AddWithValue("@OTP", sms);
                            cmd1.Parameters.AddWithValue("@Name", txtUsername.Text);
                            cmd1.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                            cmd1.Parameters.AddWithValue("@LoginDate", DateTime.Now.ToString("dd-MM-yyyy"));
                            int resultS = cmd1.ExecuteNonQuery();

                            con.Close();

                        }

                        catch (Exception ex)
                        {
                            throw ex;
                        }


                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Page", "alert('ODP is already exists!, Please Use same for Entire Day');", true);
                        lnkGenerateOTP.Visible = false;
                        btnOTPSubmit.Visible = true;
                        return;
                    }

                }


            }
            if (ddlLoginType.SelectedItem.Text == "WORKING PLAN WING" || ddlLoginType.SelectedItem.Text == "Forest Conservation Wing" || ddlLoginType.SelectedItem.Text == "WildLifeWing" || ddlLoginType.SelectedItem.Text == "APCCF P&R")
            {
                string str12 = "select * from tbl_UserMaster where UserName=@UserName";
                SqlCommand cmd = new SqlCommand(str12, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@UserName", txtUsername.Text);

                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    //string UserLevel = dt.Rows[0]["UserLevel"].ToString();
                    string LoginDate = dt.Rows[0]["LoginDate"].ToString();
                    //string UserName = dt.Rows[0]["UserName"].ToString();
                    //string MobileNO = dt.Rows[0]["MobileNO"].ToString();
                    string date1 = DateTime.Now.ToString("dd-MM-yyyy");
                    string OTP = dt.Rows[0]["OTP"].ToString();
                    int result1 = Convert.ToInt16(date1.Substring(0, date1.Length - 8).ToString());
                    string strToPhNo = "";
                    //if (LoginDate != "")
                    //{
                    // int result2 = Convert.ToInt16(LoginDate.Substring(0, date1.Length - 8).ToString());


                    //if (ViewState["Mobile"].ToString() == "")
                    //    {
                    //        ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('Please Update Your BSNL Mobile Number.');", true);
                    //        Session["un"] = txtUsername.Text;
                    //        Session["ul"] = ddlLoginType.SelectedItem.Value;
                    //        Response.Redirect("UpdateUserProfile.aspx");
                    //    }
                    if (OTP == "" || LoginDate != date1)
                    {
                        lnkGenerateOTP.Visible = true;
                        btnOTPSubmit.Visible = false;
                        String username = "";
                        String password = "";
                        String senderid = "";
                        String template_id = "";

                        String secureKey = "7d307b28-2330-45c6-9ec8-2a44c6493f80"; ;


                        // password = "kfdict@1234";


                        string sms = "";
                        Random r = new Random();
                        int randNum = r.Next(1000000);
                        sms = randNum.ToString("D6");
                        string a = HttpContext.Current.Session["LoginType"].ToString();
                        string date = DateTime.Now.ToString("_dd-MM-yyyy_hh.mm.ss");
                        // int count = 0;
                        string Msg = "";
                        Msg = "OTP For GSFIS Login is " + sms + " .";
                        //  threadMail = new Thread(() => sendmail(ViewState["EmailID"].ToString(), Msg));
                        //  threadMail.Start();


                        string strMessage = "OTP for login to Karnataka Geo Spatial Forest Information System (KGSFIS) for UserName:" + txtUsername.Text + "" + " and OTP is" + "" + randNum + "" + "and" + "" + "DateTime:" + date + "." + "-KFDICT";

                        if (ViewState["HQMobileNO"].ToString() != "")
                        {
                            strToPhNo = ViewState["HQMobileNO"].ToString();
                        }

                        // string strToPhNo = "9164571555";
                        username = "Mobile_1-KFDICT";
                        password = "kfdict@1234";
                        senderid = "KFDICT";
                        secureKey = "7d307b28-2330-45c6-9ec8-2a44c6493f80";
                        template_id = "1107169908370433974"; // "1107166435639997501"; //'1107166765073074689'-LATEST 7 NOV


                        try
                        {
                            string smsresponse = ""; string IsSmsSuccess = "";
                            smsresponse = objSMSHttpPostClient.sendOTPMSG(username, password, senderid, strToPhNo, strMessage, secureKey, template_id);

                            if (smsresponse.Contains("402") == true)
                            {
                                IsSmsSuccess = "SMS is sent";

                                Session["IsSmsSuccess"] = IsSmsSuccess;

                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "Page", "alert('SMS is sent to Concerned Officer!' );", true);
                            }
                            if (smsresponse.Contains("402") == false)
                            {
                                IsSmsSuccess = "SMS is not sent, please send it through resend_sms link below";
                            }
                            ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('OTP Successfully Sent To Your Mobile Number.');", true);
                            // sendSMS();
                            Session["OTP"] = sms;
                            Session["Msg"] = Msg;
                            // Session["Name"] = dt.Rows[0]["Name"].ToString();
                            //    Session["EmailID"] = ViewState["EmailID"].ToString();
                            //     Session["ContactNO"] = ViewState["Mobile"].ToString();
                            //// Session["KGIDNO"] = ViewState["KGIDNO"].ToString();
                            txtPassword.Visible = true;
                            //sendSMS();
                            btnOTPSubmit.Visible = true;
                            btnSubmit.Visible = false;
                            //   lnkGenerateOTP.Visible = false;
                            SqlCommand cmd1 = new SqlCommand("Update tbl_UserMaster set OTP=@OTP,LoginDate=@LoginDate where UserName=@Name ", con);
                            cmd1.CommandType = CommandType.Text;
                            con.Open();
                            cmd1.Parameters.AddWithValue("@OTP", sms);
                            cmd1.Parameters.AddWithValue("@Name", txtUsername.Text);
                            cmd1.Parameters.AddWithValue("@LoginDate", DateTime.Now.ToString("dd-MM-yyyy"));
                            int resultS = cmd1.ExecuteNonQuery();

                            con.Close();

                        }

                        catch (Exception ex)
                        {
                            throw ex;
                        }


                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Page", "alert('ODP is already exists!, Please Use same for Entire Day');", true);
                        lnkGenerateOTP.Visible = false;
                        btnOTPSubmit.Visible = true;
                        return;
                    }

                }
            }
        }

        protected void sendSMS()
        {
            // string str12 = "select * from tbl_KFDEmployeesDetails where WorkingUnitName=@WUnit and UpTo is null";
            string str12 = "select LoginDate from tbl_KFDEmployeesDetails where UserLevel='DIV'  and UpTo is null and WorkingUnitName='Bangalore Urban'";
            SqlCommand cmd = new SqlCommand(str12, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            cmd.Parameters.AddWithValue("@WUnit", txtUsername.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                //string UserLevel = dt.Rows[0]["UserLevel"].ToString();
                string LoginDate = dt.Rows[0]["LoginDate"].ToString();
                //string UserName = dt.Rows[0]["UserName"].ToString();
                //string MobileNO = dt.Rows[0]["MobileNO"].ToString();
                string date1 = DateTime.Now.ToString("dd-MM-yyyy");
                string result1 = date1.Substring(0, date1.Length - 8).ToString();
                // string result2 = LoginDate.Substring(0, date1.Length - 8).ToString();
                int checkdate = 0;
                // checkdate=Convert.ToInt16(result1)-Convert.ToInt16(result2);
                if (checkdate == 0)
                {

                    string Username; string KGIDNo; string OTP = ""; string date;

                    date = DateTime.Now.ToString("_dd-MM-yyyy_hh.mm.ss");
                    // Username = ViewState["Username"].ToString();
                    //  KGIDNo = ViewState["KGIDNO"].ToString();

                    //   string link = "Link:"; string URL = "http://117.252.94.131/FC";

                    string strMessage = "Message from Karnataka Geo Spatial Forest Information System (KGSFIS) for" + txtUsername.Text + "" + "is " + " " + ViewState["KGIDNO"] + "" + "on DateTime:" + "" + date + "." + "-KFDICT";

                    // string strMessage = OfficerDesignation + " " + OfficerName + " You have been assigned FILE NO: " + FC_file_No + " for FC Monitoring. Task period From:" + TaskFromDate + " To:" + TaskToDate + " . " + "Username: " + Username + " and Password: " + Password + ". " + link + URL + " From-O/o PCCF(FC)";

                    // string strToPhNo = "9164571555";
                    string strToPhNo = ViewState["Mobile"].ToString();
                    //  string strToPhNo = "9164571555";
                    String username = "Mobile_1-KFDICT";
                    String password = "kfdict@1234";
                    String senderid = "KFDICT";
                    String secureKey = "7d307b28-2330-45c6-9ec8-2a44c6493f80";
                    String template_id = "1107169908635808918"; // "1107166435639997501"; //'1107166765073074689'-LATEST 7 NOV


                    try
                    {
                        string smsresponse = ""; string IsSmsSuccess = "";
                        smsresponse = objSMSHttpPostClient.sendOTPMSG(username, password, senderid, strToPhNo, strMessage, secureKey, template_id);

                        if (smsresponse.Contains("402") == true)
                        {
                            IsSmsSuccess = "SMS is sent";

                            Session["IsSmsSuccess"] = IsSmsSuccess;

                            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Page", "alert('SMS is sent to Concerned Officer!' );", true);
                        }
                        if (smsresponse.Contains("402") == false)
                        {
                            IsSmsSuccess = "SMS is not sent, please send it through resend_sms link below";
                        }

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
        }

        protected void sendSMSold(string MobileNumber, string Msg)
        {
            string strKey = "e1d371fc-13df-4417-96f8-5e6c9707bca0";
            string strFrom = "94498433421";

            string strMessage = Msg;

            string strTo = MobileNumber;
            string strSendSMSUrl = string.Empty;
            string strOutput = string.Empty;
            try
            {
                //  strSendSMSUrl = "http://smspush.openhouseplatform.com/smsmessaging/1/outbound/tel%3A%2BKFDICT/requests";

                strSendSMSUrl = "https://msdgweb.mgov.gov.in/esms/sendsmsrequestDLT/tel%3A%2BKFDICT/requests";

                string strMainContent = "{\"outboundSMSMessageRequest\":{\"address\":[\"tel:!address!\"],\"senderAddress\":\"tel:KFDICT\",\"outboundSMSTextMessage\":{\"message\":\"!message!\"},\"clientCorrelator\":\"\",\"receiptRequest\": {\"notifyURL\":\"\",\"callbackData\":\"$(callbackData)\"},\"messageType\":\"\",\"senderName\":\"\"}}";


                strMainContent = strMainContent.Replace("!address!", strTo).Replace("!sendername!", HttpUtility.UrlEncode(strFrom)).Replace("!key!", strKey).Replace("!message!", strMessage);
                HttpWebRequest objReq = WebRequest.Create(strSendSMSUrl) as HttpWebRequest;
                objReq.Method = "POST";
                objReq.Timeout = 50000;
                objReq.ContentType = "application/json";
                byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(strMainContent);
                objReq.ContentLength = byteArray.Length;
                objReq.Headers.Add("key", strKey);
                using (Stream dataStream = objReq.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                }
                using (HttpWebResponse objRes = objReq.GetResponse() as HttpWebResponse)
                {
                    StreamReader objSr = new StreamReader(objRes.GetResponseStream());
                    strOutput = objSr.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                threadSms.Abort();
                throw ex;
            }

        }
        protected void sendmail(string Email, string Msg)
        {
            try
            {
                MailMessage mm = new MailMessage("gsfisalerts@gmail.com", Email);
                mm.IsBodyHtml = true;
                mm.Subject = "GSFIS Login OTP";

                string list = "OTP For GSFIS Login is :" + Msg;


                mm.Body = list;

                mm.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "smtp.gmail.com";
                smtp.EnableSsl = true;
                System.Net.NetworkCredential credentials = new System.Net.NetworkCredential();
                smtp.UseDefaultCredentials = false;
                credentials.UserName = "gsfisalerts@gmail.com";
                credentials.Password = "Gsfis@2018";

                smtp.Credentials = credentials;
                smtp.Port = 587;
                smtp.Send(mm);
            }
            catch (Exception ex)
            {
                threadMail.Abort();
            }

        }
        protected void lnkHdnSubmit_Click(object sender, EventArgs e)
        {
            if (ddlLoginType.SelectedItem.Value == "CIRCLE" || ddlLoginType.SelectedItem.Value == "WPD" || ddlLoginType.SelectedItem.Value == "FSO" || ddlLoginType.SelectedItem.Value == "DIV" || ddlLoginType.SelectedItem.Value == "SUBDIV" || ddlLoginType.SelectedItem.Value == "RANGE" || ddlLoginType.SelectedItem.Value == "DRFO" || ddlLoginType.SelectedItem.Value == "FG" || ddlLoginType.SelectedItem.Value == "ICTRFO" || ddlLoginType.SelectedItem.Value == "DIVE" || ddlLoginType.SelectedItem.Value == "DIVLS" || ddlLoginType.SelectedValue == "WP" || ddlLoginType.SelectedValue == "RFO WP" || ddlLoginType.SelectedValue == "PCCF" || ddlLoginType.SelectedValue == "KFDC" || ddlLoginType.SelectedValue == "LR" || ddlLoginType.SelectedValue == "DIVICTRFO" || ddlLoginType.SelectedValue == "DIVFOC" || ddlLoginType.SelectedValue == "KFDC UNIT" || ddlLoginType.SelectedValue == "KCDC")
            {
                string str = "select Substring(MobileNO,1,5) as MobileNo,BSNLMobNo,EmailID,Name,KGIDNO,MobileStatus,WorkingUnitName  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name  and UserLevel=@UserLevel and upto is null";
                SqlCommand cmd = new SqlCommand(str, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                cmd.Parameters.AddWithValue("@Name", hdnsearchVal.Value);
                cmd.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string str12 = "select Upper(WorkingUnitName) as WorkingUnitName,*  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name  and UserLevel=@UserLevel and upto is null";
                    SqlCommand cmdd = new SqlCommand(str12, con);
                    SqlDataAdapter da1 = new SqlDataAdapter(cmdd);
                    cmdd.Parameters.AddWithValue("@Name", hdnsearchVal.Value);
                    cmdd.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    if (dt1.Rows.Count > 0)
                    {

                        string date1 = DateTime.Now.ToString("dd-MM-yyyy");
                        int result1 = Convert.ToInt16(date1.Substring(0, date1.Length - 8).ToString());



                        string MobileNo = dt1.Rows[0]["BSNLMobNo"].ToString();
                        string EmpPersonalMobileNo = dt1.Rows[0]["MobileNO"].ToString();
                        if (MobileNo != "")
                        {
                            // Image1.Visible = true;
                            string MobNo = MobileNo.Substring(0, MobileNo.Length - 5).ToString();
                            string newImageUrl = dt1.Rows[0]["Photo"].ToString();
                            string wunitname = dt1.Rows[0]["WorkingUnitName"].ToString();
                            string UserLevel = dt1.Rows[0]["UserLevel"].ToString();
                            // string script = string.Format("document.getElementById('{0}').src = '{1}';", Image1.ClientID, newImageUrl);
                            if (UserLevel == "DIV")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "DIVISION" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "CIRCLE")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "CIRCLE" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "SUBDIV")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "SUB DIVISION" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "RANGE")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "RANGE" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "DRFO")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "SECTION" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "FG")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "BEAT" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "WP")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "WORKING UNIT" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "DIVICTRFO")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "DIVFOC")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }

                            ViewState["Mobile"] = dt1.Rows[0]["BSNLMobNo"].ToString();
                            ViewState["MobileStatus"] = dt1.Rows[0]["MobileStatus"].ToString();
                            ViewState["EmpPersonalMobileNo"] = dt1.Rows[0]["MobileNO"].ToString();
                            ViewState["EmailID"] = dt1.Rows[0]["EmailID"].ToString();
                            //ViewState["KGIDNO"] = dt.Rows[0]["KGIDNO"].ToString();
                            string str13 = "select *  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name  and UserLevel=@UserLevel and upto is null";
                            SqlCommand cmdd1 = new SqlCommand(str13, con);
                            SqlDataAdapter da2 = new SqlDataAdapter(cmdd1);
                            cmdd1.Parameters.AddWithValue("@Name", hdnsearchVal.Value);
                            cmdd1.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                            DataTable dt2 = new DataTable();
                            da2.Fill(dt2);
                            if (dt2.Rows.Count > 0)
                            {
                                lnkGenerateOTP.Visible = true;
                            }
                            else
                            {
                                btnSubmit.Visible = false;
                                btnOTPSubmit.Visible = false;
                                txtUsername.Visible = true;
                                txtPassword.Visible = true;
                                //  btnSubmit.Visible = true;
                                Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                            }
                        }
                        if (EmpPersonalMobileNo != "")
                        {
                            string MobNo = EmpPersonalMobileNo.Substring(0, EmpPersonalMobileNo.Length - 5).ToString();
                            string UserLevel = dt1.Rows[0]["UserLevel"].ToString();
                            string wunitname = dt1.Rows[0]["WorkingUnitName"].ToString();
                            if (UserLevel == "DIV")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "DIVISION" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "CIRCLE")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "CIRCLE" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "SUBDIV")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "SUB DIVISION" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "RANGE")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "RANGE" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "DRFO")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "SECTION" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "FG")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "BEAT" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "WP")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + wunitname + ' ' + "WORKING UNIT" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "DIVICTRFO")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            if (UserLevel == "DIVFOC")
                            {
                                string Msg = "GEO-SPATIAL FOREST INFORMATION SYSTEM" + "\\n" + "Officer Name:" + dt1.Rows[0]["Name"].ToString() + "\\n" + "Personal Mobile No:" + EmpPersonalMobileNo;
                                ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);
                            }
                            ViewState["Mobile"] = dt1.Rows[0]["BSNLMobNo"].ToString();
                            ViewState["MobileStatus"] = dt1.Rows[0]["MobileStatus"].ToString();
                            ViewState["EmpPersonalMobileNo"] = dt1.Rows[0]["MobileNO"].ToString();
                            ViewState["EmailID"] = dt1.Rows[0]["EmailID"].ToString();
                            //ViewState["KGIDNO"] = dt.Rows[0]["KGIDNO"].ToString();
                            string str13 = "select *  from tbl_KFDEmployeesDetails where WorkingUnitName=@Name  and UserLevel=@UserLevel and upto is null";
                            SqlCommand cmdd1 = new SqlCommand(str13, con);
                            SqlDataAdapter da2 = new SqlDataAdapter(cmdd1);
                            cmdd1.Parameters.AddWithValue("@Name", hdnsearchVal.Value);
                            cmdd1.Parameters.AddWithValue("@UserLevel", ddlLoginType.SelectedItem.Value);
                            DataTable dt2 = new DataTable();
                            da2.Fill(dt2);
                            if (dt2.Rows.Count > 0)
                            {
                                lnkGenerateOTP.Visible = true;
                            }
                            else
                            {
                                btnSubmit.Visible = false;
                                btnOTPSubmit.Visible = false;
                                txtUsername.Visible = true;
                                txtPassword.Visible = true;
                                //  btnSubmit.Visible = true;
                                Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                            }
                        }
                        else
                        {
                            lnkGenerateOTP.Visible = true;
                            btnOTPSubmit.Visible = false;
                            btnSubmit.Visible = false;
                            txtUsername.Visible = true;
                            txtPassword.Visible = true;
                            // btnSubmit.Visible = true;
                            Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                            //ScriptManager.RegisterStartupScript(this, GetType(), "AlertCode", "alert('Please Update BSNL Mobile Number", true);
                            //return;
                        }

                        //txtPassword.Attributes["placeholder"] = "KGIDNO";


                    }
                    if (dt.Rows[0]["KGIDNO"].ToString() == "")
                    {
                        lnkGenerateOTP.Visible = true;
                        btnSubmit.Visible = false;
                        btnOTPSubmit.Visible = false;
                        txtUsername.Visible = true;
                        txtPassword.Visible = true;
                        // btnSubmit.Visible = true;
                        Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                        //  txtPassword.Attributes["placeholder"] = "Password";
                    }

                    else
                    {
                        string MobileNo = dt1.Rows[0]["MobileNO"].ToString();
                        if (MobileNo != "")
                        {
                            string MobNo = MobileNo.Substring(0, MobileNo.Length - 5).ToString();
                            string Msg = "Officer Name:" + dt.Rows[0]["Name"].ToString() + " Mob No:" + MobNo + "xxxxx";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);

                            ViewState["Mobile"] = dt.Rows[0]["BSNLMobNo"].ToString();
                            ViewState["MobileStatus"] = dt.Rows[0]["MobileStatus"].ToString();
                            ViewState["EmailID"] = dt.Rows[0]["EmailID"].ToString();
                            ViewState["KGIDNO"] = dt.Rows[0]["KGIDNO"].ToString();
                            btnSubmit.Visible = false;
                            btnOTPSubmit.Visible = false;
                            lnkGenerateOTP.Visible = true;
                            txtUsername.Visible = true;
                            txtPassword.Visible = true;
                            //  btnSubmit.Visible = true;
                            Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                            //// txtPassword.Attributes["placeholder"] = "KGIDNO";
                        }
                        else
                        {
                            lnkGenerateOTP.Visible = true;
                            btnOTPSubmit.Visible = false;
                            btnSubmit.Visible = false;
                            txtUsername.Visible = true;
                            txtPassword.Visible = true;
                            // btnSubmit.Visible = true;
                            Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                            //txtPassword.Attributes["placeholder"] = "Password";
                        }
                    }

                }
                else
                {
                    lnkGenerateOTP.Visible = true;
                    btnOTPSubmit.Visible = false;
                    btnSubmit.Visible = false;
                    txtUsername.Visible = true;
                    txtPassword.Visible = true;
                    // btnSubmit.Visible = true;
                    Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                    //txtPassword.Attributes["placeholder"] = "Password";
                }
            }
            if (ddlLoginType.SelectedItem.Value == "HQ" || ddlLoginType.SelectedItem.Value == "PR")
            {
                string str12 = "select * from tbl_UserMaster where UserName=@UserName";
                SqlCommand cmdd = new SqlCommand(str12, con);
                SqlDataAdapter da1 = new SqlDataAdapter(cmdd);

                cmdd.Parameters.AddWithValue("@UserName", txtUsername.Text);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {
                    lnkGenerateOTP.Visible = true;
                    string date1 = DateTime.Now.ToString("dd-MM-yyyy");
                    int result1 = Convert.ToInt16(date1.Substring(0, date1.Length - 8).ToString());

                    string MobileNo = dt1.Rows[0]["MobileNO"].ToString();

                    if (MobileNo != "")
                    {
                        string MobNo = MobileNo.ToString();

                        string Msg = "Officer Name:" + dt1.Rows[0]["UserName"].ToString() + "\\n" + "Department BSNL Mobile No:" + MobileNo;
                        ScriptManager.RegisterStartupScript(this, GetType(), "Success", "alert('" + Msg + "')", true);

                        ViewState["HQMobileNO"] = dt1.Rows[0]["MobileNO"].ToString();

                    }
                    else
                    {
                        lnkGenerateOTP.Visible = true;
                        btnOTPSubmit.Visible = false;
                        btnSubmit.Visible = false;
                        txtUsername.Visible = true;
                        txtPassword.Visible = true;
                        // btnSubmit.Visible = true;
                        Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                        //txtPassword.Attributes["placeholder"] = "Password";
                    }
                }
                else
                {
                    lnkGenerateOTP.Visible = true;
                    btnOTPSubmit.Visible = false;
                    btnSubmit.Visible = false;
                    txtUsername.Visible = true;
                    txtPassword.Visible = true;
                    // btnSubmit.Visible = true;
                    Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                    //txtPassword.Attributes["placeholder"] = "Password";
                }
            }
            else
            {
                btnSubmit.Visible = false;
                lnkGenerateOTP.Visible = true;
                btnOTPSubmit.Visible = false;
                txtUsername.Visible = true;
                txtPassword.Visible = true;
                //  btnSubmit.Visible = true;
                Session["LoginType"] = ddlLoginType.SelectedItem.Value;
                // txtPassword.Attributes["placeholder"] = "Password";
            }
        }


    }
