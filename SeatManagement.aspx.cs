using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    public partial class SeatManagement : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        // Sorting properties
        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "SEAT_ID"; }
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
                LoadBookings();
                LoadSeats();
                LoadStats();
            }
        }

        private void LoadBookings()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(
                        "SELECT BOOKING_ID, TO_CHAR(BOOKING_ID) AS BOOKING_DISPLAY FROM BOOKING ORDER BY BOOKING_ID DESC", conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            ddlBooking.DataSource = dt;
                            ddlBooking.DataTextField = "BOOKING_DISPLAY";
                            ddlBooking.DataValueField = "BOOKING_ID";
                            ddlBooking.DataBind();
                            ddlBooking.Items.Insert(0, new ListItem("-- Select Booking --", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading bookings: " + ex.Message, false);
            }
        }

        private void LoadSeats()
        {
            try
            {
                string query = @"SELECT s.SEAT_ID, s.BOOKING_ID, u.USER_NAME, m.MOVIE_TITLE, 
                                 s.SEAT_ROW, s.SEAT_NUMBER, s.SEAT_IS_AVAILABLE
                                 FROM SEAT s
                                 LEFT JOIN BOOKING b ON s.BOOKING_ID = b.BOOKING_ID
                                 LEFT JOIN USERS u ON b.USER_ID = u.USER_ID
                                 LEFT JOIN SHOW sh ON b.SHOW_ID = sh.SHOW_ID
                                 LEFT JOIN MOVIE m ON sh.MOVIE_ID = m.MOVIE_ID
                                 ORDER BY " + SortExpression + " " + SortDirection;

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvSeats.DataSource = dt;
                            gvSeats.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading seats: " + ex.Message, false);
            }
        }

        private void LoadStats()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // Total seats
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM SEAT", conn))
                    {
                        var result = cmd.ExecuteScalar();
                        lblTotalSeats.Text = result != null ? result.ToString() : "0";
                    }

                    // Available seats
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM SEAT WHERE SEAT_IS_AVAILABLE = 'Y'", conn))
                    {
                        var result = cmd.ExecuteScalar();
                        lblAvailableSeats.Text = result != null ? result.ToString() : "0";
                    }

                    // Booked seats
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM SEAT WHERE SEAT_IS_AVAILABLE = 'N'", conn))
                    {
                        var result = cmd.ExecuteScalar();
                        lblBookedSeats.Text = result != null ? result.ToString() : "0";
                    }

                    // Availability percentage
                    using (OracleCommand cmd = new OracleCommand(
                        "SELECT CASE WHEN COUNT(*) = 0 THEN 0 ELSE ROUND(SUM(CASE WHEN SEAT_IS_AVAILABLE = 'Y' THEN 1 ELSE 0 END) / COUNT(*) * 100, 2) END FROM SEAT", 
                        conn))
                    {
                        var result = cmd.ExecuteScalar();
                        lblAvailabilityPercent.Text = result != null ? result.ToString() + "%" : "0%";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading stats: " + ex.Message, false);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!IsValid)
                return;

            try
            {
                int bookingId = Convert.ToInt32(ddlBooking.SelectedValue);
                int seatRow = Convert.ToInt32(txtSeatRow.Text);
                int seatNumber = Convert.ToInt32(txtSeatNumber.Text);
                string seatAvailable = chkSeatAvailable.Checked ? "Y" : "N";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(
                        "INSERT INTO SEAT (SEAT_ID, BOOKING_ID, SEAT_ROW, SEAT_NUMBER, SEAT_IS_AVAILABLE) " +
                        "VALUES (SEAT_SEQ.NEXTVAL, :bookingId, :seatRow, :seatNumber, :seatAvailable)",
                        conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                        cmd.Parameters.Add(new OracleParameter(":seatRow", seatRow));
                        cmd.Parameters.Add(new OracleParameter(":seatNumber", seatNumber));
                        cmd.Parameters.Add(new OracleParameter(":seatAvailable", seatAvailable));

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Seat added successfully!", true);
                ClearForm();
                LoadSeats();
                LoadStats();
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding seat: " + ex.Message, false);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsValid)
                return;

            try
            {
                int seatId = Convert.ToInt32(hfSeatId.Value);
                int bookingId = Convert.ToInt32(ddlBooking.SelectedValue);
                int seatRow = Convert.ToInt32(txtSeatRow.Text);
                int seatNumber = Convert.ToInt32(txtSeatNumber.Text);
                string seatAvailable = chkSeatAvailable.Checked ? "Y" : "N";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(
                        "UPDATE SEAT SET BOOKING_ID = :bookingId, SEAT_ROW = :seatRow, " +
                        "SEAT_NUMBER = :seatNumber, SEAT_IS_AVAILABLE = :seatAvailable WHERE SEAT_ID = :seatId",
                        conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":seatId", seatId));
                        cmd.Parameters.Add(new OracleParameter(":bookingId", bookingId));
                        cmd.Parameters.Add(new OracleParameter(":seatRow", seatRow));
                        cmd.Parameters.Add(new OracleParameter(":seatNumber", seatNumber));
                        cmd.Parameters.Add(new OracleParameter(":seatAvailable", seatAvailable));

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Seat updated successfully!", true);
                ClearForm();
                LoadSeats();
                LoadStats();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating seat: " + ex.Message, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            ddlBooking.SelectedIndex = 0;
            txtSeatRow.Text = "";
            txtSeatNumber.Text = "";
            chkSeatAvailable.Checked = true;
            hfSeatId.Value = "";
            lblFormTitle.Text = "Add Seat";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
        }

        protected void gvSeats_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvSeats.PageIndex = e.NewPageIndex;
            LoadSeats();
        }

        protected void gvSeats_Sorting(object sender, GridViewSortEventArgs e)
        {
            SortExpression = e.SortExpression;
            SortDirection = SortDirection == "ASC" ? "DESC" : "ASC";
            LoadSeats();
        }

        protected void gvSeats_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditSeat")
                {
                    int seatId = Convert.ToInt32(e.CommandArgument);
                    LoadSeatForEdit(seatId);
                }
                else if (e.CommandName == "DeleteSeat")
                {
                    int seatId = Convert.ToInt32(e.CommandArgument);
                    DeleteSeat(seatId);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private void LoadSeatForEdit(int seatId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT * FROM SEAT WHERE SEAT_ID = :seatId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":seatId", seatId));

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfSeatId.Value = seatId.ToString();
                                ddlBooking.SelectedValue = reader["BOOKING_ID"].ToString();
                                txtSeatRow.Text = reader["SEAT_ROW"].ToString();
                                txtSeatNumber.Text = reader["SEAT_NUMBER"].ToString();
                                chkSeatAvailable.Checked = reader["SEAT_IS_AVAILABLE"].ToString() == "Y";

                                lblFormTitle.Text = "Edit Seat";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading seat for edit: " + ex.Message, false);
            }
        }

        private void DeleteSeat(int seatId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM SEAT WHERE SEAT_ID = :seatId", conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":seatId", seatId));
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Seat deleted successfully!", true);
                LoadSeats();
                LoadStats();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting seat: " + ex.Message, false);
            }
        }

        protected string GetSeatStatusBadge(string seatAvailable)
        {
            if (seatAvailable == "Y")
                return "<span class='badge bg-success'>Available</span>";
            else
                return "<span class='badge bg-danger'>Booked</span>";
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success d-block" : "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
    }
}
