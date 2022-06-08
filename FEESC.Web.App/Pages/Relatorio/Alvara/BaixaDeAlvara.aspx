<%@ Page Language="C#" MasterPageFile="~/Page.Master" Title="Baixa de Alvará" AutoEventWireup="true"
    Codebehind="BaixaDeAlvara.aspx.cs" Inherits="Visa.Pages.Relatorio.Alvara.BaixaDeAlvara" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
<div>
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="1050px" Width="825px"
        Font-Names="Verdana" Font-Size="8pt">
        <LocalReport ReportPath="Reports\Alvara\BaixaDeAlvara.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="AlvaraSanitarioCDL" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
        TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioBLL">
        <selectparameters>
                <asp:Parameter DefaultValue="" Name="ASort" Type="String" />
            </selectparameters>
    </asp:ObjectDataSource>
</div>
</asp:Content>