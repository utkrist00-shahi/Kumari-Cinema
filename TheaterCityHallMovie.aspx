<%@ Page Title="Theater Movies" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallMovie.aspx.cs" Inherits="KumariCinema.TheaterCityHallMovie" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title"> Theater Movies</h2>
        <p class="text-muted">View movies showing at specific halls and theaters</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Filter Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4> Select Hall</h4>
                    <hr />

                    <div class="mb-3">
                        <label class="form-label">Hall</label>
                        <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlHall_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <!-- Hall/Theater Details Panel -->
                    <asp:Panel ID="pnlHallDetails" runat="server" Visible="false" CssClass="card mt-3">
                        <div class="card-header bg-dark text-white">
                            <h5 class="mb-0"> Hall & Theater Information</h5>
                        </div>
                        <div class="card-body">
                            <div class="mb-2">
                                <strong> Hall Name:</strong><br />
                                <asp:Label ID="lblHallName" runat="server" CssClass="text-primary fw-bold"></asp:Label>
                            </div>
                            <div class="mb-2">
                                <strong> Theater:</strong><br />
                                <asp:Label ID="lblTheaterName" runat="server"></asp:Label>
                            </div>
                            <div class="mb-2">
                                <strong> City:</strong><br />
                                <asp:Label ID="lblTheaterCity" runat="server"></asp:Label>
                            </div>
                            <div class="mb-2">
                                <strong> Capacity:</strong><br />
                                <asp:Label ID="lblHallCapacity" runat="server"></asp:Label> seats
                            </div>
                            <div class="mb-2">
                                <strong> Seat Layout:</strong><br />
                                <asp:Label ID="lblSeatLayout" runat="server"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>

                    <!-- Stats Panel -->
                    <asp:Panel ID="pnlStats" runat="server" Visible="false" CssClass="mt-3">
                        <div class="dashboard-card text-center p-3">
                            <h6> Total Shows</h6>
                            <div class="stat-number" style="font-size: 2rem;">
                                <asp:Label ID="lblTotalShows" runat="server" Text="0"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <!-- Movies Grid -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4> Movies Showing at This Hall</h4>
                    <hr />

                    <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvMovies_PageIndexChanging"
                        OnSorting="gvMovies_Sorting"
                        EmptyDataText="No movies scheduled for this hall.">
                        <Columns>
                            <asp:BoundField DataField="SHOW_ID" HeaderText="Show ID" SortExpression="SHOW_ID" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" SortExpression="MOVIE_TITLE" />
                            <asp:TemplateField HeaderText="Genre" SortExpression="MOVIE_GENRE" ItemStyle-Width="100px">
                                <ItemTemplate>
                                    <span class="badge bg-info"><%# Eval("MOVIE_GENRE") ?? "N/A" %></span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" SortExpression="SHOW_DATE" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="110px" />
                            <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" SortExpression="SHOW_TIME" ItemStyle-Width="100px" />
                            <asp:TemplateField HeaderText="Day" ItemStyle-Width="90px">
                                <ItemTemplate>
                                    <%# GetDayOfWeek(Eval("SHOW_DATE")) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />
                        <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" />
                    </asp:GridView>
                </div>

                <!-- Genre Summary -->
                <asp:Panel ID="pnlGenreSummary" runat="server" Visible="false">
                    <div class="form-section mt-4">
                        <h4> Genre Distribution</h4>
                        <hr />
                        <asp:Repeater ID="rptGenres" runat="server">
                            <ItemTemplate>
                                <span class="badge bg-secondary me-2 mb-2" style="font-size: 0.9rem;">
                                    <%# Eval("MOVIE_GENRE") %>: <%# Eval("GENRE_COUNT") %>
                                </span>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
