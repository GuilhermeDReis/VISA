<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AnaliseDeDocumentacao.aspx.cs" Inherits="Visa.Pages.AnaliseDeDocumentacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" Width="100%" HeaderText="Análise de Documentação" Theme="Office2010Blue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Número do Processo" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbxProcesso" runat="server" Width="100%" Theme="Office2010Blue">
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Tipo do Processo" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxRadioButtonList ID="rbTipoProcesso" EnableTheming="True" Theme="Office2010Blue" runat="server" ValueType="System.String" SelectedIndex="0">
                                <Items>
                                    <dx:ListEditItem Text="Alvará Sanitário" Value="alvara_sanitario" Selected="True" />
                                    <dx:ListEditItem Text="Licença de Transporte" Value="licenca_transporte" />
                                    <dx:ListEditItem Text="Inclusão de Responsável Técnico" Value="inclusao_responsavel_tecnico" />
                                    <dx:ListEditItem Text="Baixa de Responsável Técnico" Value="baixa_responsavel_tecnico" />
                                </Items>
                            </dx:ASPxRadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <div align="right">
                                <dx:ASPxButton ID="btConsultar" runat="server" Text="Consultar" Theme="Office2010Blue" AutoPostBack="false">
                                    <ClientSideEvents Click="function(s, e) {
                                        cbPanelGrids.PerformCallback();
                                    }" />
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
                <br />
                <dx:ASPxCallbackPanel ID="cbPanelGrids" ClientInstanceName="cbPanelGrids" runat="server" Width="100%" OnCallback="cbPanelGrids_Callback">
                    <PanelCollection>
                        <dx:PanelContent>
                            <dx:ASPxGridView ID="gridAnaliseDocumentacao" ClientInstanceName="gridAnaliseDocumentacao" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsAnaliseDocumentacao">
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="IdAnaliseDocumentacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Solicitação" FieldName="DataSolicitacao" ShowInCustomizationForm="True" VisibleIndex="2" Width="120px">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Conclusão" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="3" Width="120px">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataCheckColumn Caption="Aprovado" FieldName="Aprovado" ShowInCustomizationForm="True" VisibleIndex="8" Width="65px">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor" ShowInCustomizationForm="True" VisibleIndex="5" Width="120px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Fiscais" FieldName="Fiscal" ShowInCustomizationForm="True" VisibleIndex="6">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="7">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <Settings ShowTitlePanel="True" />
                                <SettingsText Title="Análise de Documentação" />
                            </dx:ASPxGridView>
                            <asp:ObjectDataSource ID="odsAnaliseDocumentacao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAnaliseDocumentacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaAnaliseDocumentacaoPorProcesso" TypeName="FEESC.Model.BLL.Visa.VsAnaliseDocumentacaoBLL" UpdateMethod="Update" OnSelecting="odsAnaliseDocumentacao_Selecting">
                                <SelectParameters>
                                    <asp:Parameter Name="processo" Type="String"></asp:Parameter>
                                    <asp:Parameter Name="tipoProcesso" Type="String"></asp:Parameter>
                                </SelectParameters>
                            </asp:ObjectDataSource>
                            <br />
                            <dx:ASPxGridView ID="gridFiscalizacao" ClientInstanceName="gridFiscalizacao" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsFiscalizacao" OnCustomUnboundColumnData="gridFiscalizacao_CustomUnboundColumnData">
                                <Columns>
                                    <dx:GridViewDataDateColumn FieldName="DataInclusão" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Conclusão" Width="120px" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="4">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="9">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Parecer" ShowInCustomizationForm="True" VisibleIndex="11">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn FieldName="AnaliseAtual" ShowInCustomizationForm="True" Visible="False" VisibleIndex="11">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataDateColumn FieldName="DataParecer" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn FieldName="DataDeferimento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="13">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" Width="100px" FieldName="PROCESSO" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Numero" Visible="false">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Exercicio" Visible="false" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" VisibleIndex="7">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Deferido" FieldName="DEFERIDO" ShowInCustomizationForm="True" VisibleIndex="8" UnboundType="String" Width="80px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Fiscais" FieldName="FISCAIS" ShowInCustomizationForm="True" VisibleIndex="10" UnboundType="String" Width="">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="5">
                                        <PropertiesComboBox>
                                            <Items>
                                                <dx:ListEditItem Text="Aguardando envio para o fiscal" Value="0" />
                                                <dx:ListEditItem Text="Enviado para o fiscal" Value="1" />
                                                <dx:ListEditItem Text="Aguardando aprovação do coordenador" Value="2" />
                                                <dx:ListEditItem Text="Deferido pelo coordenador" Value="3" />
                                                <dx:ListEditItem Text="Indeferido pelo coordenador" Value="4" />
                                                <dx:ListEditItem Text="Deferido pelo setor administrativo" Value="5" />
                                                <dx:ListEditItem Text="Indeferido pelo setor administrativo" Value="6" />
                                            </Items>
                                        </PropertiesComboBox>
                                    </dx:GridViewDataComboBoxColumn>
                                </Columns>
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <Settings ShowTitlePanel="True" />
                                <SettingsText Title="Fiscalização" />
                            </dx:ASPxGridView>
                            <asp:ObjectDataSource ID="odsFiscalizacao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsFiscalizacaoSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaFiscalizacaoSetorPorProcessoTipoProcesso" TypeName="FEESC.Model.BLL.Visa.VsFiscalizacaoSetorBLL" UpdateMethod="Update" OnSelecting="odsFiscalizacao_Selecting">
                                <SelectParameters>
                                    <asp:Parameter Name="processo" Type="String" />
                                    <asp:Parameter Name="tipoProcesso" Type="String" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
</asp:Content>
