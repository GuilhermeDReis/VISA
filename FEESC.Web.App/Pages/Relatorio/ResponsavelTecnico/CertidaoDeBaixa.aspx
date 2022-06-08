<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CertidaoDeBaixa.aspx.cs" Inherits="Visa.Pages.Relatorio.ResponsavelTecnico.CertidaoDeBaixa" Title="Untitled Page" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <rsweb:reportviewer id="ReportViewer1" runat="server" font-names="Verdana" font-size="8pt"
        height="1050px" width="825px">
<LocalReport ReportPath="Reports\ResponsavelTecnico\CertidaoDeBaixa.rdlc"><DataSources>
<rsweb:ReportDataSource Name="ResponsavelTecnicoCDL" DataSourceId="ObjectDataSource1"></rsweb:ReportDataSource>
</DataSources>
</LocalReport>
</rsweb:reportviewer>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetByCriteria"
        TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL">
        <SelectParameters>
            <asp:Parameter DefaultValue="" Name="criterions" Type="Object" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
