<%@ Page Title="Book Show" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BookingDetails.aspx.cs" Inherits="KumariCinema.BookingDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title">Booking Management</h2>
        <p class="text-muted">Create and manage bookings for shows</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Booking Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Create New Booking"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfBookingId" runat="server" />

                    <!-- User Selection -->
                    <div class="mb-3">
                        <label class="form-label">Select User <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvUser" runat="server" ControlToValidate="ddlUser"
                            InitialValue="" ErrorMessage="Please select a user" CssClass="validation-error" Display="Dynamic" ValidationGroup="BookingValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Movie Selection -->
                    <div class="mb-3">
                        <label class="form-label">Select Movie</label>
                        <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlMovie_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>

                    <!-- Show Selection -->
                    <div class="mb-3">
                        <label class="form-label">Select Show <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlShow" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlShow_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvShow" runat="server" ControlToValidate="ddlShow"
                            InitialValue="" ErrorMessage="Please select a show" CssClass="validation-error" Display="Dynamic" ValidationGroup="BookingValidation">
                        </asp:RequiredFieldValidator>
                        <small class="text-muted d-block mt-1">Shows display available seats (e.g., [Seats: 10/150])</small>
                    </div>

                    <!-- Booking Status -->
                    <div class="mb-3">
                        <label class="form-label">Booking Status</label>
                        <asp:DropDownList ID="ddlBookingStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Pending" Text="Pending" />
                            <asp:ListItem Value="Confirmed" Text="Confirmed" Selected="True" />
                            <asp:ListItem Value="Cancelled" Text="Cancelled" />
                        </asp:DropDownList>
                    </div>

                    <!-- Number of Seats -->
                    <div class="mb-3">
                        <label class="form-label">Number of Seats</label>
                        <asp:TextBox ID="txtNumSeats" runat="server" CssClass="form-control" TextMode="Number" Text="1" />
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Create Booking" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="BookingValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Booking" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="BookingValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Clear" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>

                <!-- Quick Stats -->
                <div class="form-section mt-4">
                    <h5>Booking Stats</h5>
                    <hr />
                    <div class="row">
                        <div class="col-6">
                            <div class="dashboard-card text-center p-2">
                                <h6>Today's Bookings</h6>
                                <div class="stat-number" style="font-size: 1.5rem;">
                                    <asp:Label ID="lblTodayBookings" runat="server" Text="0"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-6">
                            <div class="dashboard-card text-center p-2">
                                <h6>Pending</h6>
                                <div class="stat-number" style="font-size: 1.5rem; color: #ffc107;">
                                    <asp:Label ID="lblPendingBookings" runat="server" Text="0"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Booking Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4>Booking List</h4>
                    <hr />

                    <asp:GridView ID="gvBookings" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvBookings_PageIndexChanging"
                        OnSorting="gvBookings_Sorting"
                        OnRowCommand="gvBookings_RowCommand"
                        DataKeyNames="BOOKING_ID"
                        EmptyDataText="No bookings found. Create a new booking using the form.">
                        <Columns>
                            <asp:BoundField DataField="BOOKING_ID" HeaderText="ID" SortExpression="BOOKING_ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="USER_NAME" HeaderText="User" SortExpression="USER_NAME" />
                            <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" SortExpression="MOVIE_TITLE" />
                            <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" SortExpression="HALL_NAME" />
                            <asp:BoundField DataField="SHOW_DATE" HeaderText="Show Date" SortExpression="SHOW_DATE" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" ItemStyle-Width="80px" />
                            <asp:TemplateField HeaderText="Status" SortExpression="BOOKING_STATUS" ItemStyle-Width="100px">
                                <ItemTemplate>
                                    <span class='badge <%# GetStatusBadgeClass(Eval("BOOKING_STATUS")?.ToString()) %>'>
                                        <%# Eval("BOOKING_STATUS") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="BOOKING_DATE" HeaderText="Booked On" SortExpression="BOOKING_DATE" DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-Width="140px" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditBooking" 
                                        CommandArgument='<%# Eval("BOOKING_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit">Edit</asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteBooking" 
                                        CommandArgument='<%# Eval("BOOKING_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete"
                                        OnClientClick="return confirm('Delete this booking?');">Delete</asp:LinkButton>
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
