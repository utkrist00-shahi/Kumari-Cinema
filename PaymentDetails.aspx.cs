using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    public partial class PaymentDetails : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        // Sorting properties
        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "PRICE_ID"; }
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
                LoadPricing();
            }
        }

        private void LoadPricing()
        {
            try
            {
                string query = @"SELECT PRICE_ID, PRICE_AMOUNT, DISCOUNT, 
                                 (PRICE_AMOUNT - (PRICE_AMOUNT * DISCOUNT / 100)) AS FINAL_PRICE,
                                 PAYMENT_METHOD, PAYMENT_STATUS, IS_PUBLIC_HOLIDAY, IS_RELEASE_WEEK
                                 FROM PRICING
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
                            gvPricing.DataSource = dt;
                            gvPricing.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading pricing: " + ex.Message, false);
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!IsValid)
                return;

            try
            {
                // Safely parse price amount - trim whitespace and handle conversion errors
                decimal priceAmount = 0;
                if (!string.IsNullOrWhiteSpace(txtPriceAmount.Text) && 
                    decimal.TryParse(txtPriceAmount.Text.Trim(), out decimal parsedAmount))
                {
                    priceAmount = parsedAmount;
                }
                else
                {
                    ShowMessage("Error: Price amount must be a valid number.", false);
                    return;
                }

                // Safely parse discount - trim whitespace and handle conversion errors
                decimal discount = 0;
                if (!string.IsNullOrWhiteSpace(txtDiscount.Text) && 
                    decimal.TryParse(txtDiscount.Text.Trim(), out decimal parsedDiscount))
                {
                    discount = parsedDiscount;
                }
                else if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
                {
                    ShowMessage("Error: Discount must be a valid number.", false);
                    return;
                }

                string paymentMethod = ddlPaymentMethod.SelectedValue;
                string paymentStatus = ddlPaymentStatus.SelectedValue;
                string isPublicHoliday = chkIsPublicHoliday.Checked ? "Y" : "N";
                string isReleaseWeek = chkIsReleaseWeek.Checked ? "Y" : "N";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(
                        "INSERT INTO PRICING (PRICE_ID, PRICE_AMOUNT, DISCOUNT, PAYMENT_METHOD, PAYMENT_STATUS, IS_PUBLIC_HOLIDAY, IS_RELEASE_WEEK) " +
                        "VALUES (PRICING_SEQ.NEXTVAL, :priceAmount, :discount, :paymentMethod, :paymentStatus, :isPublicHoliday, :isReleaseWeek)",
                        conn))
                    {
                        cmd.Parameters.Add(":priceAmount", Oracle.ManagedDataAccess.Client.OracleDbType.Decimal).Value = priceAmount;
                        cmd.Parameters.Add(":discount", Oracle.ManagedDataAccess.Client.OracleDbType.Decimal).Value = discount;
                        cmd.Parameters.Add(":paymentMethod", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = string.IsNullOrEmpty(paymentMethod) ? DBNull.Value : (object)paymentMethod;
                        cmd.Parameters.Add(":paymentStatus", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = string.IsNullOrEmpty(paymentStatus) ? DBNull.Value : (object)paymentStatus;
                        cmd.Parameters.Add(":isPublicHoliday", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = isPublicHoliday;
                        cmd.Parameters.Add(":isReleaseWeek", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = isReleaseWeek;

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Pricing added successfully!", true);
                ClearForm();
                LoadPricing();
            }
            catch (Exception ex)
            {
                ShowMessage("Error adding pricing: " + ex.Message, false);
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsValid)
                return;

            try
            {
                if (string.IsNullOrWhiteSpace(hfPriceId.Value) || !int.TryParse(hfPriceId.Value, out int priceId))
                {
                    ShowMessage("Error: Invalid pricing ID.", false);
                    return;
                }
                
                // Safely parse price amount - trim whitespace and handle conversion errors
                decimal priceAmount = 0;
                if (!string.IsNullOrWhiteSpace(txtPriceAmount.Text) && 
                    decimal.TryParse(txtPriceAmount.Text.Trim(), out decimal parsedAmount))
                {
                    priceAmount = parsedAmount;
                }
                else
                {
                    ShowMessage("Error: Price amount must be a valid number.", false);
                    return;
                }

                // Safely parse discount - trim whitespace and handle conversion errors
                decimal discount = 0;
                if (!string.IsNullOrWhiteSpace(txtDiscount.Text) && 
                    decimal.TryParse(txtDiscount.Text.Trim(), out decimal parsedDiscount))
                {
                    discount = parsedDiscount;
                }
                else if (!string.IsNullOrWhiteSpace(txtDiscount.Text))
                {
                    ShowMessage("Error: Discount must be a valid number.", false);
                    return;
                }

                string paymentMethod = ddlPaymentMethod.SelectedValue;
                string paymentStatus = ddlPaymentStatus.SelectedValue;
                string isPublicHoliday = chkIsPublicHoliday.Checked ? "Y" : "N";
                string isReleaseWeek = chkIsReleaseWeek.Checked ? "Y" : "N";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(
                        "UPDATE PRICING SET PRICE_AMOUNT = :priceAmount, DISCOUNT = :discount, " +
                        "PAYMENT_METHOD = :paymentMethod, PAYMENT_STATUS = :paymentStatus, " +
                        "IS_PUBLIC_HOLIDAY = :isPublicHoliday, IS_RELEASE_WEEK = :isReleaseWeek WHERE PRICE_ID = :priceId",
                        conn))
                    {
                        cmd.Parameters.Add(":priceAmount", Oracle.ManagedDataAccess.Client.OracleDbType.Decimal).Value = priceAmount;
                        cmd.Parameters.Add(":discount", Oracle.ManagedDataAccess.Client.OracleDbType.Decimal).Value = discount;
                        cmd.Parameters.Add(":paymentMethod", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = string.IsNullOrEmpty(paymentMethod) ? DBNull.Value : (object)paymentMethod;
                        cmd.Parameters.Add(":paymentStatus", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = string.IsNullOrEmpty(paymentStatus) ? DBNull.Value : (object)paymentStatus;
                        cmd.Parameters.Add(":isPublicHoliday", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = isPublicHoliday;
                        cmd.Parameters.Add(":isReleaseWeek", Oracle.ManagedDataAccess.Client.OracleDbType.Varchar2).Value = isReleaseWeek;
                        cmd.Parameters.Add(":priceId", Oracle.ManagedDataAccess.Client.OracleDbType.Int32).Value = priceId;

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Pricing updated successfully!", true);
                ClearForm();
                LoadPricing();
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating pricing: " + ex.Message, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtPriceAmount.Text = "";
            txtDiscount.Text = "0";
            ddlPaymentMethod.SelectedIndex = 0;
            ddlPaymentStatus.SelectedIndex = 0;
            chkIsPublicHoliday.Checked = false;
            chkIsReleaseWeek.Checked = false;
            hfPriceId.Value = "";
            lblFormTitle.Text = "Add New Pricing";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
        }

        protected void gvPricing_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPricing.PageIndex = e.NewPageIndex;
            LoadPricing();
        }

        protected void gvPricing_Sorting(object sender, GridViewSortEventArgs e)
        {
            SortExpression = e.SortExpression;
            SortDirection = SortDirection == "ASC" ? "DESC" : "ASC";
            LoadPricing();
        }

        protected void gvPricing_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName == "EditPrice")
                {
                    int priceId = Convert.ToInt32(e.CommandArgument);
                    LoadPricingForEdit(priceId);
                }
                else if (e.CommandName == "DeletePrice")
                {
                    int priceId = Convert.ToInt32(e.CommandArgument);
                    DeletePricing(priceId);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        private void LoadPricingForEdit(int priceId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("SELECT * FROM PRICING WHERE PRICE_ID = :priceId", conn))
                    {
                        cmd.Parameters.Add(":priceId", Oracle.ManagedDataAccess.Client.OracleDbType.Int32).Value = priceId;

                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                hfPriceId.Value = priceId.ToString();
                                
                                // Safely convert values
                                if (reader["PRICE_AMOUNT"] != DBNull.Value)
                                {
                                    decimal amount = Convert.ToDecimal(reader["PRICE_AMOUNT"]);
                                    txtPriceAmount.Text = amount.ToString("F2");
                                }
                                
                                if (reader["DISCOUNT"] != DBNull.Value)
                                {
                                    decimal discountVal = Convert.ToDecimal(reader["DISCOUNT"]);
                                    txtDiscount.Text = discountVal.ToString("F2");
                                }
                                else
                                {
                                    txtDiscount.Text = "0";
                                }
                                
                                if (reader["PAYMENT_METHOD"] != DBNull.Value)
                                {
                                    ddlPaymentMethod.SelectedValue = reader["PAYMENT_METHOD"].ToString();
                                }
                                
                                if (reader["PAYMENT_STATUS"] != DBNull.Value)
                                {
                                    ddlPaymentStatus.SelectedValue = reader["PAYMENT_STATUS"].ToString();
                                }
                                
                                chkIsPublicHoliday.Checked = reader["IS_PUBLIC_HOLIDAY"]?.ToString() == "Y";
                                chkIsReleaseWeek.Checked = reader["IS_RELEASE_WEEK"]?.ToString() == "Y";

                                lblFormTitle.Text = "Edit Pricing";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading pricing for edit: " + ex.Message, false);
            }
        }

        private void DeletePricing(int priceId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand("DELETE FROM PRICING WHERE PRICE_ID = :priceId", conn))
                    {
                        cmd.Parameters.Add(":priceId", Oracle.ManagedDataAccess.Client.OracleDbType.Int32).Value = priceId;
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Pricing deleted successfully!", true);
                LoadPricing();
            }
            catch (Exception ex)
            {
                ShowMessage("Error deleting pricing: " + ex.Message, false);
            }
        }

        protected string GetSpecialFlags(string isPublicHoliday, string isReleaseWeek)
        {
            string flags = "";
            if (isPublicHoliday == "Y")
                flags += "<span class='badge bg-warning'>Holiday</span> ";
            if (isReleaseWeek == "Y")
                flags += "<span class='badge bg-info'>Release</span>";
            return flags.Trim();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success d-block" : "alert alert-danger d-block";
            lblMessage.Visible = true;
        }
    }
}
