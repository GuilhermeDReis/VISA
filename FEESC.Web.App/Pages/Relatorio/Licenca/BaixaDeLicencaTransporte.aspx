<%@ Page Language="C#" MasterPageFile="~/Page.Master" Title="Baixa de Licença de Transporte"
    AutoEventWireup="true" Codebehind="BaixaDeLicencaTransporte.aspx.cs" Inherits="Visa.Pages.Relatorio.Licenca.BaixaDeLicencaTransporte" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div>
        <rsweb:reportviewer id="ReportViewer1" runat="server" font-names="Verdana" font-size="8pt"
            height="1050px" width="825px">
<LocalReport ReportPath="Reports\Licenca\BaixaLicencaTransporte.rdlc"><DataSources>
<rsweb:ReportDataSource Name="LicencaTransporteCDL" DataSourceId="ObjectDataSource1"></rsweb:ReportDataSource>
</DataSources>
</LocalReport>
</rsweb:reportviewer>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetLicencaTransportes"
            TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL"></asp:ObjectDataSource>
    </div>
</asp:Content>
