<%@ Page Title="User Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserDetails.aspx.cs" Inherits="KumariCinema.UserDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title">User Management</h2>
        <p class="text-muted">Manage user accounts for KumariCinemas ticketing system</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- User Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add New User"></asp:Label></h4>
                    <hr />

                    <!-- Hidden field for User ID (used during updates) -->
                    <asp:HiddenField ID="hfUserId" runat="server" />

                    <!-- User Name -->
                    <div class="mb-3">
                        <label for="txtUserName" class="form-label">User Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter full name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUserName" runat="server" ControlToValidate="txtUserName"
                            ErrorMessage="User name is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="UserValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- User Address -->
                    <div class="mb-3">
                        <label for="txtUserAddress" class="form-label">Address</label>
                        <asp:TextBox ID="txtUserAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="255" placeholder="Enter address"></asp:TextBox>
                    </div>

                    <!-- User Phone -->
                    <div class="mb-3">
                        <label for="txtUserPhone" class="form-label">Phone Number</label>
                        <asp:TextBox ID="txtUserPhone" runat="server" CssClass="form-control" MaxLength="15" placeholder="e.g., +1-234-567-8900"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revUserPhone" runat="server" ControlToValidate="txtUserPhone"
                            ValidationExpression="^[\+]?[(]?[0-9]{1,4}[)]?[-\s\./0-9]*$"
                            ErrorMessage="Invalid phone number format" CssClass="validation-error" Display="Dynamic" ValidationGroup="UserValidation">
                        </asp:RegularExpressionValidator>
                    </div>

                    <!-- User Email -->
                    <div class="mb-3">
                        <label for="txtUserEmail" class="form-label">Email <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtUserEmail" runat="server" CssClass="form-control" MaxLength="100" placeholder="user@example.com"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUserEmail" runat="server" ControlToValidate="txtUserEmail"
                            ErrorMessage="Email is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="UserValidation">
                        </asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revUserEmail" runat="server" ControlToValidate="txtUserEmail"
                            ValidationExpression="^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
                            ErrorMessage="Invalid email format" CssClass="validation-error" Display="Dynamic" ValidationGroup="UserValidation">
                        </asp:RegularExpressionValidator>
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add User" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="UserValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update User" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="UserValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- User Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4>User List</h4>
                    <hr />

                    <!-- Users GridView with sorting and paging -->
                    <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvUsers_PageIndexChanging"
                        OnSorting="gvUsers_Sorting"
                        OnRowCommand="gvUsers_RowCommand"
                        DataKeyNames="USER_ID"
                        EmptyDataText="No users found. Add a new user using the form.">
                        <Columns>
                            <asp:BoundField DataField="USER_ID" HeaderText="ID" SortExpression="USER_ID" ItemStyle-Width="60px" />
                            <asp:BoundField DataField="USER_NAME" HeaderText="Name" SortExpression="USER_NAME" />
                            <asp:BoundField DataField="USER_ADDRESS" HeaderText="Address" SortExpression="USER_ADDRESS" />
                            <asp:BoundField DataField="USER_PHONE" HeaderText="Phone" SortExpression="USER_PHONE" ItemStyle-Width="120px" />
                            <asp:BoundField DataField="USER_EMAIL" HeaderText="Email" SortExpression="USER_EMAIL" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditUser" 
                                        CommandArgument='<%# Eval("USER_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit User">
                                         Edit
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteUser" 
                                        CommandArgument='<%# Eval("USER_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete User"
                                        OnClientClick="return confirm('Are you sure you want to delete this user?');">
                                         Delete
                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />
                        <PagerSettings Mode="NumericFirstLast" PageButtonCount="5" FirstPageText="First" LastPageText="Last" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
