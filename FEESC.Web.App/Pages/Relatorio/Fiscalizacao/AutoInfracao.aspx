<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AutoInfracao.aspx.cs" Inherits="Visa.AutoInfracao" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        &nbsp;<asp:ObjectDataSource ID="ObjectDataSource7" runat="server" SelectMethod="SelectaAutosInfracaoEmFiscalizacao"
            TypeName="FEESC.Model.BLL.Visa.AutoInfracaoBLL"></asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource6" runat="server" SelectMethod="SelectFiscaisByOcorrencia"
            TypeName="FEESC.Model.BLL.Visa.FiscalizacaoFiscalBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="IdFiscalizacaoOcorrencia" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource5" runat="server" SelectMethod="SelectFiscaisEmFiscalizacao"
            TypeName="FEESC.Model.BLL.Visa.FiscalizacaoFiscalBLL"></asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource4" runat="server" SelectMethod="GetByCriteria"
            TypeName="FEESC.Model.BLL.Siatu.AtividadeEconomicaBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="criterions" Type="Object" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource3" runat="server" SelectMethod="SelectaAutosIntimacaoEmFiscalizacao"
            TypeName="FEESC.Model.BLL.Visa.AutoIntimacaoBLL"></asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="SelectByProcesso"
            TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="Processo" Type="Object" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="SelectResponsaveis"
            TypeName="FEESC.Model.BLL.Siatu.PessoaPjContResponsavelBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="pessoa" Type="Object" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <rsweb:ReportViewer ID="RWInfracao" runat="server" Font-Names="Verdana" Font-Size="8pt"
            Height="400px" Style="z-index: 100; left: 0px; position: absolute; top: 0px"
            Width="400px">
            <LocalReport ReportPath="Reports\AUTO_DE_INFRACAO.rdlc">
                <DataSources>
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource2" Name="AlvaraSanitarioCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="ViPessoaTodasCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource7" Name="AutoInfracaoCDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource4" Name="AtividadeEconomicaCNAECDL" />
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource6" Name="UsuarioCDL" />
                </DataSources>
            </LocalReport>
        </rsweb:ReportViewer>
    
    </div>
    </form>
</body>
</html>
