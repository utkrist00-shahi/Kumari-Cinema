<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="KumariCinema.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <div class="row mb-4">
            <div class="col-12 text-center">
                <h1 class="page-title">KumariCinemas Dashboard</h1>
                <p class="lead text-muted">Welcome to the Movie Ticketing System Administration Panel</p>
            </div>
        </div>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- Statistics Cards Row -->
        <div class="row mb-4">
            <div class="col-md-3">
                <div class="dashboard-card text-center">
                    <h3>Movies</h3>
                    <div class="stat-number"><asp:Label ID="lblMovieCount" runat="server" Text="0"></asp:Label></div>
                    <small>Total Movies</small>
                </div>
            </div>
            <div class="col-md-3">
                <div class="dashboard-card text-center">
                    <h3>Tickets</h3>
                    <div class="stat-number"><asp:Label ID="lblTicketCount" runat="server" Text="0"></asp:Label></div>
                    <small>Tickets Sold</small>
                </div>
            </div>
            <div class="col-md-3">
                <div class="dashboard-card text-center">
                    <h3>Users</h3>
                    <div class="stat-number"><asp:Label ID="lblUserCount" runat="server" Text="0"></asp:Label></div>
                    <small>Registered Users</small>
                </div>
            </div>
            <div class="col-md-3">
                <div class="dashboard-card text-center">
                    <h3>Theaters</h3>
                    <div class="stat-number"><asp:Label ID="lblTheaterCount" runat="server" Text="0"></asp:Label></div>
                    <small>Active Theaters</small>
                </div>
            </div>
        </div>

        <!-- Charts Row -->
        <div class="row">
            <!-- Tickets per Movie Bar Chart -->
            <div class="col-md-6 mb-4">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0">Tickets Sold per Movie</h5>
                    </div>
                    <div class="card-body">
                        <asp:Chart ID="ChartTicketsPerMovie" runat="server" Width="550px" Height="300px">
                            <Series>
                                <asp:Series Name="TicketsSold" ChartType="Bar" Color="#e50914" 
                                    IsValueShownAsLabel="true" Font="Segoe UI, 9pt">
                                </asp:Series>
                            </Series>
                            <ChartAreas>
                                <asp:ChartArea Name="ChartArea1">
                                    <AxisX Title="Movie" TitleFont="Segoe UI, 10pt, style=Bold">
                                        <MajorGrid Enabled="false" />
                                    </AxisX>
                                    <AxisY Title="Tickets Sold" TitleFont="Segoe UI, 10pt, style=Bold">
                                        <MajorGrid LineColor="LightGray" />
                                    </AxisY>
                                </asp:ChartArea>
                            </ChartAreas>
                            <Legends>
                                <asp:Legend Name="Legend1" Docking="Bottom" />
                            </Legends>
                        </asp:Chart>
                    </div>
                </div>
            </div>

            <!-- Hall Occupancy Pie Chart -->
            <div class="col-md-6 mb-4">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0">Hall Occupancy Rates</h5>
                    </div>
                    <div class="card-body">
                        <asp:Chart ID="ChartOccupancy" runat="server" Width="550px" Height="300px">
                            <Series>
                                <asp:Series Name="Occupancy" ChartType="Pie" 
                                    IsValueShownAsLabel="true" Label="#PERCENT{P0}" LegendText="#VALX">
                                </asp:Series>
                            </Series>
                            <ChartAreas>
                                <asp:ChartArea Name="ChartArea1">
                                </asp:ChartArea>
                            </ChartAreas>
                            <Legends>
                                <asp:Legend Name="Legend1" Docking="Right" />
                            </Legends>
                        </asp:Chart>
                    </div>
                </div>
            </div>
        </div>

        <!-- Ticket Sales Over Time Line Chart -->
        <div class="row">
            <div class="col-12 mb-4">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0">Ticket Sales Over Time (Last 30 Days)</h5>
                    </div>
                    <div class="card-body">
                        <asp:Chart ID="ChartSalesOverTime" runat="server" Width="1100px" Height="300px">
                            <Series>
                                <asp:Series Name="Sales" ChartType="Line" Color="#f5c518" 
                                    BorderWidth="3" MarkerStyle="Circle" MarkerSize="8">
                                </asp:Series>
                            </Series>
                            <ChartAreas>
                                <asp:ChartArea Name="ChartArea1">
                                    <AxisX Title="Date" TitleFont="Segoe UI, 10pt, style=Bold" 
                                           LabelStyle-Format="MM/dd" LabelStyle-Angle="-45">
                                        <MajorGrid LineColor="LightGray" />
                                    </AxisX>
                                    <AxisY Title="Tickets Sold" TitleFont="Segoe UI, 10pt, style=Bold">
                                        <MajorGrid LineColor="LightGray" />
                                    </AxisY>
                                </asp:ChartArea>
                            </ChartAreas>
                        </asp:Chart>
                    </div>
                </div>
            </div>
        </div>

        <!-- Quick Access Links -->
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h5 class="mb-0">Quick Access</h5>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-4 mb-3">
                                <h6>Basic Management</h6>
                                <ul class="list-unstyled">
                                    <li><a href="UserDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">User Management</a></li>
                                    <li><a href="MovieDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Movie Management</a></li>
                                    <li><a href="TheaterDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Theater Management</a></li>
                                    <li><a href="HallDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Hall Management</a></li>
                                    <li><a href="ShowtimesDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Showtimes</a></li>
                                    <li><a href="PaymentDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Payment & Pricing</a></li>
                                    <li><a href="SeatManagement.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Seat Management</a></li>
                                    <li><a href="BookingDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Booking Management</a></li>
                                    <li><a href="TicketDetails.aspx" class="btn btn-outline-primary btn-sm mb-2 w-100">Tickets</a></li>
                                </ul>
                            </div>
                            <div class="col-md-4 mb-3">
                                <h6>Reports &amp; Analytics</h6>
                                <ul class="list-unstyled">
                                    <li><a href="UserTicket.aspx" class="btn btn-outline-success btn-sm mb-2 w-100">User Ticket History</a></li>
                                    <li><a href="TheaterCityHallMovie.aspx" class="btn btn-outline-success btn-sm mb-2 w-100">Theater Movies</a></li>
                                    <li><a href="MovieTheaterCityHallOccupancyPerformer.aspx" class="btn btn-outline-success btn-sm mb-2 w-100">Occupancy Report</a></li>
                                </ul>
                            </div>
                            <div class="col-md-4 mb-3">
                                <h6>System Info</h6>
                                <div class="alert alert-info">
                                    <strong>Database:</strong> Oracle XE<br />
                                    <strong>Port:</strong> 1521<br />
                                    <strong>Service:</strong> XEPDB1
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
