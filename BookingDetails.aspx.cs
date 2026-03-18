using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    public partial class BookingDetails : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        // Sorting properties
        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "BOOKING_ID"; }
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
                LoadUsers();
                LoadMovies();
                LoadShows();  // Load ALL shows initially
                LoadBookings();
                LoadStats();
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT USER_ID, USER_NAME FROM USERS ORDER BY USER_NAME", conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            ddlUser.DataSource = dt;
                            ddlUser.DataTextField = "USER_NAME";
                            ddlUser.DataValueField = "USER_ID";
                            ddlUser.DataBind();
                            ddlUser.Items.Insert(0, new ListItem("-- Select User --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading users: " + ex.Message, false);
            }
        }

        private void LoadMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT MOVIE_ID, MOVIE_TITLE FROM MOVIE ORDER BY MOVIE_TITLE", conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            ddlMovie.DataSource = dt;
                            ddlMovie.DataTextField = "MOVIE_TITLE";
                            ddlMovie.DataValueField = "MOVIE_ID";
                            ddlMovie.DataBind();
                            ddlMovie.Items.Insert(0, new ListItem("-- All Movies --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading movies: " + ex.Message, false);
            }
        }

        protected void ddlMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadShows();
        }

        protected void ddlShow_SelectedIndexChanged(object sender, EventArgs e)
        {
            DisplayAvailableSeats();
        }

        private void DisplayAvailableSeats()
        {
            try
            {
                if (string.IsNullOrEmpty(ddlShow.SelectedValue) || ddlShow.SelectedValue == "")
                {
                    // No show selected, just return
                    return;
                }

                int showId = Convert.ToInt32(ddlShow.SelectedValue);
                
                // Count SEATS, not bookings
                string query = @"SELECT h.HALL_CAPACITY,
                                 COALESCE((SELECT COUNT(*) FROM SEAT se 
                                          WHERE se.BOOKING_ID IN (SELECT BOOKING_ID FROM BOOKING b 
                                                                  WHERE b.SHOW_ID = :showId 
                                                                  AND b.BOOKING_STATUS IN ('Confirmed', 'Pending'))
                                          AND se.SEAT_IS_AVAILABLE = 'N'), 0) AS BOOKED_SEATS,
                                 m.MOVIE_TITLE, TO_CHAR(s.SHOW_DATE, 'YYYY-MM-DD') AS SHOW_DATE, s.SHOW_TIME
                                 FROM SHOW s
                                 JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                 JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                 WHERE s.SHOW_ID = :showId";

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
                                int hallCapacity = Convert.ToInt32(reader["HALL_CAPACITY"]);
                                int bookedSeats = Convert.ToInt32(reader["BOOKED_SEATS"]);
                                int availableSeats = hallCapacity - bookedSeats;
                                string movieTitle = reader["MOVIE_TITLE"].ToString();
                                string showDate = reader["SHOW_DATE"].ToString();
                                string showTime = reader["SHOW_TIME"].ToString();

                                // Show availability info
                                ShowMessage($"SHOW: {movieTitle} | DATE: {showDate} | TIME: {showTime} | Available Seats: {availableSeats}/{hallCapacity}", true);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading seat information: " + ex.Message, false);
            }
        }

        private void LoadShows()
        {
            try
            {
                // Get shows with SEAT count not booking count
                string query = @"SELECT s.SHOW_ID, 
                                 m.MOVIE_TITLE, h.HALL_NAME, 
                                 TO_CHAR(s.SHOW_DATE, 'YYYY-MM-DD') AS SHOW_DATE, 
                                 s.SHOW_TIME, h.HALL_CAPACITY,
                                 COALESCE((SELECT COUNT(*) FROM SEAT se 
                                          WHERE se.BOOKING_ID IN (SELECT BOOKING_ID FROM BOOKING b 
                                                                  WHERE b.SHOW_ID = s.SHOW_ID 
                                                                  AND b.BOOKING_STATUS IN ('Confirmed', 'Pending'))
                                          AND se.SEAT_IS_AVAILABLE = 'N'), 0) AS BOOKED_SEATS
                                 FROM SHOW s
                                 JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                 JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                 WHERE 1=1";
                
                if (!string.IsNullOrEmpty(ddlMovie.SelectedValue) && ddlMovie.SelectedValue != "")
                {
                    query += " AND s.MOVIE_ID = :movieId";
                }
                query += " ORDER BY s.SHOW_DATE DESC, s.SHOW_TIME DESC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(ddlMovie.SelectedValue) && ddlMovie.SelectedValue != "")
                        {
                            cmd.Parameters.Add(new OracleParameter(":movieId", Convert.ToInt32(ddlMovie.SelectedValue)));
                        }

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            
                            // Check if any shows exist
                            if (dt.Rows.Count == 0)
                            {
                                ShowMessage("No shows available. Please add shows in Showtimes Management.", false);
                                ddlShow.DataSource = null;
                                ddlShow.DataBind();
                                ddlShow.Items.Insert(0, new ListItem("-- No Shows Available --", ""));
                            }
                            else
                            {
                                // Format display text in C# instead of SQL
                                ddlShow.DataSource = dt;
                                ddlShow.DataTextField = "SHOW_ID"; // Temporary
                                ddlShow.DataValueField = "SHOW_ID";
                                ddlShow.DataBind();

                                // Clear and rebuild with formatted text
                                ddlShow.Items.Clear();
                                ddlShow.Items.Add(new ListItem("-- Select Show --", ""));

                                foreach (DataRow row in dt.Rows)
                                {
                                    int showId = Convert.ToInt32(row["SHOW_ID"]);
                                    string movieTitle = row["MOVIE_TITLE"].ToString();
                                    string hallName = row["HALL_NAME"].ToString();
                                    string showDate = row["SHOW_DATE"].ToString();
                                    string showTime = row["SHOW_TIME"].ToString();
                                    int hallCapacity = Convert.ToInt32(row["HALL_CAPACITY"]);
                                    int bookedSeats = Convert.ToInt32(row["BOOKED_SEATS"]);
                                    int availableSeats = hallCapacity - bookedSeats;

                                    string displayText = string.Format("{0} - {1} ({2} {3}) [Seats: {4}/{5}]",
                                        movieTitle, hallName, showDate, showTime, availableSeats, hallCapacity);

                                    ddlShow.Items.Add(new ListItem(displayText, showId.ToString()));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading shows: " + ex.Message, false);
            }
        }

        private void LoadBookings()
        {
            try
            {
                string query = string.Format(@"SELECT b.BOOKING_ID, b.BOOKING_DATE, b.BOOKING_STATUS,
                                 u.USER_NAME, m.MOVIE_TITLE, h.HALL_NAME, s.SHOW_DATE, s.SHOW_TIME
                                 FROM BOOKING b
                                 JOIN USERS u ON b.USER_ID = u.USER_ID
                                 JOIN SHOW s ON b.SHOW_ID = s.SHOW_ID
                                 JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                 JOIN HALL h ON s.HALL_ID = h.HALL_ID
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
                            gvBookings.DataSource = dt;
                            gvBookings.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading bookings: " + ex.Message, false);
            }
        }

        private void LoadStats()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    
                    // Today's bookings
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM BOOKING WHERE TRUNC(BOOKING_DATE) = TRUNC(SYSDATE)", conn))
                    {
                        lblTodayBookings.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Pending bookings
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM BOOKING WHERE BOOKING_STATUS = 'Pending'", conn))
                    {
                        lblPendingBookings.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }
                }
            }
            catch { }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                int numSeats = Convert.ToInt32(txtNumSeats.Text);
                if (numSeats <= 0)
                {
                    ShowMessage("Number of seats must be greater than 0", false);
                    return;
                }

                int showId = Convert.ToInt32(ddlShow.SelectedValue);
                int userId = Convert.ToInt32(ddlUser.SelectedValue);
                string status = ddlBookingStatus.SelectedValue;

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // Get hall capacity
                    string getHallCapacityQuery = @"SELECT h.HALL_CAPACITY FROM SHOW s
                                                   JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                                   WHERE s.SHOW_ID = :showId";
                    int hallCapacity = 0;
                    using (OracleCommand cmd = new OracleCommand(getHallCapacityQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":showId", showId));
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            hallCapacity = Convert.ToInt32(result);
                    }

                    // Get booked seats count (actual SEAT records where SEAT_IS_AVAILABLE = 'N')
                    string getBookedSeatsQuery = @"SELECT COALESCE(COUNT(*), 0) FROM SEAT se 
                                                  WHERE se.BOOKING_ID IN (SELECT BOOKING_ID FROM BOOKING b 
                                                                          WHERE b.SHOW_ID = :showId 
                                                                          AND b.BOOKING_STATUS IN ('Confirmed', 'Pending'))
                                                  AND se.SEAT_IS_AVAILABLE = 'N'";
                    int bookedSeats = 0;
                    using (OracleCommand cmd = new OracleCommand(getBookedSeatsQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":showId", showId));
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            bookedSeats = Convert.ToInt32(result);
                    }

                    int availableSeats = hallCapacity - bookedSeats;

                    if (numSeats > availableSeats)
                    {
                        ShowMessage($"Only {availableSeats} seats available for this show", false);
                        return;
                    }

                    // Get next booking ID from sequence
                    int bookingId = 0;
                    string getNextIdQuery = "SELECT BOOKING_SEQ.NEXTVAL FROM DUAL";
                    using (OracleCommand cmd = new OracleCommand(getNextIdQuery, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            // Handle OracleDecimal conversion
                            if (result is Oracle.ManagedDataAccess.Types.OracleDecimal)
                            {
                                bookingId = Convert.ToInt32(((Oracle.ManagedDataAccess.Types.OracleDecimal)result).Value);
                            }
                            else
                            {
                                bookingId = Convert.ToInt32(result);
                            }
                        }
                    }

                    // Create booking with explicit ID
                    string insertBookingQuery = @"INSERT INTO BOOKING (BOOKING_ID, BOOKING_TIME, BOOKING_DATE, BOOKING_STATUS, SHOW_ID, USER_ID)
                                                 VALUES (:bookingId, SYSTIMESTAMP, SYSDATE, :status, :showId, :userId)";

                    using (OracleCommand cmd = new OracleCommand(insertBookingQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                        cmd.Parameters.Add(new OracleParameter(":status", status));
                        cmd.Parameters.Add(new OracleParameter(":showId", showId));
                        cmd.Parameters.Add(new OracleParameter(":userId", userId));
                        cmd.ExecuteNonQuery();
                    }

                    // Create seat records for this booking - mark as BOOKED (SEAT_IS_AVAILABLE = 'N')
                    for (int i = 1; i <= numSeats; i++)
                    {
                        // SEAT_ROW and SEAT_NUMBER are both NUMBER fields in the database
                        string insertSeatQuery = @"INSERT INTO SEAT (SEAT_ID, BOOKING_ID, SEAT_ROW, SEAT_NUMBER, SEAT_IS_AVAILABLE)
                                                  VALUES (SEAT_SEQ.NEXTVAL, :bookingId, :seatRow, :seatNumber, 'N')";
                        using (OracleCommand cmd = new OracleCommand(insertSeatQuery, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                            cmd.Parameters.Add(new OracleParameter(":seatRow", 1)); // All seats in row 1 for now
                            cmd.Parameters.Add(new OracleParameter(":seatNumber", i)); // Seat numbers 1, 2, 3, etc.
                            cmd.ExecuteNonQuery();
                        }
                    }

                    ShowMessage($"Booking created successfully with {numSeats} seat(s)!", true);
                }

                ClearForm();
                LoadBookings();
                LoadStats();
                LoadShows(); // Refresh seat counts
            }
            catch (Exception ex)
            {
                ShowMessage("Error creating booking: " + ex.Message, false);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int bookingId = Convert.ToInt32(hfBookingId.Value);
                string newStatus = ddlBookingStatus.SelectedValue;
                
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // If status is being changed to Cancelled, mark seats as available again
                    if (newStatus == "Cancelled")
                    {
                        string updateSeatsQuery = "UPDATE SEAT SET SEAT_IS_AVAILABLE = 'Y' WHERE BOOKING_ID = :bookingId";
                        using (OracleCommand cmd = new OracleCommand(updateSeatsQuery, conn))
                        {
                            cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Update booking
                    string updateBookingQuery = @"UPDATE BOOKING SET BOOKING_STATUS = :status, SHOW_ID = :showId, USER_ID = :userId
                                                 WHERE BOOKING_ID = :bookingId";

                    using (OracleCommand cmd = new OracleCommand(updateBookingQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":status", newStatus));
                        cmd.Parameters.Add(new OracleParameter(":showId", Convert.ToInt32(ddlShow.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":userId", Convert.ToInt32(ddlUser.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Booking updated successfully!", true);
                ClearForm();
                LoadBookings();
                LoadShows(); // Refresh seat counts
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating booking: " + ex.Message, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int bookingId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditBooking")
            {
                LoadBookingForEdit(bookingId);
            }
            else if (e.CommandName == "DeleteBooking")
            {
                DeleteBooking(bookingId);
            }
        }

        private void LoadBookingForEdit(int bookingId)
        {
            try
            {
                string query = @"SELECT b.*, s.MOVIE_ID FROM BOOKING b 
                                 JOIN SHOW s ON b.SHOW_ID = s.SHOW_ID 
                                 WHERE b.BOOKING_ID = :bookingId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfBookingId.Value = bookingId.ToString();
                                ddlUser.SelectedValue = reader["USER_ID"].ToString();
                                ddlMovie.SelectedValue = reader["MOVIE_ID"].ToString();
                                LoadShows();
                                ddlShow.SelectedValue = reader["SHOW_ID"].ToString();
                                ddlBookingStatus.SelectedValue = reader["BOOKING_STATUS"].ToString();

                                lblFormTitle.Text = "Edit Booking";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading booking: " + ex.Message, false);
            }
        }

        private void DeleteBooking(int bookingId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    
                    // Delete related tickets first
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM TICKET WHERE BOOKING_ID = :bookingId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                        cmd.ExecuteNonQuery();
                    }

                    // Delete related seats
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM SEAT WHERE BOOKING_ID = :bookingId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                        cmd.ExecuteNonQuery();
                    }

                    // Delete booking
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM BOOKING WHERE BOOKING_ID = :bookingId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Booking deleted successfully!", true);
                LoadBookings();
                LoadStats();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting booking: " + ex.Message, false);
            }
        }

        protected void gvBookings_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBookings.PageIndex = e.NewPageIndex;
            LoadBookings();
        }

        protected void gvBookings_Sorting(object sender, GridViewSortEventArgs e)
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
            LoadBookings();
        }

        private void ClearForm()
        {
            hfBookingId.Value = "";
            ddlUser.SelectedIndex = 0;
            ddlMovie.SelectedIndex = 0;
            ddlShow.Items.Clear();
            ddlShow.Items.Insert(0, new ListItem("-- Select Show --", ""));
            ddlBookingStatus.SelectedValue = "Confirmed";
            txtNumSeats.Text = "1";

            lblFormTitle.Text = "Create New Booking";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            lblMessage.Visible = true;
        }

        protected string GetStatusBadgeClass(string status)
        {
            switch (status)
            {
                case "Confirmed": return "bg-success";
                case "Pending": return "bg-warning text-dark";
                case "Cancelled": return "bg-danger";
                default: return "bg-secondary";
            }
        }
    }
}
