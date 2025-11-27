<%--<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="addtocart.aspx.cs" Inherits="book.addtocart" %>--%>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
</asp:Content>--%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="addtocart.aspx.cs" Inherits="book.addtocart" %>

<asp:Content ID="Content3" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.3/css/all.min.css" />
    <link rel="stylesheet" href="style.css" />
    <style type="text/css">
        .GridViewStyle td, .GridViewStyle th {
            border: 1px solid #ccc;
        }
        .GridViewStyle {
            border-collapse: collapse;
        }
    </style>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <br /><br />
    <asp:GridView ID="GridView1" runat="server" Height="243px" Width="1030px"
        CssClass="GridViewStyle"
        GridLines="None" AutoGenerateColumns="False" CellPadding="4"
        DataKeyNames="cartid" ForeColor="#333333"
        OnRowCancelingEdit="GridView1_RowCancelingEdit"
        OnRowDeleting="GridView1_RowDeleting"
        OnRowEditing="GridView1_RowEditing"
        OnRowUpdating="GridView1_RowUpdating">
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
        <Columns>
            <asp:CommandField ShowEditButton="True" />
            <asp:CommandField ShowDeleteButton="True" />
            <asp:BoundField DataField="name" HeaderText="Product Name" />
            <asp:BoundField DataField="price" HeaderText="Product Price" />
            <asp:ImageField DataImageUrlField="image" HeaderText="Product Image">
                <ControlStyle Height="150px" Width="150px" />
            </asp:ImageField>
            <asp:BoundField DataField="quantity" HeaderText="Quantity" />
            <asp:BoundField DataField="subtotal" HeaderText="SubTotal" />
        </Columns>
        <EditRowStyle BackColor="#999999" />
        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
        <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <SortedAscendingCellStyle BackColor="#E9E7E2" />
        <SortedAscendingHeaderStyle BackColor="#506C8C" />
        <SortedDescendingCellStyle BackColor="#FFFDF8" />
        <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
    </asp:GridView>

    <br /><br />

    <asp:Label ID="Label1" runat="server" CssClass="fa-2x" Text="Grand Total:" />
    <asp:Label ID="Label2" runat="server" CssClass="fa-2x" Text="₹" />
    <asp:Label ID="Label3" runat="server" CssClass="fa-2x" Text="Label" />
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <asp:Button ID="Button1" runat="server" CssClass="fa-2x" Height="44px"
        OnClick="Button1_Click" Text="Confirm booking" Width="322px" />
    <asp:Label ID="Label4" runat="server" Text="Label" />
</asp:Content>