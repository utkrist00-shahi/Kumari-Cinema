using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// Showtime Management page - CRUD operations for SHOW table
    /// Features:
    /// - Auto-calculation of show_end_time based on show_start_time + movie_duration
    /// - DropDownList for movie and hall selection (FK relationships)
    /// Test cases:
    /// 1. Insert: Create show for "Inception" at "Screen 1" starting at 7:00 PM
    /// 2. Verify end time calculation: 7:00 PM + 148 min = 9:28 PM
    /// 3. Update: Change show time
    /// </summary>
    public partial class ShowtimesDetails : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "SHOW_ID"; }
            set { ViewState["SortExpression"] = value; }
        }

        private string SortDirection
        {
            get { return ViewState["SortDirection"] as string ?? "DESC"; }
            set { ViewState["SortDirection"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovieDropdown();
                LoadHallDropdown();
                BindShowGrid();
            }
        }

        /// <summary>
        /// Load movies into dropdown with title display
        /// </summary>
        private void LoadMovieDropdown()
        {
            try
            {
                string query = "SELECT MOVIE_ID, MOVIE_TITLE || ' (' || MOVIE_DURATION || ' min)' AS DISPLAY_NAME, MOVIE_DURATION FROM MOVIE ORDER BY MOVIE_TITLE";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ddlMovie.DataSource = dt;
                            ddlMovie.DataTextField = "DISPLAY_NAME";
                            ddlMovie.DataValueField = "MOVIE_ID";
                            ddlMovie.DataBind();

                            ddlMovie.Items.Insert(0, new ListItem("-- Select Movie --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading movies: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load halls into dropdown with theater name
        /// </summary>
        private void LoadHallDropdown()
        {
            try
            {
                string query = @"SELECT h.HALL_ID, h.HALL_NAME || ' - ' || t.THEATRE_NAME AS DISPLAY_NAME 
                                 FROM HALL h 
                                 JOIN THEATRE t ON h.THEATRE_ID = t.THEATRE_ID 
                                 ORDER BY t.THEATRE_NAME, h.HALL_NAME";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ddlHall.DataSource = dt;
                            ddlHall.DataTextField = "DISPLAY_NAME";
                            ddlHall.DataValueField = "HALL_ID";
                            ddlHall.DataBind();

                            ddlHall.Items.Insert(0, new ListItem("-- Select Hall --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading halls: {ex.Message}", false);
            }
        }

        /// <summary>
        /// When movie selection changes, display duration
        /// </summary>
        protected void ddlMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlMovie.SelectedValue))
            {
                int duration = GetMovieDuration(Convert.ToInt32(ddlMovie.SelectedValue));
                lblMovieDuration.Text = duration.ToString();
                
                // Auto-calculate end time if start time is set
                if (!string.IsNullOrEmpty(txtShowStartTime.Text))
                {
                    CalculateEndTime();
                }
            }
            else
            {
                lblMovieDuration.Text = "N/A";
            }
        }

        /// <summary>
        /// Get movie duration from database
        /// </summary>
        private int GetMovieDuration(int movieId)
        {
            try
            {
                string query = "SELECT MOVIE_DURATION FROM MOVIE WHERE MOVIE_ID = :movieId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));
                        object result = cmd.ExecuteScalar();
                        return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Calculate end time button click
        /// </summary>
        protected void btnCalculateEndTime_Click(object sender, EventArgs e)
        {
            CalculateEndTime();
        }

        /// <summary>
        /// Calculate show_end_time = show_start_time + movie_duration
        /// </summary>
        private void CalculateEndTime()
        {
            if (!string.IsNullOrEmpty(ddlMovie.SelectedValue) && !string.IsNullOrEmpty(txtShowStartTime.Text))
            {
                int duration = GetMovieDuration(Convert.ToInt32(ddlMovie.SelectedValue));
                DateTime startTime;
                
                if (DateTime.TryParse(txtShowStartTime.Text, out startTime))
                {
                    DateTime endTime = startTime.AddMinutes(duration);
                    txtShowEndTime.Text = endTime.ToString("yyyy-MM-ddTHH:mm");
                    ShowMessage($"End time calculated: {endTime:g} (Duration: {duration} min)", true);
                }
            }
            else
            {
                ShowMessage("Please select a movie and set start time first.", false);
            }
        }

        /// <summary>
        /// Bind shows data to GridView
        /// </summary>
        private void BindShowGrid()
        {
            try
            {
                string query = $@"SELECT s.SHOW_ID, s.SHOW_DATE, s.SHOW_TIME, s.SHOW_START_TIME, s.SHOW_END_TIME,
                                  m.MOVIE_TITLE, h.HALL_NAME, s.MOVIE_ID, s.HALL_ID
                                  FROM SHOW s
                                  LEFT JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                  LEFT JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                  ORDER BY {SortExpression} {SortDirection}";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvShows.DataSource = dt;
                            gvShows.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading shows: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Insert new show using parameterized query
        /// </summary>
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                // Calculate end time if not set
                if (string.IsNullOrEmpty(txtShowEndTime.Text))
                {
                    CalculateEndTime();
                }

                string query = @"INSERT INTO SHOW (SHOW_ID, SHOW_DATE, SHOW_TIME, SHOW_START_TIME, SHOW_END_TIME, MOVIE_ID, HALL_ID) 
                                 VALUES (SHOW_SEQ.NEXTVAL, :showDate, :showTime, :startTime, :endTime, :movieId, :hallId)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":showDate", DateTime.Parse(txtShowDate.Text)));
                        cmd.Parameters.Add(new OracleParameter(":showTime", string.IsNullOrEmpty(txtShowTime.Text) ? (object)DBNull.Value : txtShowTime.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":startTime", DateTime.Parse(txtShowStartTime.Text)));
                        cmd.Parameters.Add(new OracleParameter(":endTime", string.IsNullOrEmpty(txtShowEndTime.Text) ? (object)DBNull.Value : DateTime.Parse(txtShowEndTime.Text)));
                        cmd.Parameters.Add(new OracleParameter(":movieId", Convert.ToInt32(ddlMovie.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":hallId", Convert.ToInt32(ddlHall.SelectedValue)));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Showtime added successfully!", true);
                            ClearForm();
                            BindShowGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding showtime: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Update existing show
        /// </summary>
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int showId = Convert.ToInt32(hfShowId.Value);
                string query = @"UPDATE SHOW SET SHOW_DATE = :showDate, SHOW_TIME = :showTime, 
                                 SHOW_START_TIME = :startTime, SHOW_END_TIME = :endTime, 
                                 MOVIE_ID = :movieId, HALL_ID = :hallId WHERE SHOW_ID = :showId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":showDate", DateTime.Parse(txtShowDate.Text)));
                        cmd.Parameters.Add(new OracleParameter(":showTime", string.IsNullOrEmpty(txtShowTime.Text) ? (object)DBNull.Value : txtShowTime.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":startTime", DateTime.Parse(txtShowStartTime.Text)));
                        cmd.Parameters.Add(new OracleParameter(":endTime", string.IsNullOrEmpty(txtShowEndTime.Text) ? (object)DBNull.Value : DateTime.Parse(txtShowEndTime.Text)));
                        cmd.Parameters.Add(new OracleParameter(":movieId", Convert.ToInt32(ddlMovie.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":hallId", Convert.ToInt32(ddlHall.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":showId", showId));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Showtime updated successfully!", true);
                            ClearForm();
                            BindShowGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating showtime: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Handle GridView row commands
        /// </summary>
        protected void gvShows_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int showId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditShow")
            {
                LoadShowForEdit(showId);
            }
            else if (e.CommandName == "DeleteShow")
            {
                DeleteShow(showId);
            }
        }

        /// <summary>
        /// Load show data into form for editing
        /// </summary>
        private void LoadShowForEdit(int showId)
        {
            try
            {
                string query = "SELECT * FROM SHOW WHERE SHOW_ID = :showId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":showId", showId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfShowId.Value = reader["SHOW_ID"].ToString();
                                
                                if (reader["MOVIE_ID"] != DBNull.Value)
                                {
                                    ddlMovie.SelectedValue = reader["MOVIE_ID"].ToString();
                                    int duration = GetMovieDuration(Convert.ToInt32(reader["MOVIE_ID"]));
                                    lblMovieDuration.Text = duration.ToString();
                                }
                                
                                if (reader["HALL_ID"] != DBNull.Value)
                                {
                                    ddlHall.SelectedValue = reader["HALL_ID"].ToString();
                                }
                                
                                if (reader["SHOW_DATE"] != DBNull.Value)
                                {
                                    txtShowDate.Text = Convert.ToDateTime(reader["SHOW_DATE"]).ToString("yyyy-MM-dd");
                                }
                                
                                txtShowTime.Text = reader["SHOW_TIME"]?.ToString();
                                
                                if (reader["SHOW_START_TIME"] != DBNull.Value)
                                {
                                    txtShowStartTime.Text = Convert.ToDateTime(reader["SHOW_START_TIME"]).ToString("yyyy-MM-ddTHH:mm");
                                }
                                
                                if (reader["SHOW_END_TIME"] != DBNull.Value)
                                {
                                    txtShowEndTime.Text = Convert.ToDateTime(reader["SHOW_END_TIME"]).ToString("yyyy-MM-ddTHH:mm");
                                }

                                lblFormTitle.Text = "Edit Showtime";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading showtime: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Delete show from database
        /// </summary>
        private void DeleteShow(int showId)
        {
            try
            {
                string query = "DELETE FROM SHOW WHERE SHOW_ID = :showId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":showId", showId));
                        int result = cmd.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            ShowMessage("Showtime deleted successfully!", true);
                            BindShowGrid();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    ShowMessage("Cannot delete showtime: Showtime has associated bookings.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error deleting showtime: {ex.Message}", false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvShows_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvShows.PageIndex = e.NewPageIndex;
            BindShowGrid();
        }

        protected void gvShows_Sorting(object sender, GridViewSortEventArgs e)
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
            BindShowGrid();
        }

        private void ClearForm()
        {
            hfShowId.Value = string.Empty;
            ddlMovie.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            txtShowDate.Text = string.Empty;
            txtShowTime.Text = string.Empty;
            txtShowStartTime.Text = string.Empty;
            txtShowEndTime.Text = string.Empty;
            lblMovieDuration.Text = "N/A";

            lblFormTitle.Text = "Add New Showtime";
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
