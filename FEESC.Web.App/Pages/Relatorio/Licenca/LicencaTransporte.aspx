<%@ Page Language="C#" MasterPageFile="~/Page.Master" Title="Licença de Transporte"
    AutoEventWireup="true" Codebehind="LicencaTransporte.aspx.cs" Inherits="Visa.Pages.Relatorio.Licenca.LicencaTransporte" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div>
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Height="1050px" Width="825px"
            Font-Names="Verdana" Font-Size="8pt">
            <LocalReport ReportPath="Reports\Licenca\LicencaTransporte.rdlc">
                <DataSources>
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="LicencaTransporteCDL" />
                </DataSources>
            </LocalReport>
        </rsweb:ReportViewer>
        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="GetLicencaTransportes"
            TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL"></asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
            TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="ASort" Type="String" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </div>
</asp:Content>
