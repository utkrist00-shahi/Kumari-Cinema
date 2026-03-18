using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// Movie Occupancy Report page - Complex query to display top 3 halls by occupancy
    /// 
    /// SQL Query (parameterized with :movieId):
    /// SELECT * FROM (
    ///     SELECT h.hall_id, h.hall_name, th.theatre_name, th.theatre_city, h.hall_capacity,
    ///            ROUND((COUNT(CASE WHEN t.ticket_status = 'Paid' THEN 1 ELSE 0 END) / h.hall_capacity) * 100, 2) AS occupancy_percentage
    ///     FROM hall h
    ///     JOIN theatre th ON h.theatre_id = th.theatre_id
    ///     JOIN show s ON h.hall_id = s.hall_id
    ///     JOIN booking b ON s.show_id = b.show_id
    ///     JOIN ticket t ON b.booking_id = t.booking_id
    ///     WHERE s.movie_id = :movieId
    ///     GROUP BY h.hall_id, h.hall_name, th.theatre_name, th.theatre_city, h.hall_capacity
    ///     ORDER BY occupancy_percentage DESC
    /// ) WHERE ROWNUM <= 3;
    /// </summary>
    public partial class MovieTheaterCityHallOccupancyPerformer : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovieDropdown();
            }
        }

        /// <summary>
        /// Get badge class based on rank
        /// </summary>
        protected string GetRankBadgeClass(int index)
        {
            switch (index)
            {
                case 0: return "bg-warning text-dark"; // Gold for 1st
                case 1: return "bg-secondary"; // Silver for 2nd
                case 2: return "bg-danger"; // Bronze for 3rd
                default: return "bg-info";
            }
        }

        /// <summary>
        /// Get emoji for rank
        /// </summary>
        protected string GetRankEmoji(int index)
        {
            switch (index)
            {
                case 0: return "??"; // Gold medal
                case 1: return "??"; // Silver medal
                case 2: return "??"; // Bronze medal
                default: return "?";
            }
        }

        /// <summary>
        /// Get progress bar class based on occupancy percentage
        /// </summary>
        protected string GetOccupancyBarClass(object percentageObj)
        {
            if (percentageObj == null || percentageObj == DBNull.Value) return "bg-secondary";
            
            double percentage = Convert.ToDouble(percentageObj);
            if (percentage >= 80) return "bg-success";
            if (percentage >= 50) return "bg-info";
            if (percentage >= 25) return "bg-warning";
            return "bg-danger";
        }

        /// <summary>
        /// Load movies into dropdown
        /// </summary>
        private void LoadMovieDropdown()
        {
            try
            {
                string query = "SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIE ORDER BY MOVIE_TITLE";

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
                            ddlMovie.DataTextField = "MOVIE_TITLE";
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
        /// Handle movie selection change
        /// </summary>
        protected void ddlMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlMovie.SelectedValue))
            {
                int movieId = Convert.ToInt32(ddlMovie.SelectedValue);
                LoadMovieDetails(movieId);
                LoadTop3Occupancy(movieId);
                LoadAllOccupancy(movieId);
                LoadStats(movieId);
                pnlMovieDetails.Visible = true;
                pnlStats.Visible = true;
                pnlAllHalls.Visible = true;
            }
            else
            {
                pnlMovieDetails.Visible = false;
                pnlStats.Visible = false;
                pnlAllHalls.Visible = false;
                gvOccupancy.DataSource = null;
                gvOccupancy.DataBind();
            }
        }

        /// <summary>
        /// Load movie details
        /// </summary>
        private void LoadMovieDetails(int movieId)
        {
            try
            {
                string query = "SELECT * FROM MOVIE WHERE MOVIE_ID = :movieId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblMovieTitle.Text = reader["MOVIE_TITLE"]?.ToString() ?? "N/A";
                                lblMovieDuration.Text = reader["MOVIE_DURATION"]?.ToString() ?? "N/A";
                                lblMovieGenre.Text = reader["MOVIE_GENRE"]?.ToString() ?? "N/A";
                                lblMovieLanguage.Text = reader["MOVIE_LANGUAGE"]?.ToString() ?? "N/A";
                                
                                if (reader["MOVIE_RELEASE_DATE"] != DBNull.Value)
                                {
                                    lblReleaseDate.Text = Convert.ToDateTime(reader["MOVIE_RELEASE_DATE"]).ToString("yyyy-MM-dd");
                                }
                                else
                                {
                                    lblReleaseDate.Text = "N/A";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading movie details: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load top 3 halls by occupancy for selected movie
        /// Uses the exact SQL query specified in requirements
        /// </summary>
        private void LoadTop3Occupancy(int movieId)
        {
            try
            {
                /*
                 * SQL Query (parameterized with :movieId):
                 * SELECT * FROM (
                 *     SELECT h.hall_id, h.hall_name, th.theatre_name, th.theatre_city, h.hall_capacity,
                 *            ROUND((COUNT(CASE WHEN t.ticket_status = 'Paid' THEN 1 END) / h.hall_capacity) * 100, 2) AS occupancy_percentage
                 *     FROM hall h
                 *     JOIN theatre th ON h.theatre_id = th.theatre_id
                 *     JOIN show s ON h.hall_id = s.hall_id
                 *     JOIN booking b ON s.show_id = b.show_id
                 *     JOIN ticket t ON b.booking_id = t.booking_id
                 *     WHERE s.movie_id = :movieId
                 *     GROUP BY h.hall_id, h.hall_name, th.theatre_name, th.theatre_city, h.hall_capacity
                 *     ORDER BY occupancy_percentage DESC
                 * ) WHERE ROWNUM <= 3;
                 */
                string query = @"
                    SELECT * FROM (
                        SELECT h.HALL_ID, h.HALL_NAME, th.THEATRE_NAME, th.THEATRE_CITY, h.HALL_CAPACITY,
                               ROUND((COUNT(CASE WHEN t.TICKET_STATUS = 'Paid' THEN 1 END) / NULLIF(h.HALL_CAPACITY, 0)) * 100, 2) AS OCCUPANCY_PERCENTAGE
                        FROM HALL h
                        JOIN THEATRE th ON h.THEATRE_ID = th.THEATRE_ID
                        JOIN SHOW s ON h.HALL_ID = s.HALL_ID
                        JOIN BOOKING b ON s.SHOW_ID = b.SHOW_ID
                        JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_ID
                        WHERE s.MOVIE_ID = :movieId
                        GROUP BY h.HALL_ID, h.HALL_NAME, th.THEATRE_NAME, th.THEATRE_CITY, h.HALL_CAPACITY
                        ORDER BY OCCUPANCY_PERCENTAGE DESC
                    ) WHERE ROWNUM <= 3";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvOccupancy.DataSource = dt;
                            gvOccupancy.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading occupancy data: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load all halls occupancy for the movie (with additional data)
        /// </summary>
        private void LoadAllOccupancy(int movieId)
        {
            try
            {
                string query = @"
                    SELECT h.HALL_ID, h.HALL_NAME, th.THEATRE_NAME, th.THEATRE_CITY, h.HALL_CAPACITY,
                           COUNT(CASE WHEN t.TICKET_STATUS = 'Paid' THEN 1 END) AS PAID_TICKETS,
                           ROUND((COUNT(CASE WHEN t.TICKET_STATUS = 'Paid' THEN 1 END) / NULLIF(h.HALL_CAPACITY, 0)) * 100, 2) AS OCCUPANCY_PERCENTAGE
                    FROM HALL h
                    JOIN THEATRE th ON h.THEATRE_ID = th.THEATRE_ID
                    JOIN SHOW s ON h.HALL_ID = s.HALL_ID
                    LEFT JOIN BOOKING b ON s.SHOW_ID = b.SHOW_ID
                    LEFT JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_ID
                    WHERE s.MOVIE_ID = :movieId
                    GROUP BY h.HALL_ID, h.HALL_NAME, th.THEATRE_NAME, th.THEATRE_CITY, h.HALL_CAPACITY
                    ORDER BY OCCUPANCY_PERCENTAGE DESC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvAllOccupancy.DataSource = dt;
                            gvAllOccupancy.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading all occupancy data: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load summary statistics
        /// </summary>
        private void LoadStats(int movieId)
        {
            try
            {
                // Get total shows count
                string showsQuery = "SELECT COUNT(*) FROM SHOW WHERE MOVIE_ID = :movieId";
                
                // Get average occupancy
                string avgQuery = @"
                    SELECT ROUND(AVG(occupancy), 2) FROM (
                        SELECT (COUNT(CASE WHEN t.TICKET_STATUS = 'Paid' THEN 1 END) / NULLIF(h.HALL_CAPACITY, 0)) * 100 AS occupancy
                        FROM HALL h
                        JOIN SHOW s ON h.HALL_ID = s.HALL_ID
                        LEFT JOIN BOOKING b ON s.SHOW_ID = b.SHOW_ID
                        LEFT JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_ID
                        WHERE s.MOVIE_ID = :movieId
                        GROUP BY h.HALL_ID, h.HALL_CAPACITY
                    )";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    
                    using (OracleCommand cmd = new OracleCommand(showsQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));
                        lblTotalShows.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }
                    
                    using (OracleCommand cmd = new OracleCommand(avgQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));
                        object result = cmd.ExecuteScalar();
                        lblAvgOccupancy.Text = result != null && result != DBNull.Value ? result.ToString() : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading stats: {ex.Message}", false);
            }
        }

        protected void gvAllOccupancy_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAllOccupancy.PageIndex = e.NewPageIndex;
            if (!string.IsNullOrEmpty(ddlMovie.SelectedValue))
            {
                LoadAllOccupancy(Convert.ToInt32(ddlMovie.SelectedValue));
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
