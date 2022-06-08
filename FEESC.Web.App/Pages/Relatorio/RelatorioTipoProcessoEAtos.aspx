<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="RelatorioTipoProcessoEAtos.aspx.cs" Inherits="Visa.Pages.Relatorio.RelatorioTipoProcessoEAtos" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        function nvOpcoesEmissao_ItemClick(s, e) {
            if (e.item.name == 'btnDataAss' && rblSituacao.GetValue() == 2)
                popupEncaminhamento.Show();
            else if (e.item.name == 'btnMultiImp' && rblSituacao.GetValue() > 0) {
                verificaVencidos.PerformCallback();
            }
        }

    </script>

    <dx:ASPxCallbackPanel ID="cbpMenuLateral" DefaultButton="btnPesquisar" runat="server" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue" ClientInstanceName="cbpMenuLateral">
        <ClientSideEvents Init="function(s, e) {
	    cbpMenuLateral.Toggle(); 
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxNavBar ID="nvOpcoesEmissao" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="350px">
                    <ClientSideEvents ItemClick="nvOpcoesEmissao_ItemClick" />
                    <Groups>
                        <dx:NavBarGroup Text="Filtros" ToolTip="Filtros">
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>
                                        <dx:LayoutItem Caption="Tipo do processo" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxCheckBoxList ID="checkBoxListTipoProcesso" ClientInstanceName="checkBoxListTipoProcesso" runat="server" ValueType="System.Int32" Theme="MetropolisBlue">
                                                        <Items>
                                                            <dx:ListEditItem Text="Alvará sanitário - Inicial" Value="2" Selected="true" />
                                                            <dx:ListEditItem Text="Alvará sanitário - Revalidação" Value="3" />
                                                            <dx:ListEditItem Text="Alvará sanitário - Inclusão de responsável técnico" Value="10" />
                                                            <dx:ListEditItem Text="Alvará sanitário - Baixa de responsável técnico" Value="42" />
                                                            <dx:ListEditItem Text="Alvará sanitário - Inclusão de atividade" Value="61" />
                                                        </Items>
                                                    </dx:ASPxCheckBoxList>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem Caption="Atos" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTokenBox ID="tokenBoxAtos" runat="server" ClientInstanceName="tokenBoxAtos" Theme="MetropolisBlue" ItemValueType="System.Int32" DataSourceID="odsAtos" Width="100%" TextField="CodigoDescSimples" ValueField="Id"></dx:ASPxTokenBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                        <dx:NavBarGroup Text="Ações" ToolTip="Ações">
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="ASPxFormLayout1" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>
                                        <dx:LayoutItem ShowCaption="False" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton ID="btPesquisar" runat="server" Text="Filtrar" AutoPostBack="false" Theme="MetropolisBlue" Width="100%">
                                                        <ClientSideEvents Click="function(s, e) {
                                                                                         if (checkBoxListTipoProcesso.GetSelectedValues() != '' && tokenBoxAtos.GetValue()) {
                                                                                             hfFiltro.Set('filtro', checkBoxListTipoProcesso.GetSelectedValues() + '|' + tokenBoxAtos.GetValue());
                                                                                             gridRelatorio.PerformCallback();
                                                                                         } else {
                                                                                             ApresentarMensagemPopup('Preencha no mínimo um tipo de processo e um ato', 'Aviso', 400, 'aviso');
                                                                                         }
                                                                                     }" />
                                                        <Image IconID="filter_filter_16x16office2013">
                                                        </Image>
                                                    </dx:ASPxButton>
                                                    <br />
                                                    <br />
                                                    <dx:ASPxButton ID="btExportarResultados" runat="server" Text="Exportar para excel" Theme="MetropolisBlue" OnClick="btExportarResultados_Click" Width="100%">
                                                        <ClientSideEvents Click="function(s, e) {
                                                                                         if (checkBoxListTipoProcesso.GetSelectedValues() != '' && tokenBoxAtos.GetValue()) {
                                                                                             hfFiltro.Set('filtro', checkBoxListTipoProcesso.GetSelectedValues() + '|' + tokenBoxAtos.GetValue());
                                                                                         } else {
                                                                                             ApresentarMensagemPopup('Preencha no mínimo um tipo de processo e um ato', 'Aviso', 400, 'aviso');
                                                                                         }
                                                                                     }" />
                                                        <Image IconID="export_exporttoxls_16x16office2013"></Image>
                                                    </dx:ASPxButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
                <asp:ObjectDataSource ID="odsAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="ASort" Type="String" DefaultValue="Descricao" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxGridView ID="gridRelatorio" ClientInstanceName="gridRelatorio" runat="server" Theme="MetropolisBlue" Width="100%" OnCustomCallback="gridRelatorio_CustomCallback" OnPageIndexChanged="gridRelatorio_PageIndexChanged">
        <Settings ShowTitlePanel="true" />
        <SettingsBehavior AllowSort="false" />
        <SettingsText Title="Relatório" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CMC" FieldName="Cmc">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Endereço" FieldName="Endereco">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Consulta" FieldName="Consulta">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="E-mail" FieldName="Email">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Telefone" FieldName="Telefone">
            </dx:GridViewDataTextColumn>
        </Columns>
    </dx:ASPxGridView>
    <dx:ASPxGridViewExporter ID="gridRelatorioExporter" runat="server" GridViewID="gridRelatorio"></dx:ASPxGridViewExporter>
    <dx:ASPxHiddenField ID="hfFiltro" ClientInstanceName="hfFiltro" runat="server"></dx:ASPxHiddenField>
</asp:Content>
