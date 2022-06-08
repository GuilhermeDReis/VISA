<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AutoPenalidade.aspx.cs" Inherits="Visa.Pages.Relatorio.Fiscalizacao.AutoPenalidade" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
            Font-Size="8pt" Height="400px" Width="400px">
            <LocalReport ReportPath="Reports\Fiscalizacao\AutoPenalidade.rdlc">
                <DataSources>
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" 
                        Name="ViPessoaTodasCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource2" 
                        Name="AlvaraSanitarioCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource3" 
                        Name="AutoInfracaoCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource4" 
                        Name="AutoPenalidadeCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource5" 
                        Name="VsPenalidadeCienciaCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource6" 
                        Name="PenalidadeItemCDL" />
                </DataSources>
            </LocalReport>
        </rsweb:ReportViewer>
        <asp:ObjectDataSource ID="ObjectDataSource6" runat="server" 
            SelectMethod="SelectByPenalidade" TypeName="FEESC.Model.BLL.Visa.PenalidadeItemBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="idPenalidade" Type="Int32"></asp:Parameter>
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource5" runat="server" 
            SelectMethod="GetByCriteria" TypeName="FEESC.Model.BLL.VsPenalidadeCienciaBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="criterions" Type="Object"></asp:Parameter>
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource4" runat="server" 
            SelectMethod="GetByCriteria" TypeName="FEESC.Model.BLL.Visa.AutoPenalidadeBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="criterions" Type="Object"></asp:Parameter>
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" 
            SelectMethod="SelectaAutosInfracaoEmFiscalizacao" 
            TypeName="FEESC.Model.BLL.Visa.AutoInfracaoBLL"></asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" 
            SelectMethod="SelectByProcesso" TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="Processo" Type="Object"></asp:Parameter>
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" 
            SelectMethod="SelectAtivo" TypeName="FEESC.Model.BLL.Siatu.ViPessoaTodasBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="CpfCnpj" Type="String"></asp:Parameter>
            </SelectParameters>
        </asp:ObjectDataSource>
    </div>
    </form>
</body>
</html>
