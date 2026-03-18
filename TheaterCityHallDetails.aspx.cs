using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// Theater and Hall Management page - CRUD operations for THEATRE and HALL tables
    /// Test cases:
    /// 1. Insert theater: "CinePlex Downtown", city "New York"
    /// 2. Insert hall: "Screen 1" with capacity 200 linked to a theater
    /// 3. Verify FK integrity - hall must have valid theatre_id
    /// </summary>
    public partial class TheaterCityHallDetails : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        // Theater sorting
        private string TheaterSortExpression
        {
            get { return ViewState["TheaterSortExpression"] as string ?? "THEATRE_ID"; }
            set { ViewState["TheaterSortExpression"] = value; }
        }
        private string TheaterSortDirection
        {
            get { return ViewState["TheaterSortDirection"] as string ?? "ASC"; }
            set { ViewState["TheaterSortDirection"] = value; }
        }

        // Hall sorting
        private string HallSortExpression
        {
            get { return ViewState["HallSortExpression"] as string ?? "HALL_ID"; }
            set { ViewState["HallSortExpression"] = value; }
        }
        private string HallSortDirection
        {
            get { return ViewState["HallSortDirection"] as string ?? "ASC"; }
            set { ViewState["HallSortDirection"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTheaterGrid();
                BindHallGrid();
                LoadTheaterDropdown();
            }
        }

        #region Theater CRUD Operations

        private void BindTheaterGrid()
        {
            try
            {
                string query = $@"SELECT THEATRE_ID, THEATRE_NAME, THEATRE_CITY, THEATRE_ADDRESS, THEATRE_CONTACT_NUMBER 
                                  FROM THEATRE ORDER BY {TheaterSortExpression} {TheaterSortDirection}";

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
                ShowMessage($"Error loading theaters: {ex.Message}", false);
            }
        }

        protected void btnInsertTheater_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string query = @"INSERT INTO THEATRE (THEATRE_ID, THEATRE_NAME, THEATRE_CITY, THEATRE_ADDRESS, THEATRE_CONTACT_NUMBER) 
                                 VALUES (THEATRE_SEQ.NEXTVAL, :theatreName, :theatreCity, :theatreAddress, :contactNumber)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":theatreName", txtTheaterName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":theatreCity", string.IsNullOrEmpty(txtTheaterCity.Text) ? (object)DBNull.Value : txtTheaterCity.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":theatreAddress", string.IsNullOrEmpty(txtTheaterAddress.Text) ? (object)DBNull.Value : txtTheaterAddress.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":contactNumber", string.IsNullOrEmpty(txtTheaterContact.Text) ? (object)DBNull.Value : txtTheaterContact.Text.Trim()));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Theater added successfully!", true);
                            ClearTheaterForm();
                            BindTheaterGrid();
                            LoadTheaterDropdown();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding theater: {ex.Message}", false);
            }
        }

        protected void btnUpdateTheater_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int theaterId = Convert.ToInt32(hfTheaterId.Value);
                string query = @"UPDATE THEATRE SET THEATRE_NAME = :theatreName, THEATRE_CITY = :theatreCity, 
                                 THEATRE_ADDRESS = :theatreAddress, THEATRE_CONTACT_NUMBER = :contactNumber 
                                 WHERE THEATRE_ID = :theatreId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":theatreName", txtTheaterName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":theatreCity", string.IsNullOrEmpty(txtTheaterCity.Text) ? (object)DBNull.Value : txtTheaterCity.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":theatreAddress", string.IsNullOrEmpty(txtTheaterAddress.Text) ? (object)DBNull.Value : txtTheaterAddress.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":contactNumber", string.IsNullOrEmpty(txtTheaterContact.Text) ? (object)DBNull.Value : txtTheaterContact.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":theatreId", theaterId));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Theater updated successfully!", true);
                            ClearTheaterForm();
                            BindTheaterGrid();
                            LoadTheaterDropdown();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating theater: {ex.Message}", false);
            }
        }

        protected void gvTheaters_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int theaterId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditTheater")
            {
                LoadTheaterForEdit(theaterId);
            }
            else if (e.CommandName == "DeleteTheater")
            {
                DeleteTheater(theaterId);
            }
        }

        private void LoadTheaterForEdit(int theaterId)
        {
            try
            {
                string query = "SELECT * FROM THEATRE WHERE THEATRE_ID = :theatreId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":theatreId", theaterId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfTheaterId.Value = reader["THEATRE_ID"].ToString();
                                txtTheaterName.Text = reader["THEATRE_NAME"]?.ToString();
                                txtTheaterCity.Text = reader["THEATRE_CITY"]?.ToString();
                                txtTheaterAddress.Text = reader["THEATRE_ADDRESS"]?.ToString();
                                txtTheaterContact.Text = reader["THEATRE_CONTACT_NUMBER"]?.ToString();

                                lblTheaterFormTitle.Text = "Edit Theater";
                                btnInsertTheater.Visible = false;
                                btnUpdateTheater.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading theater: {ex.Message}", false);
            }
        }

        private void DeleteTheater(int theaterId)
        {
            try
            {
                string query = "DELETE FROM THEATRE WHERE THEATRE_ID = :theatreId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":theatreId", theaterId));
                        int result = cmd.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            ShowMessage("Theater deleted successfully!", true);
                            BindTheaterGrid();
                            LoadTheaterDropdown();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    ShowMessage("Cannot delete theater: Theater has associated halls.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error deleting theater: {ex.Message}", false);
            }
        }

        protected void btnCancelTheater_Click(object sender, EventArgs e)
        {
            ClearTheaterForm();
        }

        protected void gvTheaters_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTheaters.PageIndex = e.NewPageIndex;
            BindTheaterGrid();
        }

        protected void gvTheaters_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (TheaterSortExpression == e.SortExpression)
            {
                TheaterSortDirection = TheaterSortDirection == "ASC" ? "DESC" : "ASC";
            }
            else
            {
                TheaterSortExpression = e.SortExpression;
                TheaterSortDirection = "ASC";
            }
            BindTheaterGrid();
        }

        private void ClearTheaterForm()
        {
            hfTheaterId.Value = string.Empty;
            txtTheaterName.Text = string.Empty;
            txtTheaterCity.Text = string.Empty;
            txtTheaterAddress.Text = string.Empty;
            txtTheaterContact.Text = string.Empty;

            lblTheaterFormTitle.Text = "Add New Theater";
            btnInsertTheater.Visible = true;
            btnUpdateTheater.Visible = false;
        }

        #endregion

        #region Hall CRUD Operations

        private void LoadTheaterDropdown()
        {
            try
            {
                string query = "SELECT THEATRE_ID, THEATRE_NAME || ' - ' || NVL(THEATRE_CITY, 'N/A') AS DISPLAY_NAME FROM THEATRE ORDER BY THEATRE_NAME";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ddlTheaterForHall.DataSource = dt;
                            ddlTheaterForHall.DataTextField = "DISPLAY_NAME";
                            ddlTheaterForHall.DataValueField = "THEATRE_ID";
                            ddlTheaterForHall.DataBind();

                            ddlTheaterForHall.Items.Insert(0, new ListItem("-- Select Theater --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading theaters: {ex.Message}", false);
            }
        }

        private void BindHallGrid()
        {
            try
            {
                string query = $@"SELECT h.HALL_ID, h.HALL_NAME, t.THEATRE_NAME, h.HALL_CAPACITY, h.HALL_SEAT_LAYOUT, h.THEATRE_ID
                                  FROM HALL h 
                                  LEFT JOIN THEATRE t ON h.THEATRE_ID = t.THEATRE_ID 
                                  ORDER BY {HallSortExpression} {HallSortDirection}";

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
                ShowMessage($"Error loading halls: {ex.Message}", false);
            }
        }

        protected void btnInsertHall_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string query = @"INSERT INTO HALL (HALL_ID, HALL_NAME, HALL_CAPACITY, HALL_SEAT_LAYOUT, THEATRE_ID) 
                                 VALUES (HALL_SEQ.NEXTVAL, :hallName, :hallCapacity, :seatLayout, :theatreId)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallName", txtHallName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":hallCapacity", Convert.ToInt32(txtHallCapacity.Text)));
                        cmd.Parameters.Add(new OracleParameter(":seatLayout", string.IsNullOrEmpty(txtHallSeatLayout.Text) ? (object)DBNull.Value : txtHallSeatLayout.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":theatreId", Convert.ToInt32(ddlTheaterForHall.SelectedValue)));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Hall added successfully!", true);
                            ClearHallForm();
                            BindHallGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding hall: {ex.Message}", false);
            }
        }

        protected void btnUpdateHall_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int hallId = Convert.ToInt32(hfHallId.Value);
                string query = @"UPDATE HALL SET HALL_NAME = :hallName, HALL_CAPACITY = :hallCapacity, 
                                 HALL_SEAT_LAYOUT = :seatLayout, THEATRE_ID = :theatreId WHERE HALL_ID = :hallId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallName", txtHallName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":hallCapacity", Convert.ToInt32(txtHallCapacity.Text)));
                        cmd.Parameters.Add(new OracleParameter(":seatLayout", string.IsNullOrEmpty(txtHallSeatLayout.Text) ? (object)DBNull.Value : txtHallSeatLayout.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":theatreId", Convert.ToInt32(ddlTheaterForHall.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":hallId", hallId));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Hall updated successfully!", true);
                            ClearHallForm();
                            BindHallGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating hall: {ex.Message}", false);
            }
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
                string query = "SELECT * FROM HALL WHERE HALL_ID = :hallId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallId", hallId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfHallId.Value = reader["HALL_ID"].ToString();
                                txtHallName.Text = reader["HALL_NAME"]?.ToString();
                                txtHallCapacity.Text = reader["HALL_CAPACITY"]?.ToString();
                                txtHallSeatLayout.Text = reader["HALL_SEAT_LAYOUT"]?.ToString();
                                
                                if (reader["THEATRE_ID"] != DBNull.Value)
                                {
                                    ddlTheaterForHall.SelectedValue = reader["THEATRE_ID"].ToString();
                                }

                                lblHallFormTitle.Text = "Edit Hall";
                                btnInsertHall.Visible = false;
                                btnUpdateHall.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading hall: {ex.Message}", false);
            }
        }

        private void DeleteHall(int hallId)
        {
            try
            {
                string query = "DELETE FROM HALL WHERE HALL_ID = :hallId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallId", hallId));
                        int result = cmd.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            ShowMessage("Hall deleted successfully!", true);
                            BindHallGrid();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    ShowMessage("Cannot delete hall: Hall has associated shows.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error deleting hall: {ex.Message}", false);
            }
        }

        protected void btnCancelHall_Click(object sender, EventArgs e)
        {
            ClearHallForm();
        }

        protected void gvHalls_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvHalls.PageIndex = e.NewPageIndex;
            BindHallGrid();
        }

        protected void gvHalls_Sorting(object sender, GridViewSortEventArgs e)
        {
            if (HallSortExpression == e.SortExpression)
            {
                HallSortDirection = HallSortDirection == "ASC" ? "DESC" : "ASC";
            }
            else
            {
                HallSortExpression = e.SortExpression;
                HallSortDirection = "ASC";
            }
            BindHallGrid();
        }

        private void ClearHallForm()
        {
            hfHallId.Value = string.Empty;
            txtHallName.Text = string.Empty;
            txtHallCapacity.Text = string.Empty;
            txtHallSeatLayout.Text = string.Empty;
            ddlTheaterForHall.SelectedIndex = 0;

            lblHallFormTitle.Text = "Add New Hall";
            btnInsertHall.Visible = true;
            btnUpdateHall.Visible = false;
        }

        #endregion

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            lblMessage.Visible = true;
        }
    }
}
