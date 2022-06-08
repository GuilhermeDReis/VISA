<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcSegundaViaAlvara.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcSegundaViaAlvara" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<style>
    div.row {
        display: inline-block;
        width: 100%;
        margin-bottom: 5px;
    }

    div.column {
        float: left;
        margin: 0px 5px 0px 5px;
    }
</style>
<dx:ASPxCallbackPanel ID="cbkSegundaViaResumo" runat="server" Theme="MetropolisBlue" Width="100%" ClientInstanceName="cbkSegundaViaResumo" OnLoad="cbkSegundaViaResumo_Load">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="pnlSegundaVia" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Processo original" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <GroupBoxHeaderStyle>
                    <Border BorderStyle="None" />
                </GroupBoxHeaderStyle>
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Número do processo: " Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblNumeroProcesso" runat="server" ClientInstanceName="lblNumeroProcesso" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Situação do processo: " Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblStatus" runat="server" ClientInstanceName="lblStatus" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Data de petição: " Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblDataPeticao" runat="server" ClientInstanceName="lblDataPeticao" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Data de emissão: " Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblDataEmissao" runat="server" ClientInstanceName="lblDataEmissao" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Data de validade: " Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxLabel ID="lblDataValidade" EncodeHtml="false" runat="server" ClientInstanceName="lblProcesso" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <%--<div class="row">
                            <div class="column">
                                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Número do processo: " Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                                <dx:ASPxLabel ID="lblNumeroProcesso" runat="server" ClientInstanceName="lblNumeroProcesso" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </div>
                            <div class="column">
                                <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Situação do processo: " Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                                <dx:ASPxLabel ID="lblStatus" runat="server" ClientInstanceName="lblStatus" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </div>
                            <div class="column">
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Data de petição: " Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                                <dx:ASPxLabel ID="lblDataPeticao" runat="server" ClientInstanceName="lblDataPeticao" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="column">
                                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Data de emissão: " Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                                <dx:ASPxLabel ID="lblDataEmissao" runat="server" ClientInstanceName="lblDataEmissao" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </div>
                            <div class="column">
                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Data de validade: " Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                                <dx:ASPxLabel ID="lblDataValidade" EncodeHtml="false" runat="server" ClientInstanceName="lblProcesso" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </div>
                        </div>--%>
                    </dx:PanelContent>
                </PanelCollection>
                <Border BorderStyle="None" />
                <BorderTop BorderStyle="None" />
                <BorderBottom BorderStyle="None" />
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxCallbackPanel>
