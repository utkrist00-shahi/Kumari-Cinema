using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// Home page with dashboard displaying statistics and charts for KumariCinemas
    /// </summary>
    public partial class Home : Page
    {
        // Connection string retrieved from Web.config
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load dashboard data on initial page load
                LoadDashboardStatistics();
                LoadTicketsPerMovieChart();
                LoadOccupancyChart();
                LoadSalesOverTimeChart();
            }
        }

        /// <summary>
        /// Load summary statistics for the dashboard cards
        /// </summary>
        private void LoadDashboardStatistics()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // Get movie count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM MOVIE", conn))
                    {
                        lblMovieCount.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Get ticket count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM TICKET", conn))
                    {
                        lblTicketCount.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Get user count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM USERS", conn))
                    {
                        lblUserCount.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }

                    // Get theater count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM THEATRE", conn))
                    {
                        lblTheaterCount.Text = cmd.ExecuteScalar()?.ToString() ?? "0";
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading statistics: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load bar chart showing tickets sold per movie
        /// Query: COUNT(ticket_id) GROUP BY movie_id
        /// </summary>
        private void LoadTicketsPerMovieChart()
        {
            try
            {
                string query = @"
                    SELECT m.movie_title, COUNT(t.ticket_id) AS ticket_count
                    FROM MOVIE m
                    LEFT JOIN SHOW s ON m.movie_id = s.movie_id
                    LEFT JOIN BOOKING b ON s.show_id = b.show_id
                    LEFT JOIN TICKET t ON b.booking_id = t.booking_id
                    GROUP BY m.movie_id, m.movie_title
                    ORDER BY ticket_count DESC
                    FETCH FIRST 10 ROWS ONLY";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ChartTicketsPerMovie.Series["TicketsSold"].Points.Clear();

                            foreach (DataRow row in dt.Rows)
                            {
                                string movieTitle = row["movie_title"]?.ToString() ?? "Unknown";
                                // Truncate long titles for display
                                if (movieTitle.Length > 15)
                                    movieTitle = movieTitle.Substring(0, 15) + "...";
                                
                                int ticketCount = Convert.ToInt32(row["ticket_count"]);
                                ChartTicketsPerMovie.Series["TicketsSold"].Points.AddXY(movieTitle, ticketCount);
                            }

                            // If no data, add placeholder
                            if (dt.Rows.Count == 0)
                            {
                                ChartTicketsPerMovie.Series["TicketsSold"].Points.AddXY("No Data", 0);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ChartTicketsPerMovie.Series["TicketsSold"].Points.AddXY("Error", 0);
                ShowMessage($"Error loading tickets chart: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load pie chart showing average occupancy rates across halls
        /// </summary>
        private void LoadOccupancyChart()
        {
            try
            {
                string query = @"
                    SELECT h.hall_name, 
                           ROUND(NVL(COUNT(CASE WHEN t.ticket_status = 'Paid' THEN 1 END) * 100.0 / NULLIF(h.hall_capacity, 0), 0), 2) AS occupancy
                    FROM HALL h
                    LEFT JOIN SHOW s ON h.hall_id = s.hall_id
                    LEFT JOIN BOOKING b ON s.show_id = b.show_id
                    LEFT JOIN TICKET t ON b.booking_id = t.booking_id
                    GROUP BY h.hall_id, h.hall_name, h.hall_capacity
                    FETCH FIRST 8 ROWS ONLY";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ChartOccupancy.Series["Occupancy"].Points.Clear();

                            // Define colors for pie chart segments
                            System.Drawing.Color[] colors = {
                                System.Drawing.Color.FromArgb(229, 9, 20),   // Red
                                System.Drawing.Color.FromArgb(245, 197, 24), // Gold
                                System.Drawing.Color.FromArgb(40, 167, 69),  // Green
                                System.Drawing.Color.FromArgb(0, 123, 255),  // Blue
                                System.Drawing.Color.FromArgb(255, 193, 7),  // Yellow
                                System.Drawing.Color.FromArgb(23, 162, 184), // Cyan
                                System.Drawing.Color.FromArgb(111, 66, 193), // Purple
                                System.Drawing.Color.FromArgb(253, 126, 20)  // Orange
                            };

                            int colorIndex = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                string hallName = row["hall_name"]?.ToString() ?? "Unknown";
                                decimal occupancy = row["occupancy"] != DBNull.Value ? Convert.ToDecimal(row["occupancy"]) : 0;
                                
                                DataPoint point = new DataPoint();
                                point.SetValueXY(hallName, occupancy);
                                point.Color = colors[colorIndex % colors.Length];
                                ChartOccupancy.Series["Occupancy"].Points.Add(point);
                                
                                colorIndex++;
                            }

                            // If no data, add placeholder
                            if (dt.Rows.Count == 0)
                            {
                                ChartOccupancy.Series["Occupancy"].Points.AddXY("No Data", 100);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ChartOccupancy.Series["Occupancy"].Points.AddXY("Error", 100);
                ShowMessage($"Error loading occupancy chart: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Load line chart showing ticket sales over the last 30 days
        /// Query: GROUP BY booking_date
        /// </summary>
        private void LoadSalesOverTimeChart()
        {
            try
            {
                string query = @"
                    SELECT TRUNC(b.booking_date) AS sale_date, COUNT(t.ticket_id) AS tickets_sold
                    FROM BOOKING b
                    JOIN TICKET t ON b.booking_id = t.booking_id
                    WHERE b.booking_date >= SYSDATE - 30
                    GROUP BY TRUNC(b.booking_date)
                    ORDER BY sale_date";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            ChartSalesOverTime.Series["Sales"].Points.Clear();

                            foreach (DataRow row in dt.Rows)
                            {
                                DateTime saleDate = Convert.ToDateTime(row["sale_date"]);
                                int ticketsSold = Convert.ToInt32(row["tickets_sold"]);
                                ChartSalesOverTime.Series["Sales"].Points.AddXY(saleDate, ticketsSold);
                            }

                            // If no data, add placeholder points
                            if (dt.Rows.Count == 0)
                            {
                                for (int i = 0; i < 7; i++)
                                {
                                    ChartSalesOverTime.Series["Sales"].Points.AddXY(DateTime.Today.AddDays(-6 + i), 0);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Add placeholder data on error
                for (int i = 0; i < 7; i++)
                {
                    ChartSalesOverTime.Series["Sales"].Points.AddXY(DateTime.Today.AddDays(-6 + i), 0);
                }
                ShowMessage($"Error loading sales chart: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Display success or error message to user
        /// </summary>
        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            lblMessage.Visible = true;
        }
    }
}
