<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="EditCat.aspx.cs" Inherits="book.EditCat" %>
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
                &nbsp;</td>
            <td class="auto-style3"></td>
            <td class="auto-style3"></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="auto-style2"
                    Width="594px" DataKeyNames="categoryid"
                    OnRowCancelingEdit="GridView1_RowCancelingEdit" 
                    OnRowEditing="GridView1_RowEditing" 
                    OnRowUpdating="GridView1_RowUpdating">
                    <Columns>
                        <asp:CommandField ShowEditButton="True" />
                        <asp:BoundField DataField="categoryname" HeaderText="category name" />
                        <asp:ImageField DataImageUrlField="categoryimage" HeaderText="category image">
                            <ControlStyle Height="150px" Width="150px" />
                        </asp:ImageField>
                        <asp:BoundField DataField="categorystatus" HeaderText="category status" />
                        <asp:BoundField DataField="description" HeaderText="category description" />
                        <asp:TemplateField HeaderText="update image">
                            <ItemTemplate>
                                <!-- optionally show current image -->
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                <asp:HiddenField ID="HiddenFieldOldImage" runat="server" Value='<%# Bind("categoryimage") %>' />
                                <asp:Image ID="ImagePreview" runat="server" ImageUrl='<%# Bind("categoryimage") %>' Width="60px" />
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
                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
                <br />
                <br /><br />
            </td>
            <td>&nbsp;</td>
        </tr>
    </table>
</asp:Content>
