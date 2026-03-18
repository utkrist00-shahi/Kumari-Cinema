using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    public partial class HallDetails : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "HALL_ID"; }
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
                LoadHalls();
            }
        }

        private void LoadTheaters()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT THEATRE_ID, THEATRE_NAME FROM THEATRE ORDER BY THEATRE_NAME", conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            ddlTheater.DataSource = dt;
                            ddlTheater.DataTextField = "THEATRE_NAME";
                            ddlTheater.DataValueField = "THEATRE_ID";
                            ddlTheater.DataBind();
                            ddlTheater.Items.Insert(0, new ListItem("-- Select Theater --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading theaters: " + ex.Message, false);
            }
        }

        private void LoadHalls()
        {
            try
            {
                string query = string.Format(@"SELECT h.HALL_ID, h.HALL_NAME, h.HALL_CAPACITY, h.HALL_SEAT_LAYOUT, t.THEATRE_NAME
                                 FROM HALL h
                                 JOIN THEATRE t ON h.THEATRE_ID = t.THEATRE_ID
                                 ORDER BY {0} {1}", SortExpression, SortDirection);

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvHalls.DataSource = dt;
                            gvHalls.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading halls: " + ex.Message, false);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"INSERT INTO HALL (HALL_ID, HALL_NAME, HALL_CAPACITY, HALL_SEAT_LAYOUT, THEATRE_ID)
                                 VALUES (HALL_SEQ.NEXTVAL, :name, :capacity, :layout, :theatreId)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":name", txtHallName.Text));
                        cmd.Parameters.Add(new OracleParameter(":capacity", Convert.ToInt32(txtCapacity.Text)));
                        cmd.Parameters.Add(new OracleParameter(":layout", txtSeatLayout.Text ?? ""));
                        cmd.Parameters.Add(new OracleParameter(":theatreId", Convert.ToInt32(ddlTheater.SelectedValue)));
                        
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Hall added successfully!", true);
                ClearForm();
                LoadHalls();
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding hall: " + ex.Message, false);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"UPDATE HALL SET HALL_NAME = :name, HALL_CAPACITY = :capacity, 
                                 HALL_SEAT_LAYOUT = :layout, THEATRE_ID = :theatreId
                                 WHERE HALL_ID = :hallId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":name", txtHallName.Text));
                        cmd.Parameters.Add(new OracleParameter(":capacity", Convert.ToInt32(txtCapacity.Text)));
                        cmd.Parameters.Add(new OracleParameter(":layout", txtSeatLayout.Text ?? ""));
                        cmd.Parameters.Add(new OracleParameter(":theatreId", Convert.ToInt32(ddlTheater.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":hallId", Convert.ToInt32(hfHallId.Value)));
                        
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Hall updated successfully!", true);
                ClearForm();
                LoadHalls();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating hall: " + ex.Message, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvHalls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int hallId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditHall")
            {
                LoadHallForEdit(hallId);
            }
            else if (e.CommandName == "DeleteHall")
            {
                DeleteHall(hallId);
            }
        }

        private void LoadHallForEdit(int hallId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT * FROM HALL WHERE HALL_ID = :hallId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallId", hallId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfHallId.Value = hallId.ToString();
                                ddlTheater.SelectedValue = reader["THEATRE_ID"].ToString();
                                txtHallName.Text = reader["HALL_NAME"]?.ToString() ?? "";
                                txtCapacity.Text = reader["HALL_CAPACITY"]?.ToString() ?? "";
                                txtSeatLayout.Text = reader["HALL_SEAT_LAYOUT"]?.ToString() ?? "";

                                lblFormTitle.Text = "Edit Hall";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading hall: " + ex.Message, false);
            }
        }

        private void DeleteHall(int hallId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM HALL WHERE HALL_ID = :hallId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallId", hallId));
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Hall deleted successfully!", true);
                LoadHalls();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting hall: " + ex.Message, false);
            }
        }

        protected void gvHalls_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvHalls.PageIndex = e.NewPageIndex;
            LoadHalls();
        }

        protected void gvHalls_Sorting(object sender, GridViewSortEventArgs e)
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
            LoadHalls();
        }

        private void ClearForm()
        {
            hfHallId.Value = "";
            ddlTheater.SelectedIndex = 0;
            txtHallName.Text = "";
            txtCapacity.Text = "";
            txtSeatLayout.Text = "";

            lblFormTitle.Text = "Add New Hall";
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
