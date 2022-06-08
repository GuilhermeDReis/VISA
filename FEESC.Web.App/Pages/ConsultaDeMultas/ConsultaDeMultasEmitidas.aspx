<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConsultaDeMultasEmitidas.aspx.cs" Inherits="Visa.Pages.ConsultaDeMultas.ConsultaDeMultasEmitidas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">
        function HabilitarProcuraPorNumeroProcesso(habilitar) {
            lblNumeroProc.SetEnabled(habilitar);
            tbxProcesso.SetEnabled(habilitar);
            rbListSituacoesPagamento.SetEnabled(!habilitar);
            rbListDescontos.SetEnabled(!habilitar);

            dtEditPeriodoDe.SetEnabled(!habilitar);
            dtEditPeriodoAte.SetEnabled(false);
            lblPeriodoDe.SetEnabled(!habilitar);
            lblPeriodoAte.SetEnabled(false);

            tbxProcesso.SetText('');
            rbListSituacoesPagamento.SetSelectedIndex(0);
            rbListDescontos.SetSelectedIndex(0);
            dtEditPeriodoDe.SetDate(null);
            dtEditPeriodoAte.SetDate(null);
        }
    </script>
    <dx:ASPxCallbackPanel ID="callbackPanelGrid" ClientInstanceName="callbackPanelGrid" runat="server" Width="100%" Theme="MetropolisBlue" OnCallback="callbackPanelGrid_Callback" SettingsLoadingPanel-Enabled="false">
        <SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>

        <ClientSideEvents EndCallback="function(s, e) { EsconderFLoadingPanel(); }" />
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxCallbackPanel ID="callbackPanelFiltro" runat="server" Width="300px" Theme="MetropolisBlue" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True">
                    <SettingsCollapsing ExpandEffect="PopupToRight">
                    </SettingsCollapsing>
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxNavBar ID="ASPxNavBar1" runat="server" Theme="MetropolisBlue" Width="100%">
                                <Groups>
                                    <dx:NavBarGroup Text="Filtros" ToolTip="Filtros">
                                        <ContentTemplate>
                                            <dx:ASPxFormLayout ID="ASPxFormLayout1" runat="server" Width="100%" Theme="MetropolisBlue">
                                                <Items>
                                                    <dx:LayoutGroup Caption="Processos" Width="100%">
                                                        <Items>
                                                            <dx:LayoutItem Caption="">
                                                                <LayoutItemNestedControlCollection>
                                                                    <dx:LayoutItemNestedControlContainer>
                                                                        <dx:ASPxRadioButtonList ID="rbListProcessos" Theme="MetropolisBlue" ClientInstanceName="rbListProcessos" runat="server" RepeatDirection="Vertical" Width="98.5%">
                                                                            <ClientSideEvents ValueChanged="function(s, e) { HabilitarProcuraPorNumeroProcesso(rbListProcessos.GetSelectedIndex() == 1); }" />
                                                                            <Items>
                                                                                <dx:ListEditItem Selected="true" Text="Todos os processos" Value="0" />
                                                                                <dx:ListEditItem Text="Por número do processo" Value="1" />
                                                                            </Items>
                                                                        </dx:ASPxRadioButtonList>
                                                                    </dx:LayoutItemNestedControlContainer>
                                                                </LayoutItemNestedControlCollection>
                                                            </dx:LayoutItem>
                                                            <dx:LayoutItem Caption="">
                                                                <LayoutItemNestedControlCollection>
                                                                    <dx:LayoutItemNestedControlContainer>
                                                                        <table style="width: 100%">
                                                                            <tr>
                                                                                <td>
                                                                                    <dx:ASPxLabel ID="lblNumeroProc" Theme="MetropolisBlue" ClientInstanceName="lblNumeroProc" runat="server" Text="Número" ClientEnabled="false"></dx:ASPxLabel>
                                                                                </td>
                                                                                <td>
                                                                                    <dx:ASPxTextBox runat="server" Theme="MetropolisBlue" ID="tbxProcesso" ClientInstanceName="tbxProcesso" Width="100%" ClientEnabled="false"></dx:ASPxTextBox>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </dx:LayoutItemNestedControlContainer>
                                                                </LayoutItemNestedControlCollection>
                                                            </dx:LayoutItem>
                                                        </Items>
                                                    </dx:LayoutGroup>
                                                    <dx:LayoutGroup Caption="Situação do pagamento">
                                                        <Items>
                                                            <dx:LayoutItem Caption="">
                                                                <LayoutItemNestedControlCollection>
                                                                    <dx:LayoutItemNestedControlContainer>
                                                                        <dx:ASPxRadioButtonList ID="rbListSituacoesPagamento" Theme="MetropolisBlue" ClientInstanceName="rbListSituacoesPagamento" runat="server" RepeatDirection="Vertical" Width="98.5%">
                                                                            <Items>
                                                                                <dx:ListEditItem Selected="true" Text="Todos os processos" Value="0" />
                                                                                <dx:ListEditItem Text="Processos pagos" Value="1" />
                                                                                <dx:ListEditItem Text="Processos não pagos" Value="2" />
                                                                            </Items>
                                                                        </dx:ASPxRadioButtonList>
                                                                    </dx:LayoutItemNestedControlContainer>
                                                                </LayoutItemNestedControlCollection>
                                                            </dx:LayoutItem>
                                                        </Items>
                                                    </dx:LayoutGroup>
                                                    <dx:LayoutGroup Caption="Descontos">
                                                        <Items>
                                                            <dx:LayoutItem Caption="">
                                                                <LayoutItemNestedControlCollection>
                                                                    <dx:LayoutItemNestedControlContainer>
                                                                        <dx:ASPxRadioButtonList ID="rbListDescontos" Theme="MetropolisBlue" ClientInstanceName="rbListDescontos" runat="server" RepeatDirection="Vertical" Width="98.5%">
                                                                            <Items>
                                                                                <dx:ListEditItem Selected="true" Text="Todos os processos" Value="0" />
                                                                                <dx:ListEditItem Text="Processos com desconto" Value="1" />
                                                                                <dx:ListEditItem Text="Processos sem desconto" Value="2" />
                                                                            </Items>
                                                                        </dx:ASPxRadioButtonList>
                                                                    </dx:LayoutItemNestedControlContainer>
                                                                </LayoutItemNestedControlCollection>
                                                            </dx:LayoutItem>
                                                        </Items>
                                                    </dx:LayoutGroup>
                                                    <dx:LayoutGroup Caption="Período da multa">
                                                        <Items>
                                                            <dx:LayoutItem Caption="">
                                                                <LayoutItemNestedControlCollection>
                                                                    <dx:LayoutItemNestedControlContainer>
                                                                        <table style="width: 100%">
                                                                            <tr>
                                                                                <td>
                                                                                    <dx:ASPxLabel ID="lblPeriodoDe" ClientInstanceName="lblPeriodoDe" runat="server" Text="De" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                                </td>
                                                                                <td>
                                                                                    <dx:ASPxDateEdit ID="dtEditPeriodoDe" ClientInstanceName="dtEditPeriodoDe" runat="server" Theme="MetropolisBlue" UseMaskBehavior="true" Width="100%">
                                                                                        <ClientSideEvents DateChanged="function(s, e) {
                                                                                                                           lblPeriodoAte.SetEnabled(true);
                                                                                                                           dtEditPeriodoAte.SetEnabled(true);
                                                                                                                           dtEditPeriodoAte.SetDate(s.GetDate());
                                                                                                                           dtEditPeriodoAte.SetMinDate(s.GetDate());
                                                                                                                       }" />
                                                                                    </dx:ASPxDateEdit>
                                                                                </td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td>
                                                                                    <dx:ASPxLabel ID="lblPeriodoAte" ClientInstanceName="lblPeriodoAte" ClientEnabled="false" runat="server" Text="Até" Theme="MetropolisBlue"></dx:ASPxLabel>
                                                                                </td>
                                                                                <td>
                                                                                    <dx:ASPxDateEdit ID="dtEditPeriodoAte" ClientInstanceName="dtEditPeriodoAte" ClientEnabled="false" StartDateEditID="dtEditPeriodoDe" runat="server" Width="100%" UseMaskBehavior="true" Theme="MetropolisBlue"></dx:ASPxDateEdit>
                                                                                </td>
                                                                            </tr>
                                                                        </table>
                                                                    </dx:LayoutItemNestedControlContainer>
                                                                </LayoutItemNestedControlCollection>
                                                            </dx:LayoutItem>
                                                        </Items>
                                                    </dx:LayoutGroup>
                                                    <dx:LayoutItem Caption="">
                                                        <LayoutItemNestedControlCollection>
                                                            <dx:LayoutItemNestedControlContainer>
                                                                <div style="width: 100%" align="right">
                                                                    <dx:ASPxButton ID="btPesquisar" AutoPostBack="false" ClientInstanceName="btPesquisar" runat="server" Text="Pesquisar" Theme="MetropolisBlue">
                                                                        <ClientSideEvents Click="function(s, e) {
                                                                                         if (rbListProcessos.GetSelectedIndex() == 1 && tbxProcesso.GetText() == '') {
                                                                                             MostrarAvisoPopupBarra('É necessário o preenchimento do número do processo!', '#d3d3d3', 'Red', '1500');
                                                                                         } else {
                                                                                             MostrarFLoadingPanel();
                                                                                             callbackPanelGrid.PerformCallback();
                                                                                         }
                                                                                     }" />
                                                                        <Image IconID="find_find_16x16gray">
                                                                        </Image>
                                                                    </dx:ASPxButton>
                                                                </div>
                                                            </dx:LayoutItemNestedControlContainer>
                                                        </LayoutItemNestedControlCollection>
                                                    </dx:LayoutItem>
                                                </Items>
                                            </dx:ASPxFormLayout>
                                        </ContentTemplate>
                                    </dx:NavBarGroup>
                                </Groups>
                            </dx:ASPxNavBar>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" ShowCollapseButton="false" Width="100%" Theme="MetropolisBlue" HeaderText="Consulta de multas">
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxGridView ID="gridMultas" SettingsBehavior-AllowSort="false" ClientInstanceName="gridMultas" Width="100%" runat="server" Theme="MetropolisBlue" AutoGenerateColumns="False" KeyFieldName="IdProcesso" OnPageIndexChanged="gridMultas_PageIndexChanged">
                                <Settings ShowTitlePanel="True" />
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <SettingsText Title="Processos" />
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="IdProcesso" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Processo" ShowInCustomizationForm="True" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Número do auto" FieldName="NumeroAutoInfracao" ShowInCustomizationForm="True" VisibleIndex="2" Width="170px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" ShowInCustomizationForm="True" VisibleIndex="3" Width="150px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="CMC" FieldName="Cmc" ShowInCustomizationForm="True" VisibleIndex="4" Width="80px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="IdMulta" ShowInCustomizationForm="True" Visible="False" VisibleIndex="5">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Valor" FieldName="Valor" ShowInCustomizationForm="True" VisibleIndex="6" Width="150px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Valor c/ desconto" FieldName="ValorComDesconto" ShowInCustomizationForm="True" VisibleIndex="7" Width="150px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn Caption="Tem desconto" FieldName="AplicaDesconto" ShowInCustomizationForm="True" VisibleIndex="8" Width="100px">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataDateColumn Caption="Vencimento" FieldName="DataVencimento" PropertiesDateEdit-UseMaskBehavior="true" ShowInCustomizationForm="True" VisibleIndex="9" Width="100px">
                                        <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                                        </PropertiesDateEdit>
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataCheckColumn Caption="Está pago" FieldName="Pago" ShowInCustomizationForm="True" VisibleIndex="10" Width="65px">
                                    </dx:GridViewDataCheckColumn>
                                </Columns>
                            </dx:ASPxGridView>
                            <br />
                            <div align="right">
                                <dx:ASPxButton ID="btExportarParaExcel" runat="server" Text="Exportar para excel" OnClick="btExportarParaExcel_Click" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="function(s, e) {
                                                                 MostrarFLoadingPanel();
                                                                 setTimeout(function(){ EsconderFLoadingPanel(); }, 7500);
                                                             }" />
                                    <Image IconID="export_exporttoxlsx_16x16office2013">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                            <dx:ASPxGridViewExporter ID="gridExporter" GridViewID="gridMultas" runat="server">
                            </dx:ASPxGridViewExporter>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
