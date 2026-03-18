<%@ Page Title="Ticket Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="KumariCinema.TicketDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title"> Ticket Management</h2>
        <p class="text-muted">Manage tickets, bookings, and cancellations for KumariCinemas</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- Ticket Cancellation Policy Check Button -->
        <div class="alert alert-warning mb-4">
            <strong> Ticket Policy:</strong> Tickets not paid within 1 hour before show start will be automatically cancelled.
            <asp:Button ID="btnCheckCancellations" runat="server" Text=" Check & Process Cancellations" 
                CssClass="btn btn-warning btn-sm ms-3" OnClick="btnCheckCancellations_Click" CausesValidation="false" />
        </div>

        <div class="row">
            <!-- Ticket Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add New Ticket"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfTicketId" runat="server" />

                    <!-- Booking Selection -->
                    <div class="mb-3">
                        <label class="form-label">Booking <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlBooking" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvBooking" runat="server" ControlToValidate="ddlBooking"
                            InitialValue="" ErrorMessage="Please select a booking" CssClass="validation-error" Display="Dynamic" ValidationGroup="TicketValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Ticket Number -->
                    <div class="mb-3">
                        <label class="form-label">Ticket Number <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTicketNumber" runat="server" CssClass="form-control" MaxLength="50" placeholder="e.g., TKT-2024-001"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTicketNumber" runat="server" ControlToValidate="txtTicketNumber"
                            ErrorMessage="Ticket number is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="TicketValidation">
                        </asp:RequiredFieldValidator>
                        <asp:Button ID="btnGenerateTicketNumber" runat="server" Text="Generate" 
                            CssClass="btn btn-outline-secondary btn-sm mt-1" OnClick="btnGenerateTicketNumber_Click" CausesValidation="false" />
                    </div>

                    <!-- Ticket Status -->
                    <div class="mb-3">
                        <label class="form-label">Ticket Status <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlTicketStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Booked" Text="Booked" />
                            <asp:ListItem Value="Paid" Text="Paid" />
                        </asp:DropDownList>
                    </div>

                    <!-- Pricing Selection -->
                    <div class="mb-3">
                        <label class="form-label">Pricing</label>
                        <asp:DropDownList ID="ddlPricing" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add Ticket" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="TicketValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Ticket" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="TicketValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>

                <!-- Cancellation Section -->
                <div class="form-section mt-4">
                    <h5> Cancel Ticket</h5>
                    <hr />
                    
                    <div class="mb-3">
                        <label class="form-label">Select Ticket to Cancel</label>
                        <asp:DropDownList ID="ddlTicketToCancel" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                    </div>
                    
                    <div class="mb-3">
                        <label class="form-label">Cancellation Reason</label>
                        <asp:TextBox ID="txtCancellationReason" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="255" placeholder="Enter reason for cancellation"></asp:TextBox>
                    </div>
                    
                    <asp:Button ID="btnCancelTicket" runat="server" Text="Process Cancellation" 
                        CssClass="btn btn-danger" OnClick="btnCancelTicket_Click" CausesValidation="false"
                        OnClientClick="return confirm('Are you sure you want to cancel this ticket?');" />
                </div>
            </div>

            <!-- Ticket Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4> Ticket List</h4>
                    <hr />

                    <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvTickets_PageIndexChanging"
                        OnSorting="gvTickets_Sorting"
                        OnRowCommand="gvTickets_RowCommand"
                        DataKeyNames="TICKET_ID"
                        EmptyDataText="No tickets found.">
                        <Columns>
                            <asp:BoundField DataField="TICKET_ID" HeaderText="ID" SortExpression="TICKET_ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="TICKET_NUMBER" HeaderText="Ticket #" SortExpression="TICKET_NUMBER" />
                            <asp:BoundField DataField="USER_NAME" HeaderText="User" SortExpression="USER_NAME" />
                            <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" SortExpression="MOVIE_TITLE" />
                            <asp:BoundField DataField="SHOW_DATE" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                            <asp:TemplateField HeaderText="Status" SortExpression="TICKET_STATUS" ItemStyle-Width="90px">
                                <ItemTemplate>
                                    <span class='badge <%# GetStatusBadgeClass(Eval("TICKET_STATUS")?.ToString()) %>'>
                                        <%# Eval("TICKET_STATUS") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="PRICE_AMOUNT" HeaderText="Price" DataFormatString="{0:C}" ItemStyle-Width="80px" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditTicket" 
                                        CommandArgument='<%# Eval("TICKET_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit Ticket">
                                         Edit
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteTicket" 
                                        CommandArgument='<%# Eval("TICKET_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete Ticket"
                                        OnClientClick="return confirm('Are you sure you want to delete this ticket?');">
                                         Delete
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />
                        <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" />
                    </asp:GridView>
                </div>

                <!-- Cancellation History -->
                <div class="form-section mt-4">
                    <h4> Cancellation History</h4>
                    <hr />

                    <asp:GridView ID="gvCancellations" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-sm table-striped"
                        AllowPaging="True" PageSize="5"
                        OnPageIndexChanging="gvCancellations_PageIndexChanging"
                        EmptyDataText="No cancellations found.">
                        <Columns>
                            <asp:BoundField DataField="CANCELLATION_ID" HeaderText="ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="TICKET_NUMBER" HeaderText="Ticket #" />
                            <asp:BoundField DataField="CANCELLATION_TIME" HeaderText="Cancelled At" DataFormatString="{0:g}" />
                            <asp:BoundField DataField="CANCELLATION_REASON" HeaderText="Reason" />
                            <asp:BoundField DataField="CANCELLATION_STATUS" HeaderText="Status" ItemStyle-Width="100px" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
