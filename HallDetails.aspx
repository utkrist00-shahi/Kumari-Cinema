<%@ Page Title="Hall Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HallDetails.aspx.cs" Inherits="KumariCinema.HallDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title">Hall Management</h2>
        <p class="text-muted">Manage cinema halls and their properties</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Hall Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add New Hall"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfHallId" runat="server" />

                    <!-- Theater Selection -->
                    <div class="mb-3">
                        <label class="form-label">Theater <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlTheater" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvTheater" runat="server" ControlToValidate="ddlTheater"
                            InitialValue="" ErrorMessage="Please select a theater" CssClass="validation-error" Display="Dynamic" ValidationGroup="HallValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Hall Name -->
                    <div class="mb-3">
                        <label class="form-label">Hall Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g., Screen 1, IMAX Hall"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvHallName" runat="server" ControlToValidate="txtHallName"
                            ErrorMessage="Hall name is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="HallValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Hall Capacity -->
                    <div class="mb-3">
                        <label class="form-label">Capacity <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtCapacity" runat="server" CssClass="form-control" TextMode="Number" placeholder="e.g., 150"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvCapacity" runat="server" ControlToValidate="txtCapacity"
                            ErrorMessage="Capacity is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="HallValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Seat Layout -->
                    <div class="mb-3">
                        <label class="form-label">Seat Layout</label>
                        <asp:TextBox ID="txtSeatLayout" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g., 10x15 Standard"></asp:TextBox>
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add Hall" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="HallValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Hall" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="HallValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Hall Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4>Hall List</h4>
                    <hr />

                    <asp:GridView ID="gvHalls" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvHalls_PageIndexChanging"
                        OnSorting="gvHalls_Sorting"
                        OnRowCommand="gvHalls_RowCommand"
                        DataKeyNames="HALL_ID"
                        EmptyDataText="No halls found. Add a new hall using the form.">
                        <Columns>
                            <asp:BoundField DataField="HALL_ID" HeaderText="ID" SortExpression="HALL_ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="HALL_NAME" HeaderText="Hall Name" SortExpression="HALL_NAME" />
                            <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theater" SortExpression="THEATRE_NAME" />
                            <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" SortExpression="HALL_CAPACITY" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="HALL_SEAT_LAYOUT" HeaderText="Layout" SortExpression="HALL_SEAT_LAYOUT" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditHall" 
                                        CommandArgument='<%# Eval("HALL_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit">Edit</asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteHall" 
                                        CommandArgument='<%# Eval("HALL_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete"
                                        OnClientClick="return confirm('Delete this hall?');">Delete</asp:LinkButton>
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
