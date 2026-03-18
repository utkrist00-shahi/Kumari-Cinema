using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// User Management page - CRUD operations for USERS table
    /// Test cases:
    /// 1. Insert: Add user with name "John Doe", email "john@example.com"
    /// 2. Update: Change user's phone number
    /// 3. Delete: Remove a user (check FK constraints)
    /// </summary>
    public partial class UserDetails : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;
        
        // ViewState properties for sorting
        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "USER_ID"; }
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
                BindUserGrid();
            }
        }

        /// <summary>
        /// Bind users data to GridView with sorting support
        /// </summary>
        private void BindUserGrid()
        {
            try
            {
                string query = $"SELECT USER_ID, USER_NAME, USER_ADDRESS, USER_PHONE, USER_EMAIL FROM USERS ORDER BY {SortExpression} {SortDirection}";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvUsers.DataSource = dt;
                            gvUsers.DataBind();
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
        /// Insert new user into database using parameterized query
        /// Uses Oracle sequence USER_SEQ for auto-increment
        /// </summary>
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                // Parameterized INSERT query to prevent SQL injection
                string query = @"INSERT INTO USERS (USER_ID, USER_NAME, USER_ADDRESS, USER_PHONE, USER_EMAIL) 
                                 VALUES (USER_SEQ.NEXTVAL, :userName, :userAddress, :userPhone, :userEmail)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":userName", txtUserName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":userAddress", string.IsNullOrEmpty(txtUserAddress.Text) ? (object)DBNull.Value : txtUserAddress.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":userPhone", string.IsNullOrEmpty(txtUserPhone.Text) ? (object)DBNull.Value : txtUserPhone.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":userEmail", txtUserEmail.Text.Trim()));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("User added successfully!", true);
                            ClearForm();
                            BindUserGrid();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // Unique constraint violation
                {
                    ShowMessage("Error: Email address already exists. Please use a different email.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding user: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Update existing user using parameterized query
        /// </summary>
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int userId = Convert.ToInt32(hfUserId.Value);
                string query = @"UPDATE USERS SET USER_NAME = :userName, USER_ADDRESS = :userAddress, 
                                 USER_PHONE = :userPhone, USER_EMAIL = :userEmail WHERE USER_ID = :userId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":userName", txtUserName.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":userAddress", string.IsNullOrEmpty(txtUserAddress.Text) ? (object)DBNull.Value : txtUserAddress.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":userPhone", string.IsNullOrEmpty(txtUserPhone.Text) ? (object)DBNull.Value : txtUserPhone.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":userEmail", txtUserEmail.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":userId", userId));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("User updated successfully!", true);
                            ClearForm();
                            BindUserGrid();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // Unique constraint violation
                {
                    ShowMessage("Error: Email address already exists.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating user: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Handle GridView row commands (Edit, Delete)
        /// </summary>
        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditUser")
            {
                LoadUserForEdit(userId);
            }
            else if (e.CommandName == "DeleteUser")
            {
                DeleteUser(userId);
            }
        }

        /// <summary>
        /// Load user data into form for editing
        /// </summary>
        private void LoadUserForEdit(int userId)
        {
            try
            {
                string query = "SELECT USER_ID, USER_NAME, USER_ADDRESS, USER_PHONE, USER_EMAIL FROM USERS WHERE USER_ID = :userId";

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
                                hfUserId.Value = reader["USER_ID"].ToString();
                                txtUserName.Text = reader["USER_NAME"]?.ToString();
                                txtUserAddress.Text = reader["USER_ADDRESS"]?.ToString();
                                txtUserPhone.Text = reader["USER_PHONE"]?.ToString();
                                txtUserEmail.Text = reader["USER_EMAIL"]?.ToString();

                                // Switch to edit mode
                                lblFormTitle.Text = "Edit User";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading user: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Delete user from database (with FK constraint check)
        /// </summary>
        private void DeleteUser(int userId)
        {
            try
            {
                string query = "DELETE FROM USERS WHERE USER_ID = :userId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":userId", userId));
                        int result = cmd.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            ShowMessage("User deleted successfully!", true);
                            BindUserGrid();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292) // FK constraint violation
                {
                    ShowMessage("Cannot delete user: User has associated bookings.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error deleting user: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Cancel edit and reset form
        /// </summary>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /// <summary>
        /// Handle GridView paging
        /// </summary>
        protected void gvUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUsers.PageIndex = e.NewPageIndex;
            BindUserGrid();
        }

        /// <summary>
        /// Handle GridView sorting
        /// </summary>
        protected void gvUsers_Sorting(object sender, GridViewSortEventArgs e)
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
            BindUserGrid();
        }

        /// <summary>
        /// Clear form and reset to insert mode
        /// </summary>
        private void ClearForm()
        {
            hfUserId.Value = string.Empty;
            txtUserName.Text = string.Empty;
            txtUserAddress.Text = string.Empty;
            txtUserPhone.Text = string.Empty;
            txtUserEmail.Text = string.Empty;

            lblFormTitle.Text = "Add New User";
            btnInsert.Visible = true;
            btnUpdate.Visible = false;
        }

        /// <summary>
        /// Display success or error message
        /// </summary>
        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            lblMessage.Visible = true;
        }
    }
}
