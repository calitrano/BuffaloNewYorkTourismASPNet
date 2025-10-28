<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Sports.aspx.cs" Inherits="Sports" CodeFileBaseClass="BasePage"
 Title = "BUFFALO SPORTS "        
        Meta_Keywords="BUFFALO SPORTS "
        Meta_Description = "BUFFALO SPORTS SABRES BILLS BANDITS BISONS BUFFALO IS A GREAT HOCKEY TOWN AND A GREAT FOOTBALL TOWN FOR SURE, AT ONE TIME WE 
        HAD A PROFESSIONAL BASKETBALL TEAM THE BUFFALO BRAVES AS WELL AS BASEBALL WITH THE BUFFALO BISONS " %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <table style="width: 856px">
        <tr>
            <td align="center" colspan="4"><h1>BUFFALO SPORTS</h1>
            </td>
        </tr>
        <tr>
            <td style="width: 351px; height: 185px" align="center">
                <asp:ImageButton ID="ImageButton4" runat="server" Height="125px" ImageUrl="~/Images/buffalo_sabres_old_style_logo.jpg"
                    OnClick="ImageButton4_Click" />&nbsp;</td>
            <td style="height: 185px; width: 237px;" align="center">
                &nbsp;
                <asp:ImageButton ID="ImageButton1" runat="server" Height="125px" ImageAlign="Middle"
                    ImageUrl="~/Images/Bisonslogo.jpg" OnClick="ImageButton1_Click" Width="213px" />
            </td>
            <td style="height: 185px" align="center">
                <asp:ImageButton ID="ImageButton2" runat="server" Height="125px" ImageUrl="~/Images/Billslogo.jpg"
                    OnClick="ImageButton2_Click" /></td>
            <td style="width: 126px; height: 185px" align="center">
                <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/Images/banditsLogoNew.gif"
                    OnClick="ImageButton3_Click" Height="125px" ImageAlign="Middle" /></td>
        </tr>
        <tr>
            <td style="width: 351px">
            </td>
            <td style="width: 237px">
            </td>
            <td>
            </td>
            <td style="width: 126px" align="center">
            </td>
        </tr>
        <tr>
            <td style="height: 21px; width: 351px;" align="center">
                <a href="/Sabres.aspx"><strong><span style="font-size: 13pt">&nbsp;</span></strong></a><asp:HyperLink
                    ID="HyperLink4" runat="server" Font-Bold="True" NavigateUrl="~/Sabres.aspx">BUFFALO SABRES</asp:HyperLink></td>
            <td style="height: 21px; width: 237px;" align="center">
                <a href="/BisonsBandits.aspx"><strong><span style="font-size: 13pt"></span></strong></a>
                <asp:HyperLink ID="HyperLink3" runat="server" Font-Bold="True" NavigateUrl="~/BisonsBandits.aspx">BUFFALO BISONS</asp:HyperLink></td>
            <td style="height: 21px" align="center">
                <a href="/Bills.aspx"><strong><span style="font-size: 13pt"></span></strong></a><strong><span
                    style="font-size: 13pt"> 
                    <asp:HyperLink ID="HyperLink2" runat="server" Font-Bold="True" NavigateUrl="~/Bills.aspx"
                        Width="146px">BUFFALO BILLS</asp:HyperLink>
                    &nbsp;</span></strong></td>
            <td style="height: 21px; width: 126px;" align="center">
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/BisonsBandits.aspx" Font-Bold="True" Width="146px">BUFFALO BANDITS</asp:HyperLink><a href="BisonsBandits.aspx"><strong><span style="font-size: 13pt"></span></strong></a></td>
        </tr>
        <tr>
            <td style="width: 351px">
            </td>
            <td style="width: 237px">
            </td>
            <td>
            </td>
            <td style="width: 126px" align="center">
            </td>
        </tr>
        <tr>
            <td colspan="4" style="height: 21px">
                <p>
                   <b>BUFFALO IS THE HOME TO MANY SUCCESSFUL SPORTS TEAMS:</b></p>
                <p>
                   <b>In Buffalo we take our sports seriously. Nothing like a Hot Game and
                        a Cold Beer to warm</b></p>
                <p>
                   <b>your spirits especially all through the winter months... And we have
                        both in great abundance.</b></p>
            </td>
        </tr>
        <tr>
            <td style="width: 351px; height: 21px">
            </td>
            <td style="height: 21px; width: 237px;">
            </td>
            <td style="height: 21px">
            </td>
            <td style="width: 126px; height: 21px" align="center">
            </td>
        </tr>
        <tr>
            <td style="width: 351px" align="center">
                <asp:Image ID="Image5" runat="server" Height="150px" ImageUrl="~/Images/RyanMiller.jpg" /></td>
            <td align="center" style="width: 237px">
                <asp:Image ID="Image8" runat="server" ImageUrl="~/Images/bisonsPitch.jpg" Height="150px" /></td>
            <td align="center">
                <asp:Image ID="Image7" runat="server" Height="150px" ImageUrl="~/Images/RyanFitzpatrick.jpg" /></td>
            <td style="width: 126px" align="center">
                <asp:Image ID="Image6" runat="server" Height="150px" ImageUrl="~/Images/bandits2.jpg" Width="172px" /></td>
        </tr>
        <tr>
            <td style="width: 351px">
            </td>
            <td style="width: 237px">
            </td>
            <td>
            </td>
            <td style="width: 126px" align="center">
            </td>
        </tr>
        <tr>
            <td style="width: 351px">
            </td>
            <td style="width: 237px">
            </td>
            <td>
            </td>
            <td style="width: 126px" align="center">
            </td>
        </tr>
        <tr>
            <td style="width: 351px">
            </td>
            <td style="width: 237px">
            </td>
            <td>
            </td>
            <td style="width: 126px" align="center">
            </td>
        </tr>
    </table>
</asp:Content>

