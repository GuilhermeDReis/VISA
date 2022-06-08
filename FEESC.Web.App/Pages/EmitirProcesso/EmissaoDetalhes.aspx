<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EmissaoDetalhes.aspx.cs" Inherits="Visa.Pages.EmitirProcesso.EmissaoDetalhes" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../Analise/UserControls/UcDadosProcesso.ascx" TagName="UcDadosProcesso" TagPrefix="uc1" %>
<%@ Register Src="../Analise/UserControls/UcAtos.ascx" TagName="UcAtos" TagPrefix="uc2" %>
<%@ Register Src="UserControl/UcLancamentosProcesso.ascx" TagName="UcLancamentosProcesso" TagPrefix="uc3" %>
<%@ Register Src="../Analise/UserControls/UcResponsaveisTec.ascx" TagName="UcResponsaveisTec" TagPrefix="uc4" %>
<%@ Register src="UserControl/UcAnaliseParecer.ascx" tagname="UcAnaliseParecer" tagprefix="uc5" %>
<%@ Register Src="~/Pages/EmitirProcesso/UserControl/UcResumoProcesso.ascx" TagPrefix="uc1" TagName="UcResumoProcesso" %>
<%@ Register Src="~/Pages/Generico/UcLogProcesso.ascx" TagPrefix="uc1" TagName="UcLogProcesso" %>
<%@ Register Src="~/Pages/Generico/UcArquivoProcesso.ascx" TagPrefix="uc1" TagName="UcArquivoProcesso" %>
<%@ Register Src="~/Pages/EmitirProcesso/UserControl/UcDadosAlvaraAnterior.ascx" TagPrefix="uc1" TagName="UcDadosAlvaraAnterior" %>
<%@ Register Src="~/Pages/EmitirProcesso/UserControl/UcRespTecAdm.ascx" TagPrefix="uc1" TagName="UcRespTecAdm" %>
<%@ Register Src="~/Pages/EmitirProcesso/UserControl/UcSegundaViaAlvara.ascx" TagPrefix="uc1" TagName="UcSegundaViaAlvara" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallbackPanel ID="cbConteudoPag" runat="server" ClientInstanceName="cbConteudoPag" OnInit="cbConteudoPag_Init" OnCallback="cbConteudoPag_Callback" Width="100%" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent>
                <uc1:UcDadosProcesso ID="UcDadosProcesso" runat="server" />
               <uc1:UcResumoProcesso runat="server" id="UcResumoProcesso" />
                 <uc1:UcDadosAlvaraAnterior runat="server" id="UcDadosAlvaraAnterior" />
                <uc1:UcSegundaViaAlvara runat="server" id="UcSegundaViaAlvara" />
                <uc2:UcAtos ID="UcAtos" runat="server" />
                <uc5:UcAnaliseParecer ID="UcAnaliseParecer" runat="server" />
                <uc3:UcLancamentosProcesso ID="UcLancamentosProcesso" runat="server" />
                <uc1:UcRespTecAdm runat="server" id="UcRespTecAdm" />
                <uc1:UcArquivoProcesso runat="server" ID="UcArquivoProcesso" />
                <uc1:UcLogProcesso runat="server" ID="UcLogProcesso" />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
