<%@ Page Title="Occupancy Report" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieTheaterCityHallOccupancyPerformer.aspx.cs" Inherits="KumariCinema.MovieTheaterCityHallOccupancyPerformer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title"> Movie Occupancy Report</h2>
        <p class="text-muted">View top performing halls by occupancy percentage for each movie</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Filter Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4> Select Movie</h4>
                    <hr />

                    <div class="mb-3">
                        <label class="form-label">Movie</label>
                        <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlMovie_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <!-- Movie Details Panel -->
                    <asp:Panel ID="pnlMovieDetails" runat="server" Visible="false" CssClass="card mt-3">
                        <div class="card-header bg-dark text-white">
                            <h5 class="mb-0"> Movie Information</h5>
                        </div>
                        <div class="card-body">
                            <p><strong>Title:</strong> <asp:Label ID="lblMovieTitle" runat="server" CssClass="fw-bold text-primary"></asp:Label></p>
                            <p><strong>Duration:</strong> <asp:Label ID="lblMovieDuration" runat="server"></asp:Label> minutes</p>
                            <p><strong>Genre:</strong> <asp:Label ID="lblMovieGenre" runat="server"></asp:Label></p>
                            <p><strong>Language:</strong> <asp:Label ID="lblMovieLanguage" runat="server"></asp:Label></p>
                            <p><strong>Release Date:</strong> <asp:Label ID="lblReleaseDate" runat="server"></asp:Label></p>
                        </div>
                    </asp:Panel>

                    <!-- Stats Panel -->
                    <asp:Panel ID="pnlStats" runat="server" Visible="false" CssClass="mt-3">
                        <div class="row">
                            <div class="col-6">
                                <div class="dashboard-card text-center p-3">
                                    <h6>Total Shows</h6>
                                    <div class="stat-number" style="font-size: 1.5rem;">
                                        <asp:Label ID="lblTotalShows" runat="server" Text="0"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-6">
                                <div class="dashboard-card text-center p-3">
                                    <h6>Avg Occupancy</h6>
                                    <div class="stat-number" style="font-size: 1.5rem; color: #28a745;">
                                        <asp:Label ID="lblAvgOccupancy" runat="server" Text="0"></asp:Label>%
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <!-- Top Performing Halls Grid -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4> Top 3 Performing Halls (by Occupancy)</h4>
                    <p class="text-muted small">Calculated as: (Count of Paid Tickets / Hall Capacity) x 100</p>
                    <hr />

                    <asp:GridView ID="gvOccupancy" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        EmptyDataText="No occupancy data available for this movie.">
                        <Columns>
                            <asp:TemplateField HeaderText="Rank" ItemStyle-Width="60px">
                                <ItemTemplate>
                                    <span class="badge <%# GetRankBadgeClass(Container.DataItemIndex) %>" style="font-size: 1rem;">
                                        <%# GetRankEmoji(Container.DataItemIndex) %> #<%# Container.DataItemIndex + 1 %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="HALL_ID" HeaderText="Hall ID" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="HALL_NAME" HeaderText="Hall Name" />
                            <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theater" />
                            <asp:BoundField DataField="THEATRE_CITY" HeaderText="City" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" ItemStyle-Width="90px" />
                            <asp:TemplateField HeaderText="Occupancy %" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <div class="d-flex align-items-center">
                                        <div class="progress flex-grow-1 me-2" style="height: 20px;">
                                            <div class="progress-bar <%# GetOccupancyBarClass(Eval("OCCUPANCY_PERCENTAGE")) %>" 
                                                 role="progressbar" 
                                                 style='width: <%# Math.Min(Convert.ToDouble(Eval("OCCUPANCY_PERCENTAGE")), 100) %>%'
                                                 aria-valuenow='<%# Eval("OCCUPANCY_PERCENTAGE") %>' 
                                                 aria-valuemin="0" 
                                                 aria-valuemax="100">
                                            </div>
                                        </div>
                                        <strong><%# Eval("OCCUPANCY_PERCENTAGE", "{0:F2}") %>%</strong>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <!-- All Halls Occupancy Chart -->
                <asp:Panel ID="pnlAllHalls" runat="server" Visible="false">
                    <div class="form-section mt-4">
                        <h4> All Halls Occupancy Overview</h4>
                        <hr />
                        
                        <asp:GridView ID="gvAllOccupancy" runat="server" AutoGenerateColumns="False" 
                            CssClass="table table-sm table-striped"
                            AllowPaging="True" PageSize="10"
                            OnPageIndexChanging="gvAllOccupancy_PageIndexChanging"
                            EmptyDataText="No data available.">
                            <Columns>
                                <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" />
                                <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theater" />
                                <asp:BoundField DataField="THEATRE_CITY" HeaderText="City" />
                                <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="PAID_TICKETS" HeaderText="Paid Tickets" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="OCCUPANCY_PERCENTAGE" HeaderText="Occupancy %" DataFormatString="{0:F2}%" ItemStyle-Width="100px" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
