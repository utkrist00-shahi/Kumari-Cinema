<%@ Page Title="User Ticket History" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="KumariCinema.UserTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title"> User Ticket History</h2>
        <p class="text-muted">View ticket purchase history for users (Last 6 Months)</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Filter Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4> Select User</h4>
                    <hr />

                    <div class="mb-3">
                        <label class="form-label">User</label>
                        <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlUser_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <!-- User Details Panel -->
                    <asp:Panel ID="pnlUserDetails" runat="server" Visible="false" CssClass="card mt-3">
                        <div class="card-header bg-dark text-white">
                            <h5 class="mb-0"> User Information</h5>
                        </div>
                        <div class="card-body">
                            <p><strong>Name:</strong> <asp:Label ID="lblUserName" runat="server"></asp:Label></p>
                            <p><strong>Address:</strong> <asp:Label ID="lblUserAddress" runat="server"></asp:Label></p>
                            <p><strong>Phone:</strong> <asp:Label ID="lblUserPhone" runat="server"></asp:Label></p>
                            <p><strong>Email:</strong> <asp:Label ID="lblUserEmail" runat="server"></asp:Label></p>
                        </div>
                    </asp:Panel>

                    <!-- Summary Stats -->
                    <asp:Panel ID="pnlStats" runat="server" Visible="false" CssClass="mt-3">
                        <div class="row">
                            <div class="col-6">
                                <div class="dashboard-card text-center p-3">
                                    <h6>Total Tickets</h6>
                                    <div class="stat-number" style="font-size: 1.5rem;">
                                        <asp:Label ID="lblTotalTickets" runat="server" Text="0"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-6">
                                <div class="dashboard-card text-center p-3">
                                    <h6>Paid Tickets</h6>
                                    <div class="stat-number" style="font-size: 1.5rem; color: #28a745;">
                                        <asp:Label ID="lblPaidTickets" runat="server" Text="0"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <!-- Ticket History Grid -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4> Tickets Purchased in Last 6 Months</h4>
                    <hr />

                    <asp:GridView ID="gvUserTickets" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvUserTickets_PageIndexChanging"
                        OnSorting="gvUserTickets_Sorting"
                        EmptyDataText="No tickets found for this user in the last 6 months.">
                        <Columns>
                            <asp:BoundField DataField="TICKET_ID" HeaderText="Ticket ID" SortExpression="TICKET_ID" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="TICKET_NUMBER" HeaderText="Ticket #" SortExpression="TICKET_NUMBER" />
                            <asp:TemplateField HeaderText="Status" SortExpression="TICKET_STATUS" ItemStyle-Width="100px">
                                <ItemTemplate>
                                    <span class='badge <%# GetStatusBadgeClass(Eval("TICKET_STATUS")?.ToString()) %>'>
                                        <%# Eval("TICKET_STATUS") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="BOOKING_DATE" HeaderText="Booking Date" SortExpression="BOOKING_DATE" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="110px" />
                            <asp:BoundField DataField="SHOW_DATE" HeaderText="Show Date" SortExpression="SHOW_DATE" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="110px" />
                            <asp:BoundField DataField="SHOW_TIME" HeaderText="Show Time" SortExpression="SHOW_TIME" ItemStyle-Width="90px" />
                            <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" SortExpression="MOVIE_TITLE" />
                        </Columns>
                        <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />
                        <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
