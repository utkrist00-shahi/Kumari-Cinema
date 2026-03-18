<%@ Page Title="Theater & Hall Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHallDetails.aspx.cs" Inherits="KumariCinema.TheaterCityHallDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title"> Theater & Hall Management</h2>
        <p class="text-muted">Manage theaters and their halls for KumariCinemas</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <!-- Tab Navigation -->
        <ul class="nav nav-tabs mb-4" id="managementTabs" role="tablist">
            <li class="nav-item" role="presentation">
                <button class="nav-link active" id="theater-tab" data-bs-toggle="tab" data-bs-target="#theaterSection" 
                    type="button" role="tab" aria-controls="theaterSection" aria-selected="true">
                     Theater Management
                </button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" id="hall-tab" data-bs-toggle="tab" data-bs-target="#hallSection" 
                    type="button" role="tab" aria-controls="hallSection" aria-selected="false">
                     Hall Management
                </button>
            </li>
        </ul>

        <div class="tab-content" id="managementTabsContent">
            <!-- Theater Section -->
            <div class="tab-pane fade show active" id="theaterSection" role="tabpanel" aria-labelledby="theater-tab">
                <div class="row">
                    <!-- Theater Form -->
                    <div class="col-md-4">
                        <div class="form-section">
                            <h4><asp:Label ID="lblTheaterFormTitle" runat="server" Text="Add New Theater"></asp:Label></h4>
                            <hr />

                            <asp:HiddenField ID="hfTheaterId" runat="server" />

                            <div class="mb-3">
                                <label class="form-label">Theater Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtTheaterName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter theater name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvTheaterName" runat="server" ControlToValidate="txtTheaterName"
                                    ErrorMessage="Theater name is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="TheaterValidation">
                                </asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">City</label>
                                <asp:TextBox ID="txtTheaterCity" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter city"></asp:TextBox>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Address</label>
                                <asp:TextBox ID="txtTheaterAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="255" placeholder="Enter address"></asp:TextBox>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Contact Number</label>
                                <asp:TextBox ID="txtTheaterContact" runat="server" CssClass="form-control" MaxLength="15" placeholder="e.g., +1-234-567-8900"></asp:TextBox>
                            </div>

                            <div class="d-flex gap-2">
                                <asp:Button ID="btnInsertTheater" runat="server" Text="Add Theater" CssClass="btn btn-primary" 
                                    OnClick="btnInsertTheater_Click" ValidationGroup="TheaterValidation" />
                                <asp:Button ID="btnUpdateTheater" runat="server" Text="Update Theater" CssClass="btn btn-success" 
                                    OnClick="btnUpdateTheater_Click" ValidationGroup="TheaterValidation" Visible="false" />
                                <asp:Button ID="btnCancelTheater" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                                    OnClick="btnCancelTheater_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>

                    <!-- Theater Grid -->
                    <div class="col-md-8">
                        <div class="form-section">
                            <h4> Theater List</h4>
                            <hr />

                            <asp:GridView ID="gvTheaters" runat="server" AutoGenerateColumns="False" 
                                CssClass="table table-striped table-hover gridview-style"
                                AllowPaging="True" PageSize="10" AllowSorting="True"
                                OnPageIndexChanging="gvTheaters_PageIndexChanging"
                                OnSorting="gvTheaters_Sorting"
                                OnRowCommand="gvTheaters_RowCommand"
                                DataKeyNames="THEATRE_ID"
                                EmptyDataText="No theaters found.">
                                <Columns>
                                    <asp:BoundField DataField="THEATRE_ID" HeaderText="ID" SortExpression="THEATRE_ID" ItemStyle-Width="50px" />
                                    <asp:BoundField DataField="THEATRE_NAME" HeaderText="Name" SortExpression="THEATRE_NAME" />
                                    <asp:BoundField DataField="THEATRE_CITY" HeaderText="City" SortExpression="THEATRE_CITY" />
                                    <asp:BoundField DataField="THEATRE_ADDRESS" HeaderText="Address" SortExpression="THEATRE_ADDRESS" />
                                    <asp:BoundField DataField="THEATRE_CONTACT_NUMBER" HeaderText="Contact" SortExpression="THEATRE_CONTACT_NUMBER" ItemStyle-Width="120px" />
                                    <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEditTheater" runat="server" CommandName="EditTheater" 
                                                CommandArgument='<%# Eval("THEATRE_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                                CausesValidation="false"> Edit</asp:LinkButton>
                                            <asp:LinkButton ID="btnDeleteTheater" runat="server" CommandName="DeleteTheater" 
                                                CommandArgument='<%# Eval("THEATRE_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                                CausesValidation="false" OnClientClick="return confirm('Delete this theater?');"> Delete</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Hall Section -->
            <div class="tab-pane fade" id="hallSection" role="tabpanel" aria-labelledby="hall-tab">
                <div class="row">
                    <!-- Hall Form -->
                    <div class="col-md-4">
                        <div class="form-section">
                            <h4><asp:Label ID="lblHallFormTitle" runat="server" Text="Add New Hall"></asp:Label></h4>
                            <hr />

                            <asp:HiddenField ID="hfHallId" runat="server" />

                            <div class="mb-3">
                                <label class="form-label">Hall Name <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control" MaxLength="100" placeholder="Enter hall name"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvHallName" runat="server" ControlToValidate="txtHallName"
                                    ErrorMessage="Hall name is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="HallValidation">
                                </asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Theater <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlTheaterForHall" runat="server" CssClass="form-select">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvTheaterForHall" runat="server" ControlToValidate="ddlTheaterForHall"
                                    InitialValue="" ErrorMessage="Please select a theater" CssClass="validation-error" Display="Dynamic" ValidationGroup="HallValidation">
                                </asp:RequiredFieldValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Capacity <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtHallCapacity" runat="server" CssClass="form-control" TextMode="Number" placeholder="e.g., 150"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvHallCapacity" runat="server" ControlToValidate="txtHallCapacity"
                                    ErrorMessage="Capacity is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="HallValidation">
                                </asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="rvHallCapacity" runat="server" ControlToValidate="txtHallCapacity"
                                    MinimumValue="1" MaximumValue="10000" Type="Integer"
                                    ErrorMessage="Capacity must be between 1 and 10000" CssClass="validation-error" Display="Dynamic" ValidationGroup="HallValidation">
                                </asp:RangeValidator>
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Seat Layout</label>
                                <asp:TextBox ID="txtHallSeatLayout" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g., 10x15, VIP, Standard"></asp:TextBox>
                            </div>

                            <div class="d-flex gap-2">
                                <asp:Button ID="btnInsertHall" runat="server" Text="Add Hall" CssClass="btn btn-primary" 
                                    OnClick="btnInsertHall_Click" ValidationGroup="HallValidation" />
                                <asp:Button ID="btnUpdateHall" runat="server" Text="Update Hall" CssClass="btn btn-success" 
                                    OnClick="btnUpdateHall_Click" ValidationGroup="HallValidation" Visible="false" />
                                <asp:Button ID="btnCancelHall" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                                    OnClick="btnCancelHall_Click" CausesValidation="false" />
                            </div>
                        </div>
                    </div>

                    <!-- Hall Grid -->
                    <div class="col-md-8">
                        <div class="form-section">
                            <h4> Hall List</h4>
                            <hr />

                            <asp:GridView ID="gvHalls" runat="server" AutoGenerateColumns="False" 
                                CssClass="table table-striped table-hover gridview-style"
                                AllowPaging="True" PageSize="10" AllowSorting="True"
                                OnPageIndexChanging="gvHalls_PageIndexChanging"
                                OnSorting="gvHalls_Sorting"
                                OnRowCommand="gvHalls_RowCommand"
                                DataKeyNames="HALL_ID"
                                EmptyDataText="No halls found.">
                                <Columns>
                                    <asp:BoundField DataField="HALL_ID" HeaderText="ID" SortExpression="HALL_ID" ItemStyle-Width="50px" />
                                    <asp:BoundField DataField="HALL_NAME" HeaderText="Hall Name" SortExpression="HALL_NAME" />
                                    <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theater" SortExpression="THEATRE_NAME" />
                                    <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" SortExpression="HALL_CAPACITY" ItemStyle-Width="80px" />
                                    <asp:BoundField DataField="HALL_SEAT_LAYOUT" HeaderText="Layout" SortExpression="HALL_SEAT_LAYOUT" />
                                    <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnEditHall" runat="server" CommandName="EditHall" 
                                                CommandArgument='<%# Eval("HALL_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                                CausesValidation="false"> Edit</asp:LinkButton>
                                            <asp:LinkButton ID="btnDeleteHall" runat="server" CommandName="DeleteHall" 
                                                CommandArgument='<%# Eval("HALL_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                                CausesValidation="false" OnClientClick="return confirm('Delete this hall?');"> Delete</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pagination-container" HorizontalAlign="Center" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
