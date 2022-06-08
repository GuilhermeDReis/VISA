<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaginaTestePerformance.aspx.cs" Inherits="Visa.Pages.Generico.PaginaTestePerformance" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" Width="100%" OnInit="ASPxGridView1_Init">
            <SettingsPager Visible="False" Mode="ShowAllRecords">
            </SettingsPager>
            <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
            <Columns>
                <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" VisibleIndex="0">
                </dx:GridViewDataTextColumn>
            </Columns>
        </dx:ASPxGridView>
    </div>
        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" OnClick="ASPxButton1_Click" Text="ASPxButton">
        </dx:ASPxButton>
    </form>
</body>
</html>
