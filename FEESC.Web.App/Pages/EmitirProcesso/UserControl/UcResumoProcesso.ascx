<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcResumoProcesso.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcResumoProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxCallbackPanel ID="cbpResumoProcesso" runat="server" Theme="MetropolisBlue" Width="100%" ClientInstanceName="cbpResumoProcesso" OnLoad="cbpResumoProcesso_Load">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="rdpResumoProcesso" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Resumo do processo" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <GroupBoxHeaderStyle>
                    <Border BorderStyle="None" />
                </GroupBoxHeaderStyle>
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <div>
                            <dx:ASPxLabel ID="lbDataValidade" runat="server" ClientInstanceName="lbDataValidade" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="lbSituacaoLancamentos" runat="server" ClientInstanceName="lbSituacaoLancamentos" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="lbParecerFiscal" EncodeHtml="false" runat="server" ClientInstanceName="lbParecerFiscal" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="lbVeiculo" EncodeHtml="false" runat="server" ClientInstanceName="lbVeiculo" Theme="MetropolisBlue">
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

