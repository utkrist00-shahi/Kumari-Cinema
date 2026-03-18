using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// Theater Movies page - Complex query to display movies showing at specific halls
    /// 
    /// SQL Query (parameterized with :hallId):
    /// SELECT h.hall_id, h.hall_name, th.theatre_name, th.theatre_city,
    ///        s.show_id, s.show_date, s.show_time, m.movie_title, m.movie_genre
    /// FROM hall h
    /// JOIN theatre th ON h.theatre_id = th.theatre_id
    /// JOIN show s ON h.hall_id = s.hall_id
    /// JOIN movie m ON s.movie_id = m.movie_id
    /// WHERE h.hall_id = :hallId;
    /// </summary>
    public partial class TheaterCityHallMovie : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "SHOW_DATE"; }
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
                LoadHallDropdown();
            }
        }

        /// <summary>
        /// Get day of week from date
        /// </summary>
        protected string GetDayOfWeek(object dateObj)
        {
            if (dateObj != null && dateObj != DBNull.Value)
            {
                DateTime date = Convert.ToDateTime(dateObj);
                return date.DayOfWeek.ToString();
            }
            return "N/A";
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
        /// Handle hall selection change
        /// </summary>
        protected void ddlHall_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlHall.SelectedValue))
            {
                int hallId = Convert.ToInt32(ddlHall.SelectedValue);
                LoadHallDetails(hallId);
                LoadMovies(hallId);
                LoadGenreSummary(hallId);
                pnlHallDetails.Visible = true;
                pnlStats.Visible = true;
                pnlGenreSummary.Visible = true;
            }
            else
            {
                pnlHallDetails.Visible = false;
                pnlStats.Visible = false;
                pnlGenreSummary.Visible = false;
                gvMovies.DataSource = null;
                gvMovies.DataBind();
            }
        }

        /// <summary>
        /// Load hall and theater details
        /// </summary>
        private void LoadHallDetails(int hallId)
        {
            try
            {
                string query = @"SELECT h.HALL_NAME, h.HALL_CAPACITY, h.HALL_SEAT_LAYOUT,
                                 t.THEATRE_NAME, t.THEATRE_CITY
                                 FROM HALL h
                                 JOIN THEATRE t ON h.THEATRE_ID = t.THEATRE_ID
                                 WHERE h.HALL_ID = :hallId";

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
                                lblHallName.Text = reader["HALL_NAME"]?.ToString() ?? "N/A";
                                lblTheaterName.Text = reader["THEATRE_NAME"]?.ToString() ?? "N/A";
                                lblTheaterCity.Text = reader["THEATRE_CITY"]?.ToString() ?? "N/A";
                                lblHallCapacity.Text = reader["HALL_CAPACITY"]?.ToString() ?? "N/A";
                                lblSeatLayout.Text = reader["HALL_SEAT_LAYOUT"]?.ToString() ?? "N/A";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading hall details: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load movies for selected hall
        /// Uses the exact SQL query specified in requirements
        /// </summary>
        private void LoadMovies(int hallId)
        {
            try
            {
                /*
                 * SQL Query (parameterized with :hallId):
                 * SELECT h.hall_id, h.hall_name, th.theatre_name, th.theatre_city,
                 *        s.show_id, s.show_date, s.show_time, m.movie_title, m.movie_genre
                 * FROM hall h
                 * JOIN theatre th ON h.theatre_id = th.theatre_id
                 * JOIN show s ON h.hall_id = s.hall_id
                 * JOIN movie m ON s.movie_id = m.movie_id
                 * WHERE h.hall_id = :hallId;
                 */
                string query = $@"
                    SELECT h.HALL_ID, h.HALL_NAME, th.THEATRE_NAME, th.THEATRE_CITY,
                           s.SHOW_ID, s.SHOW_DATE, s.SHOW_TIME, m.MOVIE_TITLE, m.MOVIE_GENRE
                    FROM HALL h
                    JOIN THEATRE th ON h.THEATRE_ID = th.THEATRE_ID
                    JOIN SHOW s ON h.HALL_ID = s.HALL_ID
                    JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                    WHERE h.HALL_ID = :hallId
                    ORDER BY {SortExpression} {SortDirection}";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallId", hallId));

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvMovies.DataSource = dt;
                            gvMovies.DataBind();

                            // Update stats
                            lblTotalShows.Text = dt.Rows.Count.ToString();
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
        /// Load genre summary for the hall
        /// </summary>
        private void LoadGenreSummary(int hallId)
        {
            try
            {
                string query = @"
                    SELECT m.MOVIE_GENRE, COUNT(*) AS GENRE_COUNT
                    FROM SHOW s
                    JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                    WHERE s.HALL_ID = :hallId AND m.MOVIE_GENRE IS NOT NULL
                    GROUP BY m.MOVIE_GENRE
                    ORDER BY GENRE_COUNT DESC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":hallId", hallId));

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            rptGenres.DataSource = dt;
                            rptGenres.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading genre summary: {ex.Message}", false);
            }
        }

        protected void gvMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMovies.PageIndex = e.NewPageIndex;
            if (!string.IsNullOrEmpty(ddlHall.SelectedValue))
            {
                LoadMovies(Convert.ToInt32(ddlHall.SelectedValue));
            }
        }

        protected void gvMovies_Sorting(object sender, GridViewSortEventArgs e)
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
            
            if (!string.IsNullOrEmpty(ddlHall.SelectedValue))
            {
                LoadMovies(Convert.ToInt32(ddlHall.SelectedValue));
            }
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            lblMessage.Visible = true;
        }
    }
}
