<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcImprimirCapaProcesso.ascx.cs" Inherits="Visa.Pages.Analise.UserControls.UcImprimirCapaProcesso" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx1" %>


<style type="text/css">


td{margin:0;padding:0;}</style>

<dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" Cursor="pointer" Text="Imprimir capa do processo" Theme="MetropolisBlue" EnableTheming="True" >
    <ClientSideEvents Click="function(s, e) {
	cbImpCapa.PerformCallback();
}" />
</dx:ASPxHyperLink>
<dx:ASPxCallback ID="cbImpCapa" runat="server" ClientInstanceName="cbImpCapa" OnCallback="cbImpCapa_Callback">
</dx:ASPxCallback>

