<%@ Page Title="Movie Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieDetails.aspx.cs" Inherits="KumariCinema.MovieDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title"> Movie Management</h2>
        <p class="text-muted">Manage movie catalog for KumariCinemas</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Movie Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add New Movie"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfMovieId" runat="server" />

                    <!-- Movie Title -->
                    <div class="mb-3">
                        <label for="txtMovieTitle" class="form-label">Movie Title <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtMovieTitle" runat="server" CssClass="form-control" MaxLength="150" placeholder="Enter movie title"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvMovieTitle" runat="server" ControlToValidate="txtMovieTitle"
                            ErrorMessage="Movie title is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="MovieValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Movie Duration -->
                    <div class="mb-3">
                        <label for="txtMovieDuration" class="form-label">Duration (minutes) <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtMovieDuration" runat="server" CssClass="form-control" TextMode="Number" placeholder="e.g., 120"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvMovieDuration" runat="server" ControlToValidate="txtMovieDuration"
                            ErrorMessage="Duration is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="MovieValidation">
                        </asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="rvMovieDuration" runat="server" ControlToValidate="txtMovieDuration"
                            MinimumValue="1" MaximumValue="600" Type="Integer"
                            ErrorMessage="Duration must be between 1 and 600 minutes" CssClass="validation-error" Display="Dynamic" ValidationGroup="MovieValidation">
                        </asp:RangeValidator>
                    </div>

                    <!-- Movie Genre -->
                    <div class="mb-3">
                        <label for="ddlMovieGenre" class="form-label">Genre</label>
                        <asp:DropDownList ID="ddlMovieGenre" runat="server" CssClass="form-select">
                            <asp:ListItem Value="" Text="-- Select Genre --" />
                            <asp:ListItem Value="Action" Text="Action" />
                            <asp:ListItem Value="Comedy" Text="Comedy" />
                            <asp:ListItem Value="Drama" Text="Drama" />
                            <asp:ListItem Value="Horror" Text="Horror" />
                            <asp:ListItem Value="Romance" Text="Romance" />
                            <asp:ListItem Value="Sci-Fi" Text="Sci-Fi" />
                            <asp:ListItem Value="Thriller" Text="Thriller" />
                            <asp:ListItem Value="Animation" Text="Animation" />
                            <asp:ListItem Value="Documentary" Text="Documentary" />
                            <asp:ListItem Value="Fantasy" Text="Fantasy" />
                        </asp:DropDownList>
                    </div>

                    <!-- Movie Language -->
                    <div class="mb-3">
                        <label for="ddlMovieLanguage" class="form-label">Language</label>
                        <asp:DropDownList ID="ddlMovieLanguage" runat="server" CssClass="form-select">
                            <asp:ListItem Value="" Text="-- Select Language --" />
                            <asp:ListItem Value="English" Text="English" />
                            <asp:ListItem Value="Hindi" Text="Hindi" />
                            <asp:ListItem Value="Nepali" Text="Nepali" />
                            <asp:ListItem Value="Spanish" Text="Spanish" />
                            <asp:ListItem Value="French" Text="French" />
                            <asp:ListItem Value="Korean" Text="Korean" />
                            <asp:ListItem Value="Japanese" Text="Japanese" />
                            <asp:ListItem Value="Chinese" Text="Chinese" />
                        </asp:DropDownList>
                    </div>

                    <!-- Movie Release Date -->
                    <div class="mb-3">
                        <label for="txtReleaseDate" class="form-label">Release Date</label>
                        <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add Movie" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="MovieValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Movie" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="MovieValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Movie Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4> Movie List</h4>
                    <hr />

                    <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvMovies_PageIndexChanging"
                        OnSorting="gvMovies_Sorting"
                        OnRowCommand="gvMovies_RowCommand"
                        DataKeyNames="MOVIE_ID"
                        EmptyDataText="No movies found. Add a new movie using the form.">
                        <Columns>
                            <asp:BoundField DataField="MOVIE_ID" HeaderText="ID" SortExpression="MOVIE_ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Title" SortExpression="MOVIE_TITLE" />
                            <asp:BoundField DataField="MOVIE_DURATION" HeaderText="Duration (min)" SortExpression="MOVIE_DURATION" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="MOVIE_GENRE" HeaderText="Genre" SortExpression="MOVIE_GENRE" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="MOVIE_LANGUAGE" HeaderText="Language" SortExpression="MOVIE_LANGUAGE" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="MOVIE_RELEASE_DATE" HeaderText="Release Date" SortExpression="MOVIE_RELEASE_DATE" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="110px" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditMovie" 
                                        CommandArgument='<%# Eval("MOVIE_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit Movie">
                                         Edit
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteMovie" 
                                        CommandArgument='<%# Eval("MOVIE_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete Movie"
                                        OnClientClick="return confirm('Are you sure you want to delete this movie?');">
                                         Delete
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />
                        <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
