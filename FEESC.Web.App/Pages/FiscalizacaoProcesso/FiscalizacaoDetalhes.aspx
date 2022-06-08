<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="FiscalizacaoDetalhes.aspx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.FiscalizacaoDetalhes" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../Analise/UserControls/UcDadosProcesso.ascx" TagName="UcDadosProcesso" TagPrefix="uc1" %>
<%@ Register Src="UserControls/UcFiscalizacoesSetores.ascx" TagName="UcFiscalizacoesSetores" TagPrefix="uc2" %>
<%@ Register Src="../Analise/UserControls/UcAtos.ascx" TagName="UcAtos" TagPrefix="uc3" %>
<%@ Register Src="UserControls/UcFiscalizacaoOcorrencias.ascx" TagName="UcFiscalizacaoOcorrencias" TagPrefix="uc4" %>
<%@ Register Src="UserControls/UcFiscDocs.ascx" TagName="UcFiscDocs" TagPrefix="uc5" %>
<%@ Register Src="UserControls/UcDadosContato.ascx" TagName="UcDadosContato" TagPrefix="uc6" %>
<%@ Register Src="UserControls/UcFiscaisFiscalizacao.ascx" TagName="UcFiscaisFiscalizacao" TagPrefix="uc7" %>
<%@ Register Src="~/Pages/FiscalizacaoProcesso/UserControls/UcAtosFiscalizacao.ascx" TagPrefix="uc1" TagName="UcAtosFiscalizacao" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcResponsaveisTec.ascx" TagPrefix="uc1" TagName="UcResponsaveisTec" %>
<%@ Register Src="~/Pages/FiscalizacaoProcesso/UserControls/UcLancamentos.ascx" TagPrefix="uc1" TagName="UcLancamentos" %>
<%@ Register Src="~/Pages/Generico/UcLogProcesso.ascx" TagPrefix="uc1" TagName="UcLogProcesso" %>
<%@ Register Src="~/Pages/Generico/UcArquivoProcesso.ascx" TagPrefix="uc1" TagName="UcArquivoProcesso" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcImprimirCapaProcesso.ascx" TagPrefix="uc1" TagName="UcImprimirCapaProcesso" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallbackPanel ID="cbConteudoPag" runat="server" ClientInstanceName="cbConteudoPag" OnInit="cbConteudoPag_Init" OnCallback="cbConteudoPag_Callback" Width="100%" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent>
                <uc1:UcDadosProcesso ID="UcDadosProcesso" runat="server" />
                <uc2:UcFiscalizacoesSetores ID="UcFiscalizacoesSetores" runat="server" />
                <uc4:UcFiscalizacaoOcorrencias ID="UcFiscalizacaoOcorrencias" runat="server" />
                <uc5:UcFiscDocs ID="UcFiscDocs" runat="server" />
                <uc6:UcDadosContato ID="UcDadosContato" runat="server" />
                <uc1:UcAtosFiscalizacao runat="server" id="UcAtosFiscalizacao" />
                <uc1:UcResponsaveisTec runat="server" ID="UcResponsaveisTec" />
                <uc1:UcLancamentos runat="server" id="UcLancamentos" />
                <uc1:UcArquivoProcesso runat="server" ID="UcArquivoProcesso" />
                <uc1:UcLogProcesso runat="server" ID="UcLogProcesso" />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel> 
    <br />
</asp:Content>
