<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AnaliseDetalhes.aspx.cs" Inherits="Visa.Pages.Analise.AnaliseDetalhes" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="~/Pages/Analise/UserControls/UcGridAnaliseSetor.ascx" TagName="UcGridAnaliseSetor" TagPrefix="uc3" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcDadosProcesso.ascx" TagPrefix="uc3" TagName="UcDadosProcesso" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcDocumentosProcesso.ascx" TagName="UcDocumentosProcesso" TagPrefix="uc1" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcAtos.ascx" TagName="UcAtos" TagPrefix="uc4" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcResponsaveisTec.ascx" TagName="UcResponsaveisTec" TagPrefix="uc5" %>
<%@ Register Src="~/Pages/Generico/UcLogProcesso.ascx" TagPrefix="uc6" TagName="UcLogProcesso" %>
<%@ Register Src="~/Pages/Generico/UcArquivoProcesso.ascx" TagPrefix="uc1" TagName="UcArquivoProcesso" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallbackPanel ID="cbConteudoPag" OnCallback="cbConteudoPag_Callback" runat="server" Width="100%" ClientInstanceName="cbConteudoPag" OnInit="cbConteudoPag_Init" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <uc3:UcDadosProcesso runat="server" ID="UcDadosProcesso" />
                <uc3:UcGridAnaliseSetor ID="UcGridAnaliseSetor" runat="server" />
                <uc1:UcDocumentosProcesso ID="UcDocumentosProcesso" runat="server" />
                <uc4:UcAtos ID="UcAtos" runat="server" />
                <uc5:UcResponsaveisTec ID="UcResponsaveisTec" runat="server" />
                <uc6:UcLogProcesso runat="server" id="UcLogProcesso" />
                <uc1:UcArquivoProcesso runat="server" id="UcArquivoProcesso" />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
