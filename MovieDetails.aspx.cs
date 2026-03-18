using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema
{
    /// <summary>
    /// Movie Management page - CRUD operations for MOVIE table
    /// Test cases:
    /// 1. Insert: Add movie "Inception" with duration 148, genre "Sci-Fi"
    /// 2. Update: Change movie duration
    /// 3. Delete: Remove a movie (check FK constraints with SHOW table)
    /// </summary>
    public partial class MovieDetails : Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["KumariCinemasConnection"]?.ConnectionString;

        private string SortExpression
        {
            get { return ViewState["SortExpression"] as string ?? "MOVIE_ID"; }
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
                BindMovieGrid();
            }
        }

        /// <summary>
        /// Bind movies data to GridView with sorting support
        /// </summary>
        private void BindMovieGrid()
        {
            try
            {
                string query = $@"SELECT MOVIE_ID, MOVIE_TITLE, MOVIE_DURATION, MOVIE_GENRE, 
                                  MOVIE_LANGUAGE, MOVIE_RELEASE_DATE 
                                  FROM MOVIE ORDER BY {SortExpression} {SortDirection}";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvMovies.DataSource = dt;
                            gvMovies.DataBind();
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
        /// Insert new movie using parameterized query
        /// Uses Oracle sequence MOVIE_SEQ for auto-increment
        /// </summary>
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string query = @"INSERT INTO MOVIE (MOVIE_ID, MOVIE_TITLE, MOVIE_DURATION, MOVIE_GENRE, MOVIE_LANGUAGE, MOVIE_RELEASE_DATE) 
                                 VALUES (MOVIE_SEQ.NEXTVAL, :movieTitle, :movieDuration, :movieGenre, :movieLanguage, :releaseDate)";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieTitle", txtMovieTitle.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":movieDuration", Convert.ToInt32(txtMovieDuration.Text)));
                        cmd.Parameters.Add(new OracleParameter(":movieGenre", string.IsNullOrEmpty(ddlMovieGenre.SelectedValue) ? (object)DBNull.Value : ddlMovieGenre.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter(":movieLanguage", string.IsNullOrEmpty(ddlMovieLanguage.SelectedValue) ? (object)DBNull.Value : ddlMovieLanguage.SelectedValue));
                        
                        DateTime releaseDate;
                        if (DateTime.TryParse(txtReleaseDate.Text, out releaseDate))
                        {
                            cmd.Parameters.Add(new OracleParameter(":releaseDate", releaseDate));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter(":releaseDate", DBNull.Value));
                        }

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Movie added successfully!", true);
                            ClearForm();
                            BindMovieGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error adding movie: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Update existing movie using parameterized query
        /// </summary>
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                int movieId = Convert.ToInt32(hfMovieId.Value);
                string query = @"UPDATE MOVIE SET MOVIE_TITLE = :movieTitle, MOVIE_DURATION = :movieDuration, 
                                 MOVIE_GENRE = :movieGenre, MOVIE_LANGUAGE = :movieLanguage, 
                                 MOVIE_RELEASE_DATE = :releaseDate WHERE MOVIE_ID = :movieId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieTitle", txtMovieTitle.Text.Trim()));
                        cmd.Parameters.Add(new OracleParameter(":movieDuration", Convert.ToInt32(txtMovieDuration.Text)));
                        cmd.Parameters.Add(new OracleParameter(":movieGenre", string.IsNullOrEmpty(ddlMovieGenre.SelectedValue) ? (object)DBNull.Value : ddlMovieGenre.SelectedValue));
                        cmd.Parameters.Add(new OracleParameter(":movieLanguage", string.IsNullOrEmpty(ddlMovieLanguage.SelectedValue) ? (object)DBNull.Value : ddlMovieLanguage.SelectedValue));
                        
                        DateTime releaseDate;
                        if (DateTime.TryParse(txtReleaseDate.Text, out releaseDate))
                        {
                            cmd.Parameters.Add(new OracleParameter(":releaseDate", releaseDate));
                        }
                        else
                        {
                            cmd.Parameters.Add(new OracleParameter(":releaseDate", DBNull.Value));
                        }
                        
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Movie updated successfully!", true);
                            ClearForm();
                            BindMovieGrid();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating movie: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Handle GridView row commands
        /// </summary>
        protected void gvMovies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int movieId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditMovie")
            {
                LoadMovieForEdit(movieId);
            }
            else if (e.CommandName == "DeleteMovie")
            {
                DeleteMovie(movieId);
            }
        }

        /// <summary>
        /// Load movie data into form for editing
        /// </summary>
        private void LoadMovieForEdit(int movieId)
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
                                hfMovieId.Value = reader["MOVIE_ID"].ToString();
                                txtMovieTitle.Text = reader["MOVIE_TITLE"]?.ToString();
                                txtMovieDuration.Text = reader["MOVIE_DURATION"]?.ToString();
                                
                                if (reader["MOVIE_GENRE"] != DBNull.Value)
                                {
                                    ddlMovieGenre.SelectedValue = reader["MOVIE_GENRE"].ToString();
                                }
                                
                                if (reader["MOVIE_LANGUAGE"] != DBNull.Value)
                                {
                                    ddlMovieLanguage.SelectedValue = reader["MOVIE_LANGUAGE"].ToString();
                                }
                                
                                if (reader["MOVIE_RELEASE_DATE"] != DBNull.Value)
                                {
                                    txtReleaseDate.Text = Convert.ToDateTime(reader["MOVIE_RELEASE_DATE"]).ToString("yyyy-MM-dd");
                                }

                                lblFormTitle.Text = "Edit Movie";
                                btnInsert.Visible = false;
                                btnUpdate.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading movie: {ex.Message}", false);
            }
        }

        /// <summary>
        /// Delete movie from database
        /// </summary>
        private void DeleteMovie(int movieId)
        {
            try
            {
                string query = "DELETE FROM MOVIE WHERE MOVIE_ID = :movieId";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(new OracleParameter(":movieId", movieId));
                        int result = cmd.ExecuteNonQuery();
                        
                        if (result > 0)
                        {
                            ShowMessage("Movie deleted successfully!", true);
                            BindMovieGrid();
                        }
                    }
                }
            }
            catch (OracleException ex)
            {
                if (ex.Number == 2292)
                {
                    ShowMessage("Cannot delete movie: Movie has associated showtimes.", false);
                }
                else
                {
                    ShowMessage($"Database error: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error deleting movie: {ex.Message}", false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMovies.PageIndex = e.NewPageIndex;
            BindMovieGrid();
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
            BindMovieGrid();
        }

        private void ClearForm()
        {
            hfMovieId.Value = string.Empty;
            txtMovieTitle.Text = string.Empty;
            txtMovieDuration.Text = string.Empty;
            ddlMovieGenre.SelectedIndex = 0;
            ddlMovieLanguage.SelectedIndex = 0;
            txtReleaseDate.Text = string.Empty;

            lblFormTitle.Text = "Add New Movie";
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
