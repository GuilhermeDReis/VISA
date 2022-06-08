<%@ Page Title="" Language="C#"  MasterPageFile="~/MasterPageNova.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Visa.Pages.Generico.Dashboard" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.XtraCharts.v15.2.Web, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraCharts.Web" TagPrefix="dxchartsui" %>
<%@ Register Assembly="DevExpress.XtraCharts.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.XtraCharts" TagPrefix="cc1" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function AbrirLocalizarOcorrenciasGrafico(s, e) {
            var nomeEstagio = e.hitInfo.seriesPoint.argument;
            window.open("../../LocalizarOcorrencia/LocalizarOcorrencia.aspx?estagio=" + nomeEstagio, "", "", false);
        }
    </script>
    <style type="text/css">
        .over:hover {
            background-color: #0072C6;
        }

        .divs span {
            color: white;
            text-shadow: 1px 0px 0px black, -1px 0px 0px black, 0px 1px 0px black, 0px -1px 0px black;
        }

        .divs:hover span {
            color: black;
            text-shadow: none;
        }

        #ctl00_ContentPlaceHolder1_ASPxDockPanel8_PWC-1 {
            width: auto;
        }

        #ctl00_ContentPlaceHolder1_ASPxDockPanel8_cbDivs {
            width: auto;
        }

        a {
            text-decoration: none;
        }

            a:hover {
                text-decoration: underline;
            }

        .over {
            padding: 0px;
        }

        #ctl00_ContentPlaceHolder1_ASPxDockPanel8_PWC-1, #ctl00_ContentPlaceHolder1_ASPxDockPanel5_PWC-1, #ctl00_ContentPlaceHolder1_ASPxDockPanel6_PWC-1, #ctl00_ContentPlaceHolder1_ASPxDockPanel7_PWC-1, #ctl00_ContentBody_ASPxDockPanel5_PWC-1, #ctl00_ContentBody_ASPxDockPanel6_PWC-1, #ctl00_ContentBody_ASPxDockPanel7_PWC-1 {
            padding: 0px;
            width: 100%;
            height: 100%;
        }

        .overS {
            padding: 0px;
        }

        .overSU {
            padding: 0px;
            width: 100%;
            height: 100%;
        }

        .labels {
            color: #0072C6;
        }

        .over:hover .labels {
            color: white;
        }

        .auto-style1 {
            height: 63px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div align="center">
        <dx:ASPxDockZone ID="dkPrincipal" runat="server" Orientation="Fill" Width="100%" Height="100%">
        </dx:ASPxDockZone>
        <div>
            <dx:ASPxDockPanel ID="dkpPrincipal" OwnerZoneUID="dkPrincipal" runat="server" AllowedDockState="DockedOnly" ClientInstanceName="dkpPrincipal" PanelUID="dkpPrincipal" ShowHeader="False">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        <dx:ASPxPanel ID="pPrincipal" runat="server" ClientInstanceName="pPrincipal">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <table>
                                        <tr style="width: 100%">
                                            <td colspan="2">
                                                <dx:ASPxDockZone ID="ASPxDockZone1" runat="server" ZoneUID="dkInside01" Orientation="Horizontal" Height="250px" Width="100%">
                                                </dx:ASPxDockZone>
                                            </td>
                                            <td>
                                                <dx:ASPxDockZone ID="ASPxDockZone2" runat="server" ZoneUID="dkInside02" Orientation="Horizontal" Height="250px" Width="100%">
                                                </dx:ASPxDockZone>
                                            </td>
                                            <td>
                                                <dx:ASPxDockZone ID="ASPxDockZone3" runat="server" ZoneUID="dkInside03" Orientation="Horizontal" Height="250px" Width="100%">
                                                </dx:ASPxDockZone>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxDockZone ID="ASPxDockZone4" runat="server" ZoneUID="dkInside04" Orientation="Horizontal" Height="250px" Width="100%">
                                                </dx:ASPxDockZone>
                                            </td>
                                            <td>
                                                <dx:ASPxDockZone ID="ASPxDockZone5" runat="server" ZoneUID="dkInside05" Orientation="Horizontal" Height="250px" Width="100%">
                                                </dx:ASPxDockZone>
                                            </td>
                                            <td>
                                                <dx:ASPxDockZone ID="ASPxDockZone6" runat="server" ZoneUID="dkInside06" Orientation="Horizontal" Height="250px" Width="100%">
                                                </dx:ASPxDockZone>
                                            </td>
                                            <td>
                                                <dx:ASPxDockZone ID="ASPxDockZone7" runat="server" ZoneUID="dkInside07" Orientation="Horizontal" Height="250px" Width="100%">
                                                </dx:ASPxDockZone>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                    </dx:PopupControlContentControl>
                </ContentCollection>
                <Border BorderStyle="None"></Border>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel2" runat="server" OwnerZoneUID="dkInside01" AllowedDockState="DockedOnly" ShowHeader="False" Width="610px" Height="250px" CssClass="over">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        <dx:ASPxCallbackPanel ID="cbpDkNovidades" runat="server" Height="100%" Width="100%" OnLoad="cbpDkNovidades_Load">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <div style="height: 100%; height: 100%" align="center">
                                        <br />
                                        <br />
                                        <br />
                                        <br />
                                        <table style="width: 100%">
                                            <tr>
                                                <td>
                                                    <div align="center">
                                                        <dx:ASPxLabel ID="lbSaudacao" runat="server" Font-Bold="True" Font-Size="X-Large" CssClass="labels" ClientInstanceName="lbSaudacao">
                                                        </dx:ASPxLabel>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div align="center">
                                                        <dx:ASPxHyperLink ID="hlNumNovasOc" runat="server" Font-Bold="True" Font-Size="Small" CssClass="labels" ClientInstanceName="hlNumNovasOc">
                                                        </dx:ASPxHyperLink>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div align="center">
                                                        <dx:ASPxHyperLink ID="hlNovosCards" runat="server" Font-Bold="True" Font-Size="X-Large" CssClass="labels" ClientInstanceName="hlNovosCards">
                                                        </dx:ASPxHyperLink>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div align="center">
                                                        <dx:ASPxHyperLink ID="hlNovasOcTeste" runat="server" Text="" Font-Bold="True" Font-Size="X-Large" CssClass="labels">
                                                        </dx:ASPxHyperLink>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel3" CssClass="over" runat="server" OwnerZoneUID="dkInside02" AllowedDockState="DockedOnly" ShowHeader="False" Width="305px" Height="250px">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        <dx:ASPxCallbackPanel ID="cbpDkCardsEmDesen" runat="server" Width="100%" Height="100%" ClientInstanceName="cbpDkCardsEmDesen">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <div style="height: 100%; height: 100%" align="center">
                                        <br />
                                        <br />
                                        <dx:ASPxLabel ID="lbCardsEmDesenv" runat="server" Font-Bold="True" Font-Size="Large" CssClass="labels" ClientInstanceName="lbCardsEmDesenv" Wrap="True" Text="Processos aguardando minha análise">
                                        </dx:ASPxLabel>
                                        <br />
                                        <br />
                                        <br />
                                        <br />
                                        <br />
                                        <dx:ASPxHyperLink ID="hlLinkCardEmDesenv" runat="server" CssClass="labels" Font-Bold="True" Font-Size="X-Large" NavigateUrl="#" ClientInstanceName="hlLinkCardEmDesenv" OnLoad="hlLinkCardEmDesenv_Load">
                                        </dx:ASPxHyperLink>
                                    </div>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel4" CssClass="over" runat="server" OwnerZoneUID="dkInside03" AllowedDockState="DockedOnly" ShowHeader="False" Width="310px" Height="250px">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        <dx:ASPxCallbackPanel ID="ASPxCallbackPanel1" runat="server" Height="100%" Width="100%">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <div style="height: 100%; height: 100%" align="center">
                                        <br />
                                        <br />
                                        <dx:ASPxLabel ID="lbOcEmDesen" runat="server" Font-Bold="True" Font-Size="Large" CssClass="labels" ClientInstanceName="lbOcEmDesen" Wrap="True" Text="Processos aguardando minha fiscalização">
                                        </dx:ASPxLabel>
                                        <br />
                                        <br />
                                        <br />
                                        <br />
                                        <br />
                                        <dx:ASPxHyperLink ID="hlLinkOcEmDesen" runat="server" CssClass="labels" Font-Bold="True" Font-Size="X-Large" NavigateUrl="#" ClientInstanceName="hlLinkOcEmDesen" OnLoad="hlLinkOcEmDesen_Load">
                                        </dx:ASPxHyperLink>
                                    </div>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel5" runat="server" OwnerZoneUID="dkInside04" AllowedDockState="DockedOnly" ShowHeader="False" Width="300px" Height="250px">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        <div class="over" style="width: 100%; height: 50%" align="center">
                            <br />
                            <br />
                            <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" CssClass="labels" Font-Bold="True" Font-Size="X-Large" NavigateUrl="~/Ocorrencia/Ocorrencias.aspx" ClientInstanceName="hlLinkOcEmDesen" Text="Navegar para o antigo VISA">
                            </dx:ASPxHyperLink>
                        </div>
                        <div class="over" style="width: 100%; height: 50%" align="center">
                            <br />
                            <br />
                            <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" CssClass="labels" Font-Bold="True" Font-Size="X-Large" NavigateUrl="~/Workflow/Sprint/ControleCards.aspx" ClientInstanceName="hlLinkOcEmDesen" Text="Consultar um processo">
                            </dx:ASPxHyperLink>
                        </div>
                    </dx:PopupControlContentControl> 
                </ContentCollection>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel6" runat="server" OwnerZoneUID="dkInside05" AllowedDockState="DockedOnly" ShowHeader="False" Width="305px" Height="250px">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        <dxchartsui:WebChartControl ID="gfProcessos" runat="server" AppearanceNameSerializable="Chameleon" AutoLayout="True" BackColor="White" CrosshairEnabled="True" Height="230px" PaletteName="Concourse" Width="300px" ClientInstanceName="gfProcessos" OnLoad="gfOcorrencia_Load">
                            <smallcharttext text="" />
                            <borderoptions visibility="False" />
                            <diagramserializable>
                                <cc1:SimpleDiagram EqualPieSize="False">
                                </cc1:SimpleDiagram>
                            </diagramserializable>
                            <legend alignmenthorizontal="Center" alignmentvertical="Bottom" direction="LeftToRight">
                                <border visibility="False" />
                            </legend>
                            <seriesserializable>
                                <cc1:Series Name="sOc" ShowInLegend="False">
                                    <viewserializable>
                                        <cc1:DoughnutSeriesView RuntimeExploding="False" SweepDirection="Counterclockwise">
                                        </cc1:DoughnutSeriesView>
                                    </viewserializable>
                                    <labelserializable>
                                        <cc1:DoughnutSeriesLabel ResolveOverlappingMode="Default">
                                            <border visibility="False" />
                                        </cc1:DoughnutSeriesLabel>
                                    </labelserializable>
                                </cc1:Series>
                            </seriesserializable>
                            <seriestemplate>
                                <viewserializable>
                                    <cc1:DoughnutSeriesView RuntimeExploding="False" SweepDirection="Counterclockwise">
                                    </cc1:DoughnutSeriesView>
                                </viewserializable>
                            </seriestemplate>
                            <titles>
                                <cc1:ChartTitle Text="Processos" />
                            </titles>
                            <clientsideevents objectselected="AbrirLocalizarOcorrenciasGrafico"
                                objecthottracked="function(s, e) { s.SetCursor((e.hitInfo.inSeries) ? 'pointer' : 'default'); }" />
                        </dxchartsui:WebChartControl>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel7" runat="server" OwnerZoneUID="dkInside06" AllowedDockState="DockedOnly" ShowHeader="False" Width="305px" Height="250px">
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        <dxchartsui:WebChartControl ID="gfCards" runat="server" AppearanceNameSerializable="Chameleon" AutoLayout="True" BackColor="White" CrosshairEnabled="True" Height="248px" PaletteName="Concourse" Width="298px" OnLoad="gfCards_Load">
                            <smallcharttext text="" />
                            <borderoptions visibility="False" />
                            <diagramserializable>
            <cc1:SimpleDiagram EqualPieSize="False">
            </cc1:SimpleDiagram>
        </diagramserializable>
                            <legend alignmenthorizontal="Center" alignmentvertical="Bottom" direction="LeftToRight" equallyspaceditems="False"></legend>
                            <seriesserializable>
            <cc1:Series Name="sCards" ShowInLegend="False">
                <viewserializable>
                    <cc1:DoughnutSeriesView RuntimeExploding="False" SweepDirection="Counterclockwise">
                    </cc1:DoughnutSeriesView>
                </viewserializable>
                <labelserializable>
                    <cc1:DoughnutSeriesLabel ResolveOverlappingMode="Default">
                        <border visibility="False" />
                    </cc1:DoughnutSeriesLabel>
                </labelserializable>
            </cc1:Series>
        </seriesserializable>
                            <seriestemplate>
            <viewserializable>
                <cc1:DoughnutSeriesView RuntimeExploding="False" SweepDirection="Counterclockwise">
                </cc1:DoughnutSeriesView>
            </viewserializable>
        </seriestemplate>
                            <titles>
            <cc1:ChartTitle Text="Cards" />
        </titles>
                        </dxchartsui:WebChartControl>
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxDockPanel>
            <dx:ASPxDockPanel ID="ASPxDockPanel8" CssClass="over" runat="server" OwnerZoneUID="dkInside07" AllowedDockState="DockedOnly" ShowHeader="False" Width="310px" Height="250px">
                <ContentCollection>
                    <dx:PopupControlContentControl CssClass="overS" runat="server">
                    </dx:PopupControlContentControl>
                </ContentCollection>
            </dx:ASPxDockPanel>
        </div>
    </div>
</asp:Content>
