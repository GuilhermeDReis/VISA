<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcDadosProcesso.ascx.cs" Inherits="Visa.Pages.Analise.UserControls.UcDadosProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }

    div.toast-information-message {
        border: 1px solid #87CFFF;
        background-color: #E8F6FF;
        margin-bottom: 15px;
        padding: 10px;
    }
</style>
<dx:ASPxCallbackPanel ID="cbpDadosProcesso" runat="server" Theme="Office2010Blue" Width="100%" ClientInstanceName="cbpDadosProcesso" OnLoad="cbpDadosProcesso_Load">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="rdpProcesso" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Processo" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <GroupBoxHeaderStyle>
                    <Border BorderStyle="None" />
                </GroupBoxHeaderStyle>
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <div id="informacaoIsencao" visible="false" class="toast-information-message" runat="server">
                            <p>Esse processo possui lançamentos isentos devido ao parecer favorável da solicitação de isenção.</p>
                        </div>
                        <div id="informacaoMensagem" visible="false" class="toast-information-message" runat="server">
                        </div>
                        <dx:ASPxLabel ID="lbRequerente" runat="server" ClientInstanceName="lbRequerente" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbEndereco" runat="server" ClientInstanceName="lbEndereco" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbDataPeticao" runat="server" ClientInstanceName="lbDataPeticao" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbContatoReq" runat="server" ClientInstanceName="lbContatoReq" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                        <dx:ASPxLabel ID="lbContatoContador" runat="server" ClientInstanceName="lbContatoContador" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                    </dx:PanelContent>
                </PanelCollection>
                <Border BorderStyle="None" />
                <BorderTop BorderStyle="None" />
                <BorderBottom BorderStyle="None" />
            </dx:ASPxRoundPanel>

        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>

