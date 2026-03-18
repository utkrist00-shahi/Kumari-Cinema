<%@ Page Title="Seat Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SeatManagement.aspx.cs" Inherits="KumariCinema.SeatManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title">Seat Management</h2>
        <p class="text-muted">Manage and track seat availability for bookings</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Seat Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add Seat"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfSeatId" runat="server" />

                    <!-- Booking Selection -->
                    <div class="mb-3">
                        <label class="form-label">Select Booking <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlBooking" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvBooking" runat="server" ControlToValidate="ddlBooking"
                            InitialValue="" ErrorMessage="Please select a booking" CssClass="validation-error" Display="Dynamic" ValidationGroup="SeatValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Seat Row -->
                    <div class="mb-3">
                        <label class="form-label">Seat Row <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtSeatRow" runat="server" CssClass="form-control" TextMode="Number" min="1" />
                        <asp:RequiredFieldValidator ID="rfvSeatRow" runat="server" ControlToValidate="txtSeatRow"
                            ErrorMessage="Please enter seat row" CssClass="validation-error" Display="Dynamic" ValidationGroup="SeatValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Seat Number -->
                    <div class="mb-3">
                        <label class="form-label">Seat Number <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtSeatNumber" runat="server" CssClass="form-control" TextMode="Number" min="1" />
                        <asp:RequiredFieldValidator ID="rfvSeatNumber" runat="server" ControlToValidate="txtSeatNumber"
                            ErrorMessage="Please enter seat number" CssClass="validation-error" Display="Dynamic" ValidationGroup="SeatValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Seat Availability -->
                    <div class="mb-3">
                        <label class="form-label">Seat Status</label>
                        <div class="form-check">
                            <asp:CheckBox ID="chkSeatAvailable" runat="server" CssClass="form-check-input" Checked="true" />
                            <label class="form-check-label">
                                Mark as Available
                            </label>
                        </div>
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add Seat" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="SeatValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Seat" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="SeatValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Clear" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>

                <!-- Seat Stats -->
                <div class="form-section mt-4">
                    <h5>Seat Statistics</h5>
                    <hr />
                    <div class="row">
                        <div class="col-6">
                            <div class="dashboard-card text-center p-2">
                                <h6>Total Seats</h6>
                                <div class="stat-number" style="font-size: 1.5rem;">
                                    <asp:Label ID="lblTotalSeats" runat="server" Text="0"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-6">
                            <div class="dashboard-card text-center p-2">
                                <h6>Available</h6>
                                <div class="stat-number" style="font-size: 1.5rem; color: #28a745;">
                                    <asp:Label ID="lblAvailableSeats" runat="server" Text="0"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row mt-2">
                        <div class="col-6">
                            <div class="dashboard-card text-center p-2">
                                <h6>Booked</h6>
                                <div class="stat-number" style="font-size: 1.5rem; color: #e50914;">
                                    <asp:Label ID="lblBookedSeats" runat="server" Text="0"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="col-6">
                            <div class="dashboard-card text-center p-2">
                                <h6>Availability %</h6>
                                <div class="stat-number" style="font-size: 1.5rem; color: #ffc107;">
                                    <asp:Label ID="lblAvailabilityPercent" runat="server" Text="0%"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Seat Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4>Seat Details</h4>
                    <hr />

                    <asp:GridView ID="gvSeats" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="15" AllowSorting="True"
                        OnPageIndexChanging="gvSeats_PageIndexChanging"
                        OnSorting="gvSeats_Sorting"
                        OnRowCommand="gvSeats_RowCommand"
                        DataKeyNames="SEAT_ID"
                        EmptyDataText="No seats found.">
                        <Columns>
                            <asp:BoundField DataField="SEAT_ID" HeaderText="Seat ID" SortExpression="SEAT_ID" ItemStyle-Width="70px" />
                            <asp:BoundField DataField="BOOKING_ID" HeaderText="Booking ID" SortExpression="BOOKING_ID" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="USER_NAME" HeaderText="User" SortExpression="USER_NAME" />
                            <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" SortExpression="MOVIE_TITLE" />
                            <asp:BoundField DataField="SEAT_ROW" HeaderText="Row" SortExpression="SEAT_ROW" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="SEAT_NUMBER" HeaderText="Number" SortExpression="SEAT_NUMBER" ItemStyle-Width="60px" />
                            <asp:TemplateField HeaderText="Status" SortExpression="SEAT_IS_AVAILABLE" ItemStyle-Width="100px">
                                <ItemTemplate>
                                    <%# GetSeatStatusBadge(Eval("SEAT_IS_AVAILABLE")?.ToString()) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="130px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditSeat" 
                                        CommandArgument='<%# Eval("SEAT_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit">Edit</asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteSeat" 
                                        CommandArgument='<%# Eval("SEAT_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete"
                                        OnClientClick="return confirm('Delete this seat?');">Delete</asp:LinkButton>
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
