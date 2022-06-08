<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcAlteraDataValidade.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcAlteraDataValidade" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<style type="text/css">
    .dxeHyperlink_MetropolisBlue {
        font: 12px 'Segoe UI', Helvetica, 'Droid Sans', Tahoma, Geneva, sans-serif;
        color: #0072C6;
    }

    .dxeHyperlink_MetropolisBlue {
        font: 12px 'Segoe UI', Helvetica, 'Droid Sans', Tahoma, Geneva, sans-serif;
        color: #0072C6;
    }
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>

<div>
    <dx:ASPxHyperLink runat="server" Text="Alterar data de validade" Cursor="pointer" Theme="MetropolisBlue" ID="hlDataValidade" ClientInstanceName="hlDataValidade" OnLoad="hlDataValidade_Load">
        <ClientSideEvents Click="function(s, e) {
	popupAlterarDataVenc.Show();
}" />
    </dx:ASPxHyperLink>
</div>
<dx:ASPxPopupControl ID="popupAlterarDataVenc" runat="server" HeaderText="Alterar data de vencimento" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="300px" ClientInstanceName="popupAlterarDataVenc" Modal="True">
    <ClientSideEvents PopUp="function(s, e) {
	btnAlteraDataValidade.SetVisible(false);
dtNovaDataVenc.SetValue(null);

}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxDateEdit ID="dtNovaDataVenc" runat="server" Caption="Nova data" ClientInstanceName="dtNovaDataVenc" EnableTheming="True" Theme="MetropolisBlue" Width="100%">
                <ClientSideEvents ValueChanged="function(s, e) {
btnAlteraDataValidade.SetVisible(dtNovaDataVenc.GetValue());
}" />
                <ClearButton DisplayMode="OnHover">
                </ClearButton>
                <CaptionSettings VerticalAlign="Middle" />
            </dx:ASPxDateEdit>
            <div align="center" style="margin-top: 8px">
                <dx:ASPxButton ID="btnAlteraDataValidade" AutoPostBack="False" Theme="MetropolisBlue" ClientInstanceName="btnAlteraDataValidade" OnLoad="btnAlteraDataValidade_Load" runat="server" Text="Salvar"></dx:ASPxButton>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

