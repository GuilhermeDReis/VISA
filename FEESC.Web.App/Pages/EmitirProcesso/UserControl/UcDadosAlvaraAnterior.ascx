<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcDadosAlvaraAnterior.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcDadosAlvaraAnterior" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxCallbackPanel ID="cbpDadosAlvAnt" runat="server" Theme="MetropolisBlue" Width="100%" ClientInstanceName="cbpDadosAlvAnt" OnLoad="cbpDadosAlvAnt_Load">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="rdpResumoAlvAnt" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Dados do processo anterior" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <GroupBoxHeaderStyle>
                    <Border BorderStyle="None" />
                </GroupBoxHeaderStyle>
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <div>
                            <dx:ASPxLabel ID="lbDataValidadeAlvAnt" runat="server" ClientInstanceName="lbDataValidadeAlvAnt" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="lbProcAlvAnt" runat="server" ClientInstanceName="lbProcAlvAnt" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="lbRespTecsAlvAnt" EncodeHtml="false" runat="server" ClientInstanceName="lbRespTecsAlvAnt" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
                <Border BorderStyle="None" />
                <BorderTop BorderStyle="None" />
                <BorderBottom BorderStyle="None" />
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>

