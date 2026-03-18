using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// Ticket Management page - CRUD operations for TICKET, BOOKING, SEAT, PRICING, CANCELLATION tables
    /// Features:
    /// - Ticket CRUD with FK dropdowns
    /// - Automatic ticket cancellation for unpaid tickets 1 hour before show
    /// - Pricing integration with holiday/release week adjustments
    /// - Cancellation history tracking
    /// Test cases:
    /// 1. Insert ticket for a booking with status "Booked"
    /// 2. Update ticket status to "Paid"
    /// 3. Cancel ticket and verify CANCELLATION record created
    /// 4. Run cancellation policy check
    /// </summary>
    public partial class TicketDetails : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "TICKET_ID"; }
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
                LoadBookingDropdown();
                LoadPricingDropdown();
                LoadTicketToCancelDropdown();
                BindTicketGrid();
                BindCancellationGrid();
            }
        }

        /// <summary>
        /// Get CSS class for ticket status badge
        /// </summary>
        protected string GetStatusBadgeClass(string status)
        {
            switch (status?.ToLower())
            {
                case "paid": return "bg-success";
                case "booked": return "bg-primary";
                case "cancelled": return "bg-danger";
                case "used": return "bg-secondary";
                case "expired": return "bg-warning";
                default: return "bg-info";
            }
        }

        /// <summary>
        /// Load CONFIRMED or PENDING bookings into dropdown (tickets can be for both)
        /// </summary>
        private void LoadBookingDropdown()
        {
            try
            {
                string query = @"SELECT b.BOOKING_ID, 
                                 'Booking #' || b.BOOKING_ID || ' - ' || u.USER_NAME || ' - ' || m.MOVIE_TITLE || ' (' || TO_CHAR(s.SHOW_DATE, 'YYYY-MM-DD') || ' ' || s.SHOW_TIME || ') [' || b.BOOKING_STATUS || ']' AS DISPLAY_NAME
                                 FROM BOOKING b
                                 JOIN USERS u ON b.USER_ID = u.USER_ID
                                 JOIN SHOW s ON b.SHOW_ID = s.SHOW_ID
                                 JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                 WHERE b.BOOKING_STATUS IN ('Confirmed', 'Pending')
                                 ORDER BY b.BOOKING_ID DESC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                ddlBooking.Items.Clear();
                                ddlBooking.Items.Add(new ListItem("-- No Confirmed/Pending Bookings Available --", ""));
                                ShowMessage("No confirmed or pending bookings available. Please create a booking in Booking Management first.", false);
                            }
                            else
                            {
                                ddlBooking.DataSource = dt;
                                ddlBooking.DataTextField = "DISPLAY_NAME";
                                ddlBooking.DataValueField = "BOOKING_ID";
                                ddlBooking.DataBind();
                                ddlBooking.Items.Insert(0, new ListItem("-- Select Booking --", ""));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading bookings: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load pricing options into dropdown with price details
        /// </summary>
        private void LoadPricingDropdown()
        {
            try
            {
                string query = @"SELECT PRICE_ID, 
                                 '$' || PRICE_AMOUNT || ' - ' || PAYMENT_METHOD || 
                                 CASE WHEN IS_PUBLIC_HOLIDAY = 'Y' THEN ' (Holiday)' ELSE '' END ||
                                 CASE WHEN IS_RELEASE_WEEK = 'Y' THEN ' (Release Week)' ELSE '' END AS DISPLAY_NAME
                                 FROM PRICING
                                 ORDER BY PRICE_AMOUNT";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ddlPricing.DataSource = dt;
                            ddlPricing.DataTextField = "DISPLAY_NAME";
                            ddlPricing.DataValueField = "PRICE_ID";
                            ddlPricing.DataBind();

                            ddlPricing.Items.Insert(0, new ListItem("-- Select Pricing --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading pricing: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load active tickets for cancellation dropdown (only Booked and Paid)
        /// </summary>
        private void LoadTicketToCancelDropdown()
        {
            try
            {
                string query = @"SELECT t.TICKET_ID, t.TICKET_NUMBER || ' - ' || u.USER_NAME AS DISPLAY_NAME
                                 FROM TICKET t
                                 JOIN BOOKING b ON t.BOOKING_ID = b.BOOKING_ID
                                 JOIN USERS u ON b.USER_ID = u.USER_ID
                                 WHERE t.TICKET_STATUS IN ('Booked', 'Paid')
                                 ORDER BY t.TICKET_ID DESC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ddlTicketToCancel.DataSource = dt;
                            ddlTicketToCancel.DataTextField = "DISPLAY_NAME";
                            ddlTicketToCancel.DataValueField = "TICKET_ID";
                            ddlTicketToCancel.DataBind();

                            ddlTicketToCancel.Items.Insert(0, new ListItem("-- Select Ticket --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading tickets: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Bind tickets to GridView with related data
        /// </summary>
        private void BindTicketGrid()
        {
            try
            {
                string query = $@"SELECT t.TICKET_ID, t.TICKET_NUMBER, t.TICKET_STATUS, t.BOOKING_ID, t.PRICE_ID,
                                  u.USER_NAME, m.MOVIE_TITLE, s.SHOW_DATE, p.PRICE_AMOUNT
                                  FROM TICKET t
                                  LEFT JOIN BOOKING b ON t.BOOKING_ID = b.BOOKING_ID
                                  LEFT JOIN USERS u ON b.USER_ID = u.USER_ID
                                  LEFT JOIN SHOW s ON b.SHOW_ID = s.SHOW_ID
                                  LEFT JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                  LEFT JOIN PRICING p ON t.PRICE_ID = p.PRICE_ID
                                  WHERE t.TICKET_STATUS IN ('Booked', 'Paid')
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
                            gvTickets.DataSource = dt;
                            gvTickets.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading tickets: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Bind cancellation history to GridView
        /// </summary>
        private void BindCancellationGrid()
        {
            try
            {
                string query = @"SELECT c.CANCELLATION_ID, t.TICKET_NUMBER, c.CANCELLATION_TIME, 
                                 c.CANCELLATION_REASON, c.CANCELLATION_STATUS
                                 FROM CANCELLATION c
                                 JOIN TICKET t ON c.TICKET_ID = t.TICKET_ID
                                 ORDER BY c.CANCELLATION_TIME DESC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvCancellations.DataSource = dt;
                            gvCancellations.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading cancellations: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Generate unique ticket number
        /// </summary>
        protected void btnGenerateTicketNumber_Click(object sender, EventArgs e)
        {
            txtTicketNumber.Text = $"TKT-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}";
        }

        /// <summary>
        /// Insert new ticket
        /// </summary>
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string query = @"INSERT INTO TICKET (TICKET_ID, BOOKING_ID, TICKET_NUMBER, TICKET_STATUS, PRICE_ID) 
                                 VALUES (TICKET_SEQ.NEXTVAL, :bookingId, :ticketNumber, :ticketStatus, :priceId)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":bookingId", Convert.ToInt32(ddlBooking.SelectedValue)));
                        cmd.Parameters.Add(new OracleParameter(":ticketNumber", txtTicketNumber.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":ticketStatus", ddlTicketStatus.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter(":priceId", string.IsNullOrEmpty(ddlPricing.SelectedValue) ? (object)DBNull.Value : Convert.ToInt32(ddlPricing.SelectedValue)));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Ticket added successfully!", true);
                            ClearForm();
                            BindTicketGrid();
                            LoadTicketToCancelDropdown();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // Unique constraint violation
                {
                    ShowMessage("Error: Ticket number already exists.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding ticket: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Update existing ticket
        /// Logic: 
        /// - If ticket status changes to Paid, automatically set booking to Confirmed (from Pending)
        /// - If ticket status changes to Cancelled, set booking to Cancelled and mark seats available, log cancellation
        /// - Ticket status can only be Booked or Paid
        /// </summary>
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int ticketId = Convert.ToInt32(hfTicketId.Value);
                int bookingId = Convert.ToInt32(ddlBooking.SelectedValue);
                string newStatus = ddlTicketStatus.SelectedValue;

                // Get the original ticket status to compare
                string originalStatus = "";
                string getOriginalQuery = "SELECT TICKET_STATUS FROM TICKET WHERE TICKET_ID = :ticketId";
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(getOriginalQuery, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                            originalStatus = result.ToString();
                    }
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Update ticket status
                            string updateTicketQuery = @"UPDATE TICKET SET BOOKING_ID = :bookingId, TICKET_NUMBER = :ticketNumber, 
                                                 TICKET_STATUS = :ticketStatus, PRICE_ID = :priceId WHERE TICKET_ID = :ticketId";

                            using (OracleCommand cmd = new OracleCommand(updateTicketQuery, conn))
                            {
                                cmd.Transaction = transaction;
                                cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                                cmd.Parameters.Add(new OracleParameter(":ticketNumber", txtTicketNumber.Text.Trim()));
                                cmd.Parameters.Add(new OracleParameter(":ticketStatus", newStatus));
                                cmd.Parameters.Add(new OracleParameter(":priceId", string.IsNullOrEmpty(ddlPricing.SelectedValue) ? (object)DBNull.Value : Convert.ToInt32(ddlPricing.SelectedValue)));
                                cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));

                                cmd.ExecuteNonQuery();
                            }

                            // Get current booking status
                            string getCurrentBookingStatusQuery = "SELECT BOOKING_STATUS FROM BOOKING WHERE BOOKING_ID = :bookingId";
                            string currentBookingStatus = "";
                            using (OracleCommand cmd = new OracleCommand(getCurrentBookingStatusQuery, conn))
                            {
                                cmd.Transaction = transaction;
                                cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                                object result = cmd.ExecuteScalar();
                                if (result != null)
                                    currentBookingStatus = result.ToString();
                            }

                            // SYNCHRONIZATION LOGIC
                            // If ticket status changed FROM Booked TO Paid ? Set booking to Confirmed (if Pending)
                            if (newStatus == "Paid" && originalStatus == "Booked" && currentBookingStatus == "Pending")
                            {
                                string confirmBookingQuery = @"UPDATE BOOKING SET BOOKING_STATUS = 'Confirmed' WHERE BOOKING_ID = :bookingId";
                                using (OracleCommand cmd = new OracleCommand(confirmBookingQuery, conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                                    cmd.ExecuteNonQuery();
                                }
                                ShowMessage("Ticket updated to Paid! Associated Booking automatically set to Confirmed.", true);
                            }
                            else if (newStatus == "Paid")
                            {
                                ShowMessage("Ticket updated to Paid!", true);
                            }
                            else
                            {
                                ShowMessage("Ticket updated successfully!", true);
                            }

                            transaction.Commit();
                            ClearForm();
                            BindTicketGrid();
                            LoadTicketToCancelDropdown();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    ShowMessage("Error: Ticket number already exists.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating ticket: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Process ticket cancellation with reason
        /// Also updates associated booking to Cancelled status and marks seats available
        /// </summary>
        protected void btnCancelTicket_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlTicketToCancel.SelectedValue))
            {
                ShowMessage("Please select a ticket to cancel.", false);
                return;
            }

            try
            {
                int ticketId = Convert.ToInt32(ddlTicketToCancel.SelectedValue);

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Get booking ID
                            int bookingId = 0;
                            string getBookingQuery = "SELECT BOOKING_ID FROM TICKET WHERE TICKET_ID = :ticketId";
                            using (OracleCommand cmd = new OracleCommand(getBookingQuery, conn))
                            {
                                cmd.Transaction = transaction;
                                cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                                object result = cmd.ExecuteScalar();
                                if (result != null)
                                    bookingId = Convert.ToInt32(result);
                            }

                            // Update ticket status to Cancelled
                            string updateTicketQuery = "UPDATE TICKET SET TICKET_STATUS = 'Cancelled' WHERE TICKET_ID = :ticketId";
                            using (OracleCommand cmd = new OracleCommand(updateTicketQuery, conn))
                            {
                                cmd.Transaction = transaction;
                                cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                                cmd.ExecuteNonQuery();
                            }

                            // Update booking status to Cancelled
                            if (bookingId > 0)
                            {
                                string updateBookingQuery = "UPDATE BOOKING SET BOOKING_STATUS = 'Cancelled' WHERE BOOKING_ID = :bookingId";
                                using (OracleCommand cmd = new OracleCommand(updateBookingQuery, conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                                    cmd.ExecuteNonQuery();
                                }

                                // Mark seats as available
                                string updateSeatsQuery = "UPDATE SEAT SET SEAT_IS_AVAILABLE = 'Y' WHERE BOOKING_ID = :bookingId";
                                using (OracleCommand cmd = new OracleCommand(updateSeatsQuery, conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Insert cancellation record
                            string insertQuery = @"INSERT INTO CANCELLATION (CANCELLATION_ID, TICKET_ID, CANCELLATION_TIME, 
                                                   CANCELLATION_REASON, CANCELLATION_STATUS) 
                                                   VALUES (CANCELLATION_SEQ.NEXTVAL, :ticketId, SYSTIMESTAMP, :reason, 'Completed')";
                            using (OracleCommand cmd = new OracleCommand(insertQuery, conn))
                            {
                                cmd.Transaction = transaction;
                                cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                                cmd.Parameters.Add(new OracleParameter(":reason", string.IsNullOrEmpty(txtCancellationReason.Text) ? "User requested cancellation" : txtCancellationReason.Text.Trim()));
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            ShowMessage("Ticket and associated booking cancelled successfully! Seats marked as available.", true);
                            
                            txtCancellationReason.Text = string.Empty;
                            BindTicketGrid();
                            BindCancellationGrid();
                            LoadTicketToCancelDropdown();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error cancelling ticket: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Check and process automatic cancellations for unpaid tickets
        /// Ticket cancellation policy: Cancel if not paid within 1 hour before show_start_time
        /// Also cancel associated booking and mark seats available
        /// </summary>
        protected void btnCheckCancellations_Click(object sender, EventArgs e)
        {
            try
            {
                // Find tickets that are not paid and show starts within 1 hour
                string query = @"
                    SELECT t.TICKET_ID, t.TICKET_NUMBER, t.BOOKING_ID
                    FROM TICKET t
                    JOIN BOOKING b ON t.BOOKING_ID = b.BOOKING_ID
                    JOIN SHOW s ON b.SHOW_ID = s.SHOW_ID
                    WHERE t.TICKET_STATUS = 'Booked'
                    AND s.SHOW_START_TIME <= SYSTIMESTAMP + INTERVAL '1' HOUR";

                int cancelledCount = 0;

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    DataTable ticketsToCancel = new DataTable();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            adapter.Fill(ticketsToCancel);
                        }
                    }

                    foreach (DataRow row in ticketsToCancel.Rows)
                    {
                        int ticketId = Convert.ToInt32(row["TICKET_ID"]);
                        int bookingId = Convert.ToInt32(row["BOOKING_ID"]);

                        using (OracleTransaction transaction = conn.BeginTransaction())
                        {
                            try
                            {
                                // Update ticket status to Cancelled
                                string updateTicketQuery = "UPDATE TICKET SET TICKET_STATUS = 'Cancelled' WHERE TICKET_ID = :ticketId";
                                using (OracleCommand cmd = new OracleCommand(updateTicketQuery, conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                                    cmd.ExecuteNonQuery();
                                }

                                // Update booking status to Cancelled
                                string updateBookingQuery = "UPDATE BOOKING SET BOOKING_STATUS = 'Cancelled' WHERE BOOKING_ID = :bookingId";
                                using (OracleCommand cmd = new OracleCommand(updateBookingQuery, conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                                    cmd.ExecuteNonQuery();
                                }

                                // Mark seats as available
                                string updateSeatsQuery = "UPDATE SEAT SET SEAT_IS_AVAILABLE = 'Y' WHERE BOOKING_ID = :bookingId";
                                using (OracleCommand cmd = new OracleCommand(updateSeatsQuery, conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                                    cmd.ExecuteNonQuery();
                                }

                                // Insert cancellation record
                                string insertQuery = @"INSERT INTO CANCELLATION (CANCELLATION_ID, TICKET_ID, CANCELLATION_TIME, 
                                                       CANCELLATION_REASON, CANCELLATION_STATUS) 
                                                       VALUES (CANCELLATION_SEQ.NEXTVAL, :ticketId, SYSTIMESTAMP, 
                                                       'Auto-cancelled: Not paid within 1 hour before show. Booking also cancelled.', 'Completed')";
                                using (OracleCommand cmd = new OracleCommand(insertQuery, conn))
                                {
                                    cmd.Transaction = transaction;
                                    cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                                    cmd.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                cancelledCount++;
                            }
                            catch
                            {
                                transaction.Rollback();
                            }
                        }
                    }
                }

                ShowMessage($"Cancellation check complete. {cancelledCount} ticket(s) and associated booking(s) auto-cancelled.", true);
                BindTicketGrid();
                BindCancellationGrid();
                LoadTicketToCancelDropdown();
            }
            catch (Exception ex)
            {
                ShowMessage($"Error processing cancellations: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Handle GridView row commands
        /// </summary>
        protected void gvTickets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int ticketId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditTicket")
            {
                LoadTicketForEdit(ticketId);
            }
            else if (e.CommandName == "DeleteTicket")
            {
                DeleteTicket(ticketId);
            }
        }

        /// <summary>
        /// Load ticket data into form for editing
        /// </summary>
        private void LoadTicketForEdit(int ticketId)
        {
            try
            {
                string query = "SELECT * FROM TICKET WHERE TICKET_ID = :ticketId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfTicketId.Value = reader["TICKET_ID"].ToString();
                                txtTicketNumber.Text = reader["TICKET_NUMBER"]?.ToString();
                                
                                if (reader["BOOKING_ID"] != DBNull.Value)
                                {
                                    ddlBooking.SelectedValue = reader["BOOKING_ID"].ToString();
                                }
                                
                                if (reader["TICKET_STATUS"] != DBNull.Value)
                                {
                                    ddlTicketStatus.SelectedValue = reader["TICKET_STATUS"].ToString();
                                }
                                
                                if (reader["PRICE_ID"] != DBNull.Value)
                                {
                                    ddlPricing.SelectedValue = reader["PRICE_ID"].ToString();
                                }

                                lblFormTitle.Text = "Edit Ticket";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading ticket: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Delete ticket from database
        /// </summary>
        private void DeleteTicket(int ticketId)
        {
            try
            {
                // First delete related cancellations
                string deleteCancellations = "DELETE FROM CANCELLATION WHERE TICKET_ID = :ticketId";
                string deleteTicket = "DELETE FROM TICKET WHERE TICKET_ID = :ticketId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    
                    using (OracleCommand cmd = new OracleCommand(deleteCancellations, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                        cmd.ExecuteNonQuery();
                    }

                    using (OracleCommand cmd = new OracleCommand(deleteTicket, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":ticketId", ticketId));
                        int result = cmd.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            ShowMessage("Ticket deleted successfully!", true);
                            BindTicketGrid();
                            BindCancellationGrid();
                            LoadTicketToCancelDropdown();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error deleting ticket: {ex.Message}", false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvTickets_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTickets.PageIndex = e.NewPageIndex;
            BindTicketGrid();
        }

        protected void gvTickets_Sorting(object sender, GridViewSortEventArgs e)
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
            BindTicketGrid();
        }

        protected void gvCancellations_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvCancellations.PageIndex = e.NewPageIndex;
            BindCancellationGrid();
        }

        private void ClearForm()
        {
            hfTicketId.Value = string.Empty;
            ddlBooking.SelectedIndex = 0;
            txtTicketNumber.Text = string.Empty;
            ddlTicketStatus.SelectedIndex = 0;
            ddlPricing.SelectedIndex = 0;

            lblFormTitle.Text = "Add New Ticket";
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
