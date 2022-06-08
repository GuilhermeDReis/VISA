<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CapaProcessoLicenca.aspx.cs" Inherits="Visa.Reports.Licenca.CapaProcessoLicenca" Title="Untitled Page" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">    
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
        Height="1050px" Width="825px">
        <LocalReport  EnableExternalImages="True" ReportPath="Reports\Licenca\CapaProcessoLicenca.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="LicencaTransporteCDL" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
        TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL">
    </asp:ObjectDataSource>
</asp:Content>
