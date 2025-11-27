<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="EditPdt.aspx.cs" Inherits="book.EditPdt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .auto-style1 { width: 100%; }
        .auto-style2 { margin-left: 249px; }
        .auto-style3 { height: 22px; }
    </style>

    <table class="auto-style1">
        <tr>
            
            
            <td class="auto-style3">
                <br />
                <br />
                <br />
                <br />
                <br />
            </td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="auto-style2"
                    Width="594px" DataKeyNames="productid"
                    OnRowCancelingEdit="GridView1_RowCancelingEdit" 
                    OnRowEditing="GridView1_RowEditing" 
                    OnRowUpdating="GridView1_RowUpdating">
                    <Columns>
                        <asp:CommandField ShowEditButton="True" />
                        <asp:BoundField DataField="name" HeaderText="Product name" />
                        <asp:ImageField DataImageUrlField="image" HeaderText="Product image">
                            <ControlStyle Height="150px" Width="150px" />
                        </asp:ImageField>
                        <asp:BoundField DataField="status" HeaderText="Product status" />
                         <asp:BoundField DataField="price" HeaderText="Price" />
                        <asp:BoundField DataField="description" HeaderText="Product description" />
                        <asp:TemplateField HeaderText="update image">
                            <ItemTemplate>
                                <!-- optionally show current image -->
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                <asp:HiddenField ID="HiddenFieldOldImage" runat="server" Value='<%# Bind("image") %>' />
                                <asp:Image ID="ImagePreview" runat="server" ImageUrl='<%# Bind("image") %>' Width="60px" />
                            </EditItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <br />
                <asp:Label ID="Label1" runat="server" Height="43px" Text="Label" Width="297px"></asp:Label>
                <br /><br />
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
