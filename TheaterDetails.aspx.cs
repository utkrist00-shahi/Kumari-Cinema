using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    public partial class TheaterDetails : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "THEATRE_ID"; }
            set { ViewState["SortExpression"] = value; }
        }

        private string SortDirection
        {
            get { return ViewState["SortDirection"] as string ?? "ASC"; }
            set { ViewState["SortDirection"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheaters();
            }
        }

        private void LoadTheaters()
        {
            try
            {
                string query = string.Format(@"SELECT * FROM THEATRE ORDER BY {0} {1}", SortExpression, SortDirection);

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvTheaters.DataSource = dt;
                            gvTheaters.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading theaters: " + ex.Message, false);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO THEATRE (THEATRE_ID, THEATRE_NAME, THEATRE_CITY, THEATRE_ADDRESS, THEATRE_CONTACT_NUMBER)
                                 VALUES (THEATRE_SEQ.NEXTVAL, :name, :city, :address, :contact)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":name", txtTheaterName.Text));
                        cmd.Parameters.Add(new OracleParameter(":city", txtCity.Text ?? ""));
                        cmd.Parameters.Add(new OracleParameter(":address", txtAddress.Text ?? ""));
                        cmd.Parameters.Add(new OracleParameter(":contact", txtContactNumber.Text ?? ""));
                        
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Theater added successfully!", true);
                ClearForm();
                LoadTheaters();
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding theater: " + ex.Message, false);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"UPDATE THEATRE SET THEATRE_NAME = :name, THEATRE_CITY = :city, 
                                 THEATRE_ADDRESS = :address, THEATRE_CONTACT_NUMBER = :contact
                                 WHERE THEATRE_ID = :theatreId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":name", txtTheaterName.Text));
                        cmd.Parameters.Add(new OracleParameter(":city", txtCity.Text ?? ""));
                        cmd.Parameters.Add(new OracleParameter(":address", txtAddress.Text ?? ""));
                        cmd.Parameters.Add(new OracleParameter(":contact", txtContactNumber.Text ?? ""));
                        cmd.Parameters.Add(new OracleParameter(":theatreId", Convert.ToInt32(hfTheaterId.Value)));
                        
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Theater updated successfully!", true);
                ClearForm();
                LoadTheaters();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating theater: " + ex.Message, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvTheaters_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int theatreId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditTheater")
            {
                LoadTheaterForEdit(theatreId);
            }
            else if (e.CommandName == "DeleteTheater")
            {
                DeleteTheater(theatreId);
            }
        }

        private void LoadTheaterForEdit(int theatreId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT * FROM THEATRE WHERE THEATRE_ID = :theatreId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":theatreId", theatreId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfTheaterId.Value = theatreId.ToString();
                                txtTheaterName.Text = reader["THEATRE_NAME"]?.ToString() ?? "";
                                txtCity.Text = reader["THEATRE_CITY"]?.ToString() ?? "";
                                txtAddress.Text = reader["THEATRE_ADDRESS"]?.ToString() ?? "";
                                txtContactNumber.Text = reader["THEATRE_CONTACT_NUMBER"]?.ToString() ?? "";

                                lblFormTitle.Text = "Edit Theater";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading theater: " + ex.Message, false);
            }
        }

        private void DeleteTheater(int theatreId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM THEATRE WHERE THEATRE_ID = :theatreId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":theatreId", theatreId));
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Theater deleted successfully!", true);
                LoadTheaters();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting theater: " + ex.Message, false);
            }
        }

        protected void gvTheaters_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTheaters.PageIndex = e.NewPageIndex;
            LoadTheaters();
        }

        protected void gvTheaters_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (SortExpression == e.SortExpression)
            {
                SortDirection = SortDirection == "ASC" ? "DESC" : "ASC";
            }
            else
            {
                SortExpression = e.SortExpression;
                SortDirection = "ASC";
            }
            LoadTheaters();
        }

        private void ClearForm()
        {
            hfTheaterId.Value = "";
            txtTheaterName.Text = "";
            txtCity.Text = "";
            txtAddress.Text = "";
            txtContactNumber.Text = "";

            lblFormTitle.Text = "Add New Theater";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            lblMessage.Visible = true;
        }
    }
}
