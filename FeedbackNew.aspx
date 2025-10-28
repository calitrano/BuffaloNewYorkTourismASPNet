<%@ Page Language="C#" Title="Feedback Page" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="FeedbackNew.aspx.cs" Inherits="FeedbackNew" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table style="width: 865px">
        <tr>
            <td style="width: 184px">
            </td>
            <td style="width: 422px">
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td align="center" style="width: 184px">
                <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Size="12pt" Text="Name"></asp:Label></td>
            <td align="center" style="width: 422px">
                <asp:TextBox ID="TextBox1" runat="server" Font-Bold="True" Font-Size="20pt" Height="29px" Width="206px"></asp:TextBox></td>
            <td>
            </td>
        </tr>
        <tr>
            <td style="width: 184px; height: 21px">
            </td>
            <td style="width: 422px; height: 21px">
            </td>
            <td style="height: 21px">
            </td>
        </tr>
        <tr>
            <td align="center" style="width: 184px; height: 21px">
                <asp:Label ID="Label5" runat="server" CssClass=".datarow" Font-Size="Medium" Text="Email:"></asp:Label></td>
            <td align="center" style="width: 422px; height: 21px">
                <asp:Label ID="Label6" runat="server" Text="Label" Width="230px"></asp:Label></td>
            <td style="height: 21px">
            </td>
        </tr>
        <tr>
            <td style="width: 184px; height: 21px">
            </td>
            <td style="width: 422px; height: 21px">
                <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:buffalodataBoundDataConnectionString %>"
                    SelectCommand="SELECT [country] FROM [Country]"></asp:SqlDataSource>
            </td>
            <td style="height: 21px">
            </td>
        </tr>
        <tr>
            <td align="center" style="width: 184px; height: 21px">
                <asp:Label ID="Label3" runat="server" CssClass=".datarow" Font-Size="Medium" Text="Country"></asp:Label></td>
            <td align="center" style="width: 422px; height: 21px">
                &nbsp;<asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" DataSourceID="SqlDataSource1"
                    DataTextField="country" DataValueField="country" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                </asp:DropDownList></td>
            <td style="height: 21px">
            </td>
        </tr>
        <tr>
            <td style="width: 184px; height: 21px">
            </td>
            <td style="width: 422px; height: 21px">
            </td>
            <td style="height: 21px">
            </td>
        </tr>
        <tr>
            <td align="center" style="width: 184px; height: 21px">
                <asp:Label ID="Label4" runat="server" CssClass=".datarow" Font-Size="Medium" Text="State"></asp:Label></td>
            <td align="center" style="width: 422px; height: 21px">
                <asp:ListBox ID="ListBox1" runat="server" DataTextField="name" DataValueField="name"
                    OnSelectedIndexChanged="ListBox1_SelectedIndexChanged"></asp:ListBox><asp:ObjectDataSource
                        ID="ObjectDataSource1" runat="server" SelectMethod="GetHits" TypeName="GeneralDataAccess">
                    </asp:ObjectDataSource>
                <asp:SqlDataSource ID="stateDataSource" runat="server" ConnectionString="<%$ ConnectionStrings:buffalodataBoundDataConnectionString %>"
                    SelectCommand="SELECT [name] FROM [state]"></asp:SqlDataSource>
            </td>
            <td style="height: 21px">
            </td>
        </tr>
        <tr>
            <td style="width: 184px; height: 21px">
            </td>
            <td style="width: 422px; height: 21px">
            </td>
            <td style="height: 21px">
            </td>
        </tr>
        <tr>
            <td style="width: 184px; height: 21px">
            </td>
            <td style="width: 422px; height: 21px">
            </td>
            <td style="height: 21px">
            </td>
        </tr>
    </table>
    <table style="width: 863px">
        <tr>
            <td align="center" style="width: 201px">
                <asp:Label ID="Label2" runat="server" Font-Bold="True" Font-Size="12pt" Text="Message"></asp:Label></td>
            <td align="center" style="width: 427px">
                <asp:TextBox ID="TextBox2" runat="server" Font-Bold="True" Font-Size="35pt"></asp:TextBox></td>
            <td align="center">
                <asp:Button ID="Button1" runat="server" Text="Send" OnClick="Button1_Click" /></td>
        </tr>
        <tr>
            <td style="width: 201px">
            </td>
            <td style="width: 427px">
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td style="width: 201px">
            </td>
            <td style="width: 427px">
                <asp:Label ID="litStatus" runat="server" CssClass="HEADER" Font-Bold="True" Font-Size="15pt"
                    ForeColor="Red" Text="MAIL WILL NOT SEND!!!" Width="545px"></asp:Label></td>
            <td>
            </td>
        </tr>
    </table>
</asp:Content>

