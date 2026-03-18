<%@ Page Title="Payment Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PaymentDetails.aspx.cs" Inherits="KumariCinema.PaymentDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid">
        <!-- Page Header -->
        <h2 class="page-title">Payment & Pricing Management</h2>
        <p class="text-muted">Set prices based on conditions and manage discounts</p>

        <!-- Status Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="alert d-block" Visible="false"></asp:Label>

        <div class="row">
            <!-- Payment Form Section -->
            <div class="col-md-5">
                <div class="form-section">
                    <h4><asp:Label ID="lblFormTitle" runat="server" Text="Add New Pricing"></asp:Label></h4>
                    <hr />

                    <asp:HiddenField ID="hfPriceId" runat="server" />

                    <!-- Price Amount -->
                    <div class="mb-3">
                        <label class="form-label">Base Price <span class="text-danger">*</span></label>
                        <asp:TextBox ID="txtPriceAmount" runat="server" CssClass="form-control" TextMode="Number" step="0.01" />
                        <asp:RequiredFieldValidator ID="rfvPriceAmount" runat="server" ControlToValidate="txtPriceAmount"
                            ErrorMessage="Please enter a price" CssClass="validation-error" Display="Dynamic" ValidationGroup="PricingValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Payment Method -->
                    <div class="mb-3">
                        <label class="form-label">Payment Method <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlPaymentMethod" runat="server" CssClass="form-select">
                            <asp:ListItem Value="">-- Select Method --</asp:ListItem>
                            <asp:ListItem Value="Credit Card">Credit Card</asp:ListItem>
                            <asp:ListItem Value="Debit Card">Debit Card</asp:ListItem>
                            <asp:ListItem Value="Cash">Cash</asp:ListItem>
                            <asp:ListItem Value="Online">Online Transfer</asp:ListItem>
                            <asp:ListItem Value="Mobile Wallet">Mobile Wallet</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvPaymentMethod" runat="server" ControlToValidate="ddlPaymentMethod"
                            ErrorMessage="Please select a payment method" CssClass="validation-error" Display="Dynamic" ValidationGroup="PricingValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Payment Status -->
                    <div class="mb-3">
                        <label class="form-label">Payment Status <span class="text-danger">*</span></label>
                        <asp:DropDownList ID="ddlPaymentStatus" runat="server" CssClass="form-select">
                            <asp:ListItem Value="">-- Select Status --</asp:ListItem>
                            <asp:ListItem Value="Pending">Pending</asp:ListItem>
                            <asp:ListItem Value="Completed">Completed</asp:ListItem>
                            <asp:ListItem Value="Failed">Failed</asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvPaymentStatus" runat="server" ControlToValidate="ddlPaymentStatus"
                            ErrorMessage="Please select a payment status" CssClass="validation-error" Display="Dynamic" ValidationGroup="PricingValidation">
                        </asp:RequiredFieldValidator>
                    </div>

                    <!-- Discount -->
                    <div class="mb-3">
                        <label class="form-label">Discount <span class="text-muted">(Optional)</span></label>
                        <div class="input-group">
                            <asp:TextBox ID="txtDiscount" runat="server" CssClass="form-control" TextMode="Number" step="0.01" placeholder="0.00" />
                            <span class="input-group-text">%</span>
                        </div>
                        <small class="text-muted d-block mt-1">Final Price = Base Price - (Base Price × Discount%)</small>
                    </div>

                    <!-- Is Public Holiday -->
                    <div class="mb-3">
                        <div class="form-check">
                            <asp:CheckBox ID="chkIsPublicHoliday" runat="server" CssClass="form-check-input" />
                            <label class="form-check-label">
                                Is Public Holiday? (Applies higher pricing)
                            </label>
                        </div>
                    </div>

                    <!-- Is Release Week -->
                    <div class="mb-3">
                        <div class="form-check">
                            <asp:CheckBox ID="chkIsReleaseWeek" runat="server" CssClass="form-check-input" />
                            <label class="form-check-label">
                                Is Release Week? (Movie release week)
                            </label>
                        </div>
                    </div>

                    <!-- Display Final Price -->
                    <div class="mb-3 p-3 bg-light rounded">
                        <label class="form-label fw-bold">Final Price:</label>
                        <div class="h4" style="color: #e50914;">
                            $<asp:Label ID="lblFinalPrice" runat="server" Text="0.00"></asp:Label>
                        </div>
                    </div>

                    <!-- Form Buttons -->
                    <div class="d-flex gap-2">
                        <asp:Button ID="btnInsert" runat="server" Text="Add Pricing" CssClass="btn btn-primary" 
                            OnClick="btnInsert_Click" ValidationGroup="PricingValidation" />
                        <asp:Button ID="btnUpdate" runat="server" Text="Update Pricing" CssClass="btn btn-success" 
                            OnClick="btnUpdate_Click" ValidationGroup="PricingValidation" Visible="false" />
                        <asp:Button ID="btnCancel" runat="server" Text="Clear" CssClass="btn btn-secondary" 
                            OnClick="btnCancel_Click" CausesValidation="false" />
                    </div>
                </div>
            </div>

            <!-- Payment Grid Section -->
            <div class="col-md-7">
                <div class="form-section">
                    <h4>Pricing List</h4>
                    <hr />

                    <asp:GridView ID="gvPricing" runat="server" AutoGenerateColumns="False" 
                        CssClass="table table-striped table-hover gridview-style"
                        AllowPaging="True" PageSize="10" AllowSorting="True"
                        OnPageIndexChanging="gvPricing_PageIndexChanging"
                        OnSorting="gvPricing_Sorting"
                        OnRowCommand="gvPricing_RowCommand"
                        DataKeyNames="PRICE_ID"
                        EmptyDataText="No pricing records found.">
                        <Columns>
                            <asp:BoundField DataField="PRICE_ID" HeaderText="ID" SortExpression="PRICE_ID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="PRICE_AMOUNT" HeaderText="Base Price" SortExpression="PRICE_AMOUNT" DataFormatString="${0:F2}" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="DISCOUNT" HeaderText="Discount %" SortExpression="DISCOUNT" DataFormatString="{0:F2}" ItemStyle-Width="80px" />
                            <asp:BoundField DataField="FINAL_PRICE" HeaderText="Final Price" SortExpression="FINAL_PRICE" DataFormatString="${0:F2}" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="PAYMENT_METHOD" HeaderText="Method" SortExpression="PAYMENT_METHOD" ItemStyle-Width="100px" />
                            <asp:BoundField DataField="PAYMENT_STATUS" HeaderText="Status" SortExpression="PAYMENT_STATUS" ItemStyle-Width="90px" />
                            <asp:TemplateField HeaderText="Special" ItemStyle-Width="100px">
                                <ItemTemplate>
                                    <%# GetSpecialFlags(Eval("IS_PUBLIC_HOLIDAY")?.ToString(), Eval("IS_RELEASE_WEEK")?.ToString()) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actions" ItemStyle-Width="130px">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditPrice" 
                                        CommandArgument='<%# Eval("PRICE_ID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false" ToolTip="Edit">Edit</asp:LinkButton>
                                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeletePrice" 
                                        CommandArgument='<%# Eval("PRICE_ID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false" ToolTip="Delete"
                                        OnClientClick="return confirm('Delete this pricing record?');">Delete</asp:LinkButton>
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

    <!-- Client-side script for discount calculation -->
    <script type="text/javascript">
        function calculateFinalPrice() {
            var basePrice = parseFloat(document.getElementById('<%= txtPriceAmount.ClientID %>').value) || 0;
            var discount = parseFloat(document.getElementById('<%= txtDiscount.ClientID %>').value) || 0;
            
            var finalPrice = basePrice - (basePrice * discount / 100);
            document.getElementById('<%= lblFinalPrice.ClientID %>').innerHTML = finalPrice.toFixed(2);
        }

        // Recalculate on price or discount change
        document.getElementById('<%= txtPriceAmount.ClientID %>').onchange = calculateFinalPrice;
        document.getElementById('<%= txtDiscount.ClientID %>').onchange = calculateFinalPrice;
        
        // Calculate on page load
        window.onload = calculateFinalPrice;
    </script>
</asp:Content>
