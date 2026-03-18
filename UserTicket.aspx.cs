using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// User Ticket History page - Complex query to display tickets purchased in last 6 months
    /// 
    /// SQL Query (parameterized with :userId):
    /// SELECT u.user_id, u.user_name, u.user_address, u.user_phone, u.user_email,
    ///        t.ticket_id, t.ticket_number, t.ticket_status, b.booking_date, s.show_date, s.show_time, m.movie_title
    /// FROM users u
    /// JOIN booking b ON u.user_id = b.user_id
    /// JOIN ticket t ON b.booking_id = t.booking_id
    /// JOIN show s ON b.show_id = s.show_id
    /// JOIN movie m ON s.movie_id = m.movie_id
    /// WHERE u.user_id = :userId AND b.booking_date >= ADD_MONTHS(SYSDATE, -6);
    /// </summary>
    public partial class UserTicket : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "BOOKING_DATE"; }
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
                LoadUserDropdown();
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
        /// Load users into dropdown
        /// </summary>
        private void LoadUserDropdown()
        {
            try
            {
                string query = "SELECT USER_ID, USER_NAME || ' (' || USER_EMAIL || ')' AS DISPLAY_NAME FROM USERS ORDER BY USER_NAME";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ddlUser.DataSource = dt;
                            ddlUser.DataTextField = "DISPLAY_NAME";
                            ddlUser.DataValueField = "USER_ID";
                            ddlUser.DataBind();

                            ddlUser.Items.Insert(0, new ListItem("-- Select User --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading users: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Handle user selection change
        /// </summary>
        protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlUser.SelectedValue))
            {
                int userId = Convert.ToInt32(ddlUser.SelectedValue);
                LoadUserDetails(userId);
                LoadUserTickets(userId);
                pnlUserDetails.Visible = true;
                pnlStats.Visible = true;
            }
            else
            {
                pnlUserDetails.Visible = false;
                pnlStats.Visible = false;
                gvUserTickets.DataSource = null;
                gvUserTickets.DataBind();
            }
        }

        /// <summary>
        /// Load user details into labels
        /// </summary>
        private void LoadUserDetails(int userId)
        {
            try
            {
                string query = "SELECT USER_NAME, USER_ADDRESS, USER_PHONE, USER_EMAIL FROM USERS WHERE USER_ID = :userId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":userId", userId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblUserName.Text = reader["USER_NAME"]?.ToString() ?? "N/A";
                                lblUserAddress.Text = reader["USER_ADDRESS"]?.ToString() ?? "N/A";
                                lblUserPhone.Text = reader["USER_PHONE"]?.ToString() ?? "N/A";
                                lblUserEmail.Text = reader["USER_EMAIL"]?.ToString() ?? "N/A";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading user details: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load tickets for selected user from last 6 months
        /// Uses the exact SQL query specified in requirements
        /// </summary>
        private void LoadUserTickets(int userId)
        {
            try
            {
                /*
                 * SQL Query (parameterized with :userId):
                 * SELECT u.user_id, u.user_name, u.user_address, u.user_phone, u.user_email,
                 *        t.ticket_id, t.ticket_number, t.ticket_status, b.booking_date, s.show_date, s.show_time, m.movie_title
                 * FROM users u
                 * JOIN booking b ON u.user_id = b.user_id
                 * JOIN ticket t ON b.booking_id = t.booking_id
                 * JOIN show s ON b.show_id = s.show_id
                 * JOIN movie m ON s.movie_id = m.movie_id
                 * WHERE u.user_id = :userId AND b.booking_date >= ADD_MONTHS(SYSDATE, -6);
                 */
                string query = $@"
                    SELECT u.USER_ID, u.USER_NAME, u.USER_ADDRESS, u.USER_PHONE, u.USER_EMAIL,
                           t.TICKET_ID, t.TICKET_NUMBER, t.TICKET_STATUS, b.BOOKING_DATE, 
                           s.SHOW_DATE, s.SHOW_TIME, m.MOVIE_TITLE
                    FROM USERS u
                    JOIN BOOKING b ON u.USER_ID = b.USER_ID
                    JOIN TICKET t ON b.BOOKING_ID = t.BOOKING_ID
                    JOIN SHOW s ON b.SHOW_ID = s.SHOW_ID
                    JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                    WHERE u.USER_ID = :userId AND b.BOOKING_DATE >= ADD_MONTHS(SYSDATE, -6)
                    ORDER BY {SortExpression} {SortDirection}";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":userId", userId));

                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvUserTickets.DataSource = dt;
                            gvUserTickets.DataBind();

                            // Update stats
                            lblTotalTickets.Text = dt.Rows.Count.ToString();
                            
                            int paidCount = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["TICKET_STATUS"]?.ToString()?.ToLower() == "paid")
                                    paidCount++;
                            }
                            lblPaidTickets.Text = paidCount.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading tickets: {ex.Message}", false);
            }
        }

        protected void gvUserTickets_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUserTickets.PageIndex = e.NewPageIndex;
            if (!string.IsNullOrEmpty(ddlUser.SelectedValue))
            {
                LoadUserTickets(Convert.ToInt32(ddlUser.SelectedValue));
            }
        }

        protected void gvUserTickets_Sorting(object sender, GridViewSortEventArgs e)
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
            
            if (!string.IsNullOrEmpty(ddlUser.SelectedValue))
            {
                LoadUserTickets(Convert.ToInt32(ddlUser.SelectedValue));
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
