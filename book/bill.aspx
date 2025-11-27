<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="bill.aspx.cs" Inherits="book.bill" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Bill - ReadHub</title>
    <style>
        @import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;600;700&display=swap');
        body {
            font-family: 'Inter', sans-serif;
            background: #fafbfc;
            margin: 0;
            padding: 0;
        }
        .bill-container {
            max-width: 700px;
            margin: 40px auto;
            box-shadow: 0 10px 24px 0 rgba(60,72,88,.1);
            border-radius: 14px;
            padding: 40px 32px 32px 32px;
            background: #fff;
            border: 1px solid #e3e8ee;
        }
        .bill-header {
            text-align: center;
            margin-bottom: 36px;
        }
        .bill-header h2 {
            color: #4f46e5;
            letter-spacing: 1.5px;
            margin-bottom: 10px;
            font-size: 2.1rem;
            font-weight: 700;
        }
        .bill-table {
            width: 100%;
            border-collapse: collapse;
            margin: 16px 0 24px 0;
        }
        .bill-table th {
            background: #f3f4f6;
            color: #475569;
            font-weight: 600;
            border: none;
            padding: 12px 10px;
            text-align: left; /* Ensure alignment */
        }
        .bill-table td {
            border-bottom: 1.5px solid #e3e7ed;
            padding: 12px 10px;
            color: #374151;
            background: #fff;
            vertical-align: middle;
        }
        /* Align total columns right for better readability */
        .bill-table th:nth-child(3), .bill-table td:nth-child(3),
        .bill-table th:nth-child(4), .bill-table td:nth-child(4) {
             text-align: right;
        }

        .total-row td {
            background: #f3f6fd;
            color: #3738fd;
            font-weight: 700;
            border: none;
            font-size: 1.14rem;
        }
        .customer-info {
            background: #f9fafb;
            border-left: 3px solid #6366f1;
            padding: 16px 20px;
            border-radius: 6px;
            margin-bottom: 28px;
            font-size: 1rem;
            display: grid; /* Added for better layout */
            grid-template-columns: repeat(2, 1fr);
            gap: 5px 20px;
        }
        .customer-info h4 {
            grid-column: 1 / -1;
            margin-top: 0;
            color: #6366f1;
            margin-bottom: 10px;
            font-size: 1.13rem;
        }
        .customer-info p {
            margin: 6px 0;
            color: #475569;
        }
        .btn-group {
            text-align: center;
            margin-top: 30px;
        }
        .btn {
            cursor: pointer;
            border-radius: 6px;
            padding: 11px 30px;
            font-size: 1.09em;
            font-weight: 600;
            transition: all 0.2s;
            margin: 0 8px;
        }
        .btn-primary {
            color: #fff;
            background: linear-gradient(90deg,#6366f1,#3730a3);
            border: none;
            box-shadow: 0 3px 10px 0 #7676f12a;
        }
        .btn-primary:hover {
            background: #3730a3;
        }
        .btn-secondary {
            color: #6366f1;
            background: #fff;
            border: 1px solid #6366f1;
        }
        .btn-secondary:hover {
            background: #f3f4f6;
        }
        .asp-status {
             display: block; 
             text-align: center; 
             margin-top: 15px;
             font-weight: 500;
             color: #ef4444; /* Use a strong color for errors */
        }
        @media print {
            body, .bill-container {
                background: #fff;
                box-shadow: none;
                border: none;
            }
            .btn-group { /* Hide buttons when printing */
                display: none !important;
            }
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">
           <div class="bill-container">
        <div class="bill-header">
            <h2>ReadHub Invoice</h2>
            <%-- lblOrderDate is used in the code-behind --%>
            <asp:Label ID="lblOrderDate" runat="server" Text=""></asp:Label>
        </div>

        <div class="customer-info">
            <h4>Customer Details</h4>
            <p style="grid-column: 1 / -1;">
                <strong>Name:</strong> 
                <asp:Label ID="lblCustomerName" runat="server" />
                (<strong>Email:</strong> 
                <asp:Label ID="lblCustomerEmail" runat="server" />)
            </p>
            <p><strong>Phone:</strong> <asp:Label ID="lblCustomerphone" runat="server" /></p>
            <p><strong>Address:</strong> <asp:Label ID="lblCustomerAddress" runat="server" /></p>
        </div>

        <h4 style="color:#4f46e5; margin-top:16px;">Order Details</h4>
        <%-- gridview1 is used in the code-behind to display cart items --%>
        <asp:GridView ID="gridview1" runat="server" AutoGenerateColumns="False" CssClass="bill-table" GridLines="None" EmptyDataText="No items in cart.">
            <Columns>
                <asp:BoundField DataField="product_name" HeaderText="Product Name" ItemStyle-Width="45%" />
                <asp:BoundField DataField="quantity" HeaderText="Qty" ItemStyle-Width="10%" />
                <asp:BoundField DataField="price" HeaderText="Unit Price" DataFormatString="{0:N2}" ItemStyle-Width="20%" />
                <asp:BoundField DataField="subtotal" HeaderText="Total" DataFormatString="{0:N2}" ItemStyle-Width="25%" />
            </Columns>
            <FooterStyle CssClass="total-row" />
        </asp:GridView>

        <%-- Grand Total Display --%>
        <table class="bill-table" style="margin-top:0;">
            <tr class="total-row">
                <td style="text-align:right; padding: 15px 10px;" colspan="3">**Grand Total:**</td>
                <td style="width:25%; text-align:right; padding: 15px 10px;">
                    <asp:Label ID="lblGrandTotal" runat="server" Text="0.00"></asp:Label>
                </td>
            </tr>
        </table>
        
        <%-- Status Message --%>
        <asp:Label ID="lblStatus" runat="server" ForeColor="Red" CssClass="asp-status"></asp:Label>


        <div class="btn-group">
            <%-- Pay Now Button: Triggers the C# method to redirect to payment.aspx --%>
            <asp:Button ID="btnPayNow" runat="server" Text="Proceed to Payment" OnClick="btnPayNow_Click" CssClass="btn btn-primary" />
            
            <%-- Print Button: Uses client-side JavaScript only --%>
            <asp:Button ID="btnPrint" runat="server" Text="Print Bill" OnClientClick="window.print(); return false;" CssClass="btn btn-secondary" />
        </div>
    </div>
    </form>
</body>
</html>
