<%@ Page Title="Theater Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterDetails.aspx.cs" Inherits="KumariCinema.TheaterDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title">Theater Management</h2>
        <p class="text-muted">Manage cinema theaters and their locations</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Theater Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add New Theater"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfTheaterId" runat="server" />

                    <!-- Theater Name -->
                    <div class="mb-3">
                        <label class="form-label">Theater Name <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtTheaterName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter theater name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvTheaterName" runat="server" ControlToValidate="txtTheaterName"
                            ErrorMessage="Theater name is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="TheaterValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- City -->
                    <div class="mb-3">
                        <label class="form-label">City</label>
                        <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter city"></asp:TextBox>
                    </div>

                    <!-- Address -->
                    <div class="mb-3">
                        <label class="form-label">Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="255" TextMode="MultiLine" Rows="3" placeholder="Enter address"></asp:TextBox>
                    </div>

                    <!-- Contact Number -->
                    <div class="mb-3">
                        <label class="form-label">Contact Number</label>
                        <asp:TextBox ID="txtContactNumber" runat="server" CssClass="form-control" MaxLength="15" placeholder="Enter phone number"></asp:TextBox>
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add Theater" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="TheaterValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Theater" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="TheaterValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Theater Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4>Theater List</h4>
                    <hr />

                    <asp:GridView ID="gvTheaters" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvTheaters_PageIndexChanging"
                        OnSorting="gvTheaters_Sorting"
                        OnRowCommand="gvTheaters_RowCommand"
                        DataKeyNames="THEATRE_ID"
                        EmptyDataText="No theaters found. Add a new theater using the form.">
                        <Columns>
                            <asp:BoundField DataField="THEATRE_ID" HeaderText="ID" SortExpression="THEATRE_ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="THEATRE_NAME" HeaderText="Name" SortExpression="THEATRE_NAME" />
                            <asp:BoundField DataField="THEATRE_CITY" HeaderText="City" SortExpression="THEATRE_CITY" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="THEATRE_ADDRESS" HeaderText="Address" SortExpression="THEATRE_ADDRESS" />
                            <asp:BoundField DataField="THEATRE_CONTACT_NUMBER" HeaderText="Contact" ItemStyle-Width="120px" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditTheater" 
                                        CommandArgument='<%# Eval("THEATRE_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit">Edit</asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteTheater" 
                                        CommandArgument='<%# Eval("THEATRE_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete"
                                        OnClientClick="return confirm('Delete this theater?');">Delete</asp:LinkButton>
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
