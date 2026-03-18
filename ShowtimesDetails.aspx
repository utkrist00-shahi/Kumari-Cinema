<%@ Page Title="Showtime Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ShowtimesDetails.aspx.cs" Inherits="KumariCinema.ShowtimesDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title"> Showtime Management</h2>
        <p class="text-muted">Manage movie showtimes and schedules for KumariCinemas</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Showtime Form Section -->
            <div class="col-md-4">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add New Showtime"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfShowId" runat="server" />

                    <!-- Movie Selection -->
                    <div class="mb-3">
                        <label class="form-label">Movie <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlMovie_SelectedIndexChanged">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvMovie" runat="server" ControlToValidate="ddlMovie"
                            InitialValue="" ErrorMessage="Please select a movie" CssClass="validation-error" Display="Dynamic" ValidationGroup="ShowValidation">
                        </asp:RequiredFieldValidator>
                        <small class="text-muted">Duration: <asp:Label ID="lblMovieDuration" runat="server" Text="N/A"></asp:Label> min</small>
                    </div>

                    <!-- Hall Selection -->
                    <div class="mb-3">
                        <label class="form-label">Hall <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvHall" runat="server" ControlToValidate="ddlHall"
                            InitialValue="" ErrorMessage="Please select a hall" CssClass="validation-error" Display="Dynamic" ValidationGroup="ShowValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Show Date -->
                    <div class="mb-3">
                        <label class="form-label">Show Date <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvShowDate" runat="server" ControlToValidate="txtShowDate"
                            ErrorMessage="Show date is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="ShowValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Show Time (Display) -->
                    <div class="mb-3">
                        <label class="form-label">Show Time (Display)</label>
                        <asp:TextBox ID="txtShowTime" runat="server" CssClass="form-control" MaxLength="20" placeholder="e.g., 7:30 PM, Matinee"></asp:TextBox>
                    </div>

                    <!-- Show Start Time -->
                    <div class="mb-3">
                        <label class="form-label">Start Time <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtShowStartTime" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvStartTime" runat="server" ControlToValidate="txtShowStartTime"
                            ErrorMessage="Start time is required" CssClass="validation-error" Display="Dynamic" ValidationGroup="ShowValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Show End Time (Auto-calculated) -->
                    <div class="mb-3">
                        <label class="form-label">End Time</label>
                        <asp:TextBox ID="txtShowEndTime" runat="server" CssClass="form-control" TextMode="DateTimeLocal" ReadOnly="true"></asp:TextBox>
                        <small class="text-muted">Auto-calculated based on movie duration</small>
                    </div>

                    <!-- Calculate End Time Button -->
                    <div class="mb-3">
                        <asp:Button ID="btnCalculateEndTime" runat="server" Text="Calculate End Time" 
                            CssClass="btn btn-outline-info btn-sm" OnClick="btnCalculateEndTime_Click" CausesValidation="false" />
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add Showtime" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="ShowValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Showtime" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="ShowValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Showtime Grid Section -->
            <div class="col-md-8">
                <div class="form-section">
                    <h4> Showtime List</h4>
                    <hr />

                    <asp:GridView ID="gvShows" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvShows_PageIndexChanging"
                        OnSorting="gvShows_Sorting"
                        OnRowCommand="gvShows_RowCommand"
                        DataKeyNames="SHOW_ID"
                        EmptyDataText="No showtimes found. Add a new showtime using the form.">
                        <Columns>
                            <asp:BoundField DataField="SHOW_ID" HeaderText="ID" SortExpression="SHOW_ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" SortExpression="MOVIE_TITLE" />
                            <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" SortExpression="HALL_NAME" />
                            <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" SortExpression="SHOW_DATE" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" SortExpression="SHOW_TIME" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="SHOW_START_TIME" HeaderText="Start" SortExpression="SHOW_START_TIME" DataFormatString="{0:HH:mm}" ItemStyle-Width="70px" />
                            <asp:BoundField DataField="SHOW_END_TIME" HeaderText="End" SortExpression="SHOW_END_TIME" DataFormatString="{0:HH:mm}" ItemStyle-Width="70px" />
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditShow" 
                                        CommandArgument='<%# Eval("SHOW_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit Showtime">
                                         Edit
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteShow" 
                                        CommandArgument='<%# Eval("SHOW_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete Showtime"
                                        OnClientClick="return confirm('Are you sure you want to delete this showtime?');">
                                         Delete
                                    </asp:LinkButton>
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
