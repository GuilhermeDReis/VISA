<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ControleProcesso.aspx.cs" Inherits="Visa.Pages.Administrativo.ControleProcesso" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/UserControl/Visa/Selecao/UcSelecaoAlvaraSanitario.ascx" TagName="UcSelecaoAlvaraSanitario" TagPrefix="uc1" %>
<%@ Register Src="../../UserControl/Generico/Display/UcAlerta.ascx" TagName="UcAlerta"
    TagPrefix="uc1" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">
        function OnPCInit() {
            AdjustPCSize();
        }

        function AdjustPCSize() {
            popupAndamento.UpdatePosition();
        }

        function DownloadArquivoNovo(value) {
            if (value)
                window.open('DownloadArquivoVisa.aspx?idArquivoVisa=' + value);
            else
                MostrarAvisoPopup('Não existe arquivo para ser exibido.');

            EsconderFLoadingPanel();
        }
    </script>
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" EnableDefaultAppearance="False" Width="100%" HeaderText="Filtros" Theme="MetropolisBlue">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
                <dx:ASPxCallbackPanel ID="ASPxCallbackPanel1" runat="server" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table>
                                <tr>
                                    <td style="padding-right: 5px;">
                                        <dx:ASPxTextBox ID="tbProc" Caption="Processo:" runat="server" Theme="MetropolisBlue" Width="100px" ClientInstanceName="tbProc">
                                            <CaptionSettings Position="Top"></CaptionSettings>
                                        </dx:ASPxTextBox>
                                    </td>

                                    <td style="padding-right: 5px;">
                                        <dx:ASPxTextBox ID="tbCpf" Caption="CPF/CNPJ:" runat="server" Theme="MetropolisBlue" Width="200px" ClientInstanceName="tbCpf">
                                            <CaptionSettings Position="Top"></CaptionSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="padding-right: 5px;">
                                        <dx:ASPxTextBox ID="tbNome" Caption="Nome:" runat="server" Theme="MetropolisBlue" Width="200px" ClientInstanceName="tbNome">
                                            <CaptionSettings Position="Top"></CaptionSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding-right: 5px;">
                                        <dx:ASPxTextBox ID="tbCMC" Caption="CMC:" runat="server" Theme="MetropolisBlue" Width="100px" ClientInstanceName="tbCMC">
                                            <CaptionSettings Position="Top"></CaptionSettings>
                                        </dx:ASPxTextBox>
                                    </td>

                                    <td style="padding-right: 5px;">
                                        <dx:ASPxTextBox ID="tbRenavam" Caption="Renavam" runat="server" Theme="MetropolisBlue" Width="200px">
                                            <CaptionSettings Position="Top"></CaptionSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="padding-right: 5px;">
                                        <dx:ASPxTextBox ID="tbPlaca" Caption="Placa" runat="server" Theme="MetropolisBlue" Width="200px">
                                            <CaptionSettings Position="Top"></CaptionSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="padding-right: 5px;">
                                        <br />
                                        <dx:ASPxCheckBox ID="cbPagos" runat="server" CheckState="Unchecked" Text="Somente pagos" Theme="MetropolisBlue" ClientInstanceName="cbPagos">
                                        </dx:ASPxCheckBox>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" Text="Pesquisar" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {
	gridPrincipal.PerformCallback();
}" />
                            </dx:ASPxButton>
                            <br />
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxGridView ID="gridPrincipal" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" DataSourceID="sqlControle" OnCustomCallback="gridPrincipal_CustomCallback" OnCustomUnboundColumnData="gridPrincipal_CustomUnboundColumnData" ClientInstanceName="gridPrincipal" KeyFieldName="ID_PROCESSO" OnHtmlRowPrepared="gridPrincipal_HtmlRowPrepared" OnDetailRowExpandedChanged="gridPrincipal_DetailRowExpandedChanged">
        <Columns>
            <dx:GridViewDataTextColumn Caption="Processo" FieldName="PROCESSO" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" UnboundType="String" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
             <dx:GridViewDataTextColumn Caption="CMC" FieldName="CMC" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Razão social" FieldName="RazaoSoc" UnboundType="String" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Tipo do processo" FieldName="TIPO_PROCESSO" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Status" FieldName="Status" UnboundType="String" VisibleIndex="4">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data de petição" FieldName="DATA_PETICAO" VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data de emissão" FieldName="DATA_EMISSAO" VisibleIndex="6">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data de validade" FieldName="DATA_VALIDADE" VisibleIndex="7">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Placa do veículo" FieldName="PLACA" VisibleIndex="8">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="8">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_ALVARA_SANITARIO" Visible="False" VisibleIndex="9">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_LICENCA_TRANSPORTE" Visible="False" VisibleIndex="10">
            </dx:GridViewDataTextColumn>
           <%-- <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="11">
            </dx:GridViewDataTextColumn>--%>
            <dx:GridViewDataTextColumn FieldName="ID_SEG_VIA" Visible="False" VisibleIndex="12">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_BAIXA_RT" Visible="False" VisibleIndex="14">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_INC_RT" Visible="False" VisibleIndex="15">
            </dx:GridViewDataTextColumn>
        </Columns>
        <SettingsBehavior AllowSelectSingleRowOnly="True" />
        <Settings ShowTitlePanel="True" />
        <SettingsText Title="Processos" />
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        <Templates>
            <DetailRow>
                <uc1:UcAlerta ID="UcAlerta" runat="server" />
                <br />
                <dx:ASPxGridView ID="gvAtos" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvAtos" KeyFieldName="Id" OnInit="gvAtos_Init">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" ShowInCustomizationForm="True" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Status" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="3" Width="165px">
                            <PropertiesComboBox>
                                <Items>
                                    <dx:ListEditItem Text="Ativo" Value="1" />
                                    <dx:ListEditItem Text="Ativo adicionado pelo fiscal" Value="2" />
                                    <dx:ListEditItem Text="Inativo" Value="3" />
                                </Items>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                    </Columns>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Atos do alvará sanitário" EmptyDataRow="Não foram encontrados atos para este processo" />
                </dx:ASPxGridView>
                <br />
                <dx:ASPxGridView ID="gvAtosInclusao" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvAtosInclusao" KeyFieldName="Id" OnInit="gvAtosInclusao_Init" Theme="MetropolisBlue" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" ShowInCustomizationForm="True" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Status" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="3" Width="165px">
                            <PropertiesComboBox>
                                <Items>
                                    <dx:ListEditItem Text="Ativo" Value="1" />
                                    <dx:ListEditItem Text="Ativo adicionado pelo fiscal" Value="2" />
                                    <dx:ListEditItem Text="Inativo" Value="3" />
                                </Items>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                    </Columns>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText EmptyDataRow="Não foram encontrados atos para este processo" Title="Atos da inclusão de atividade" />
                </dx:ASPxGridView>
                <br />
                <dx:ASPxGridView ID="gvTec" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvTec" OnCustomUnboundColumnData="gvTec_CustomUnboundColumnData" OnInit="gvTec_Init">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="ResponsavelTecnico.Id" Visible="False" VisibleIndex="0" Width="120px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Conselho" FieldName="Conselho" UnboundType="String" VisibleIndex="2" Width="120px">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Técnicos" EmptyDataRow="Não foram encontrado técnicos envolvidos neste processo" />
                </dx:ASPxGridView>
                <br />
                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Theme="MetropolisBlue" Font-Bold="True" Text="Ações disponíveis para este processo:">
                </dx:ASPxLabel>

                <div>
                    <cc1:FHyperLink ID="hlAbrirOcorrencias" runat="server" Theme="MetropolisBlue" Text="Ocorrências" OnLoad="hlAbrirOcorrencias_Load">
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlCorrigirImv" runat="server" Theme="MetropolisBlue" Text="Corrigir imóvel do alvará sanitário" OnLoad="hlCorrigirImv_Load">
                        <ClientSideEvents Click="function(s, e) {
	popupImovel.Show();
	gvImoveis.PerformCallback();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlCancProc" runat="server" Theme="MetropolisBlue" Text="Cancelar processo" OnLoad="hlCancProc_Load">
                        <ClientSideEvents Click="function(s, e) {
	popupConfCanc.Show();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <dx:ASPxButton ID="btReabrirProcesso" runat="server" Theme="MetropolisBlue" Text="Reabrir processo" AutoPostBack="false" RenderMode="Link" OnLoad="btReabrirProcesso_Load" Font-Underline="false">
                    </dx:ASPxButton>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlImprimeLicenca" runat="server" ClientInstanceName="hlImprimeLicenca" Theme="MetropolisBlue" Text="Imprimir licença" OnLoad="hlImprimeLicenca_Load">
                        <ClientSideEvents Click="function(s, e) {
	cbImpLic.PerformCallback();
}" />
                    </cc1:FHyperLink>
                    <dx:ASPxCallback ID="cbImpAlv" runat="server" ClientInstanceName="cbImpAlv" OnCallback="cbImpAlv_Callback">
                    </dx:ASPxCallback>
                    <dx:ASPxCallback ID="cbImpLic" runat="server" ClientInstanceName="cbImpLic" OnCallback="cbImpLic_Callback">
                    </dx:ASPxCallback>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlImpAlv" runat="server" Theme="MetropolisBlue" Text="Imprimir alvará" OnLoad="hlImpAlv_Load">
                        <ClientSideEvents Click="function(s, e) {
	cbImpAlv.PerformCallback();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="FHyperLink1" runat="server" Theme="MetropolisBlue" Text="Visualizar documentos do processo">
                        <ClientSideEvents Click="function(s, e) {
    gvDocumentos.PerformCallback();
	popupDocs.Show();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlProcIncBaixa" runat="server" Theme="MetropolisBlue" Text="Visualizar processos de inclusão/baixa de responsáveis técnicos" OnLoad="hlProcIncBaixa_Load">
                        <ClientSideEvents Click="function(s, e) {
	popcIncBaixaRespTecnicos.SetVisible(true);
	gridIncBaixaRespTecnico.PerformCallback();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlAndamento" runat="server" Theme="MetropolisBlue" Text="Visualizar andamento do processo no Visa" ClientInstanceName="hlAndamento">
                        <ClientSideEvents Click="function(s, e) {
	cbpProcVisa.PerformCallback();
	popupAndamento.Show();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlVisResps" runat="server" Theme="MetropolisBlue" Text="Visualizar responsáveis técnicos" OnLoad="hlVisResps_Load">
                        <ClientSideEvents Click="function(s, e) {
	popcResponsTecnicos.Show();
	gridResponsTecnicos.PerformCallback();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlVisTaxas" runat="server" Theme="MetropolisBlue" Text="Visualizar lançamento de taxas" OnLoad="hlVisTaxas_Load">
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlAtosLanc" runat="server" ClientVisible="False" Theme="MetropolisBlue" Text="Gerar lançamentos dos atos" OnInit="hlAtosLanc_Init">
                        <ClientSideEvents Click="function(s, e) {
	gvAtosLanc.PerformCallback();
	popupGerarLanc.Show();
}" />
                    </cc1:FHyperLink>
                </div>
                <div>
                    <cc1:FHyperLink ID="hlSolicitarAnalise" runat="server" ClientInstanceName="hlSolicitarAnalise" ClientVisible="False" Theme="MetropolisBlue" Text="Solicitar análise de documentos" OnLoad="hlSolicitarAnalise_Load">
                        <%--<ClientSideEvents Click="function(s, e) {
	gvAtosLanc.PerformCallback();
	popupGerarLanc.Show();
}" />--%>
                    </cc1:FHyperLink>
                </div>
                <div>
                    <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" Text="Visualizar contatos do requerente" Theme="MetropolisBlue">
                        <ClientSideEvents Click="function(s, e) {
	popupDadosContato.Show();
}" />
                    </dx:ASPxHyperLink>
                </div>
                <div>
                    <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" Text="Adicione um Alvará Sanitario existente válido" Theme="MetropolisBlue">
                        <ClientSideEvents Click="function(s, e) {
                            popupSelecionarAlvaraSanitario.Show();
                            popupSelecionarAlvaraSanitario.PerformCallback();
                            popupSelecionarAlvaraSanitario.UpdatePosition();
                            }" />
                    </dx:ASPxHyperLink>
                </div>
                <div>
                    <dx:ASPxHyperLink ID="ASPxHyperLink3" runat="server" Text="Adicione uma Licença de Transporte existente válida" Theme="MetropolisBlue">
                        <ClientSideEvents Click="function(s, e) {
                            popupSelecionarLicencaTransporte.Show();
                            popupSelecionarLicencaTransporte.PerformCallback();
                            popupSelecionarLicencaTransporte.UpdatePosition();
                            }" />
                    </dx:ASPxHyperLink>
                </div>
                <%--<div>
                    <dx:ASPxHyperLink ID="ASPxHyperLink4" runat="server" Text="Trocar o tipo de processo" Theme="MetropolisBlue">
                        <ClientSideEvents Click="function(s, e) {
                            popupTrocaTpProc.Show();
                            }" />
                    </dx:ASPxHyperLink>
                </div>--%>
            </DetailRow>
        </Templates>
    </dx:ASPxGridView>
    <cc1:FSqlDataSource ID="sqlControle" runat="server" OnSelecting="sqlControle_Selecting">
    </cc1:FSqlDataSource>
    <br />
    <dx:ASPxPanel runat="server" Width="265px" Height="25px" ID="ASPxPanel1">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table style="margin: 1px;">
                    <tr>
                        <td>
                            <div style="margin-left: 5px; width: 15px; height: 15px; background-color: lightblue; border: 1px solid black">
                            </div>
                        </td>
                        <td>
                            <dx:ASPxLabel runat="server" Text="Processos que cont&#233;m taxas em aberto" ID="ASPxLabel3"></dx:ASPxLabel>

                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>

        <Border BorderColor="Black" BorderWidth="1px"></Border>
    </dx:ASPxPanel>

    <br />
    <dx:ASPxPopupControl ID="popupSelecionarAlvaraSanitario" runat="server" HeaderText="Seleção de Alvará Sanitario"
        ClientInstanceName="popupSelecionarAlvaraSanitario" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="True" Theme="MetropolisBlue">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">

                <dx:ASPxGridView ID="gridSelecaoAlvara" runat="server" Theme="MetropolisBlue" AutoGenerateColumns="False" KeyFieldName="Id" OnCustomCallback="gridSelecaoAlvara_CustomCallback" ClientInstanceName="gridSelecaoAlvara">
                    <Columns>
                        <dx:GridViewCommandColumn ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="35px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Número" FieldName="NroAlvaraAno" ShowInCustomizationForm="True" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Tipo" FieldName="TipoProcesso.Nome" ShowInCustomizationForm="True" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de Emissão" FieldName="DataEmissao" ShowInCustomizationForm="True" VisibleIndex="3" PropertiesTextEdit-DisplayFormatString="dd/MM/yyy">
                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyy"></PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de validade" FieldName="DataValidade" ShowInCustomizationForm="True" VisibleIndex="4" PropertiesTextEdit-DisplayFormatString="dd/MM/yyyy">
                            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy"></PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Número do processo" FieldName="Processo" ShowInCustomizationForm="True" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Situação" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                </dx:ASPxGridView>
                <br />

                <dx:ASPxButton ID="ASPxButton6" runat="server" AutoPostBack="False" Text="Adicionar" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
                        cbpSelecaoAlvara.PerformCallback();
                    }" />
                </dx:ASPxButton>

                <dx:ASPxCallback ID="cbpSelecaoAlvara" ClientInstanceName="cbpSelecaoAlvara" runat="server" Theme="MetropolisBlue" OnCallback="cbpSelecaoAlvara_Callback">

                    <ClientSideEvents EndCallback="function(s, e) {
	gridSelecaoAlvara.PerformCallback();
}"></ClientSideEvents>
                </dx:ASPxCallback>

            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <br />
    <dx:ASPxPopupControl ID="popupAlvAnt" runat="server" ClientInstanceName="popupAlvAnt" HeaderText="Alvarás sanitários anteriores" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="1000px">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView KeyFieldName="ID" SettingsBehavior-AllowSelectSingleRowOnly="true" ID="gvAlvAnt" DataSourceID="fsqlAlvaraAnt" runat="server" ClientInstanceName="gvAlvAnt" OnCustomUnboundColumnData="gvAlvAnt_CustomUnboundColumnData" OnCustomCallback="gvAlvAnt_CustomCallback" Width="100%">
                    <ClientSideEvents EndCallback="function(s, e) {
	popupAlvAnt.UpdatePosition();}" />
                    <Columns>
                        <dx:GridViewCommandColumn Caption="" ShowSelectCheckbox="true" VisibleIndex="0">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Processo" FieldName="PROCESSO" UnboundType="String" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Cpf/Cnpj" FieldName="CpfCnpj" UnboundType="String" Width="120px" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Razão social" FieldName="RAZAO_SOCIAL" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Tipo do processo" FieldName="TipoProcesso" UnboundType="String" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Status" FieldName="Status" Visible="false" UnboundType="String" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de petição" FieldName="DATA_PETICAO" PropertiesTextEdit-DisplayFormatString="dd/MM/yyyy" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de emissão" FieldName="DATA_EMISSAO" PropertiesTextEdit-DisplayFormatString="dd/MM/yyyy" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de validade" FieldName="DATA_VALIDADE" PropertiesTextEdit-DisplayFormatString="dd/MM/yyyy" VisibleIndex="8">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_TIPO_PROCESSO" FieldName="ID_TIPO_PROCESSO" Visible="false" VisibleIndex="9">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" Visible="false" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                </dx:ASPxGridView>
                <cc1:FSqlDataSource ID="fsqlAlvaraAnt" runat="server">
                </cc1:FSqlDataSource>
                <div align="center">
                    <br />
                    <dx:ASPxButton ID="btnGravar" runat="server" AutoPostBack="false" Text="Gravar">
                        <ClientSideEvents Click="function(s, e) {cbGravarAlvaraAnt.PerformCallback();}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbGravarAlvaraAnt" ClientInstanceName="cbGravarAlvaraAnt" OnCallback="cbGravarAlvaraAnt_Callback" runat="server"></dx:ASPxCallback>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" ClientInstanceName="popupDadosContato"
        Theme="MetropolisBlue"
        EnableHotTrack="False" HeaderText="Dados para Contato" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter"
        Width="800px">
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server">
                <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvDadosContato"
                    Theme="MetropolisBlue"
                    Width="100%" OnCustomCallback="gvDadosContato_CustomCallback">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Contato" FieldName="TipoContato" VisibleIndex="0"
                            Width="80px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Telefones" FieldName="Telefones" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="E-mail" FieldName="Email" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <ClientSideEvents EndCallback="function(s, e) {
	popupDadosContato.UpdatePosition();
}" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                    <Styles>
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <br />
    <dx:ASPxPopupControl ID="popupSelecionarLicencaTransporte" runat="server" HeaderText="Seleção de Licença de Transporte" Width="243px"
        ClientInstanceName="popupSelecionarLicencaTransporte" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="True" Theme="MetropolisBlue">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridSelecaoLicencaTransporte" Theme="MetropolisBlue" runat="server" AutoGenerateColumns="False" ClientInstanceName="gridSelecaoLicencaTransporte" KeyFieldName="Id" OnCustomCallback="gridSelecaoLicencaTransporte_CustomCallback">
                    <Columns>
                        <dx:GridViewCommandColumn Caption=" " ShowInCustomizationForm="True" VisibleIndex="0" ShowSelectCheckbox="true">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Número da Licença" ShowInCustomizationForm="True" VisibleIndex="1" FieldName="NumeroLicencaAno">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Processo" Name="Processo" ShowInCustomizationForm="True" VisibleIndex="2" FieldName="Processo">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data de Petição" ShowInCustomizationForm="True" VisibleIndex="3" FieldName="DataPeticao">
                            <PropertiesDateEdit DisplayFormatString="">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn Caption="Data de Validade" ShowInCustomizationForm="True" VisibleIndex="4" FieldName="DataValidade">
                            <PropertiesDateEdit DisplayFormatString="">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn Caption="Placa" ShowInCustomizationForm="True" VisibleIndex="5" FieldName="Placa">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Situação" ShowInCustomizationForm="True" VisibleIndex="6" FieldName="StatusAlv" UnboundType="String">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="9">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                </dx:ASPxGridView>
                <dx:ASPxButton ID="ASPxButton7" runat="server" AutoPostBack="False" Text="Adicionar" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
                        cbpSelecaoLicenca.PerformCallback();
                    }" />
                </dx:ASPxButton>
                <br />
                <dx:ASPxCallback ID="cbpSelecaoLicenca" runat="server" ClientInstanceName="cbpSelecaoLicenca" OnCallback="cbpSelecaoLicenca_Callback">
                    <ClientSideEvents EndCallback="function(s, e) {
                    gridSelecaoLicencaTransporte.PerformCallback(); }" />
                </dx:ASPxCallback>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupDadosContato" runat="server" ClientInstanceName="popupDadosContato"
        Theme="MetropolisBlue"
        EnableHotTrack="False" HeaderText="Dados para Contato" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter"
        Width="800px">
        <ClientSideEvents Shown="function(s, e) {
	gvDadosContato.PerformCallback();
}" />
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl4" runat="server">
                <dx:ASPxGridView ID="gvDadosContato" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvDadosContato"
                    Theme="MetropolisBlue"
                    Width="100%" OnCustomCallback="gvDadosContato_CustomCallback" OnLoad="gvDadosContato_Load">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Contato" FieldName="TipoContato" VisibleIndex="0"
                            Width="80px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Telefones" FieldName="Telefones" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="E-mail" FieldName="Email" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                    </Columns>

                </dx:ASPxGridView>
            </dx:PopupControlContentControl>
        </ContentCollection>

    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupSetor" runat="server" CloseAction="CloseButton" Modal="True" Theme="MetropolisBlue" Width="450px" ClientInstanceName="popupSetor" HeaderText="Selecione um setor" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <ClientSideEvents Shown="function(s, e) {
	cbSetores.PerformCallback();
}" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">

                <dx:ASPxComboBox ID="cbSetores" runat="server" DataSourceID="odsSetores" Theme="MetropolisBlue" Width="100%" Caption="Setor" ClientInstanceName="cbSetores" TextField="Descricao" ValueField="Id" OnCallback="cbSetores_Callback" ValueType="System.Int32">
                    <CaptionSettings VerticalAlign="Middle" />
                </dx:ASPxComboBox>

                <div align="center" style="margin: 5px">
                    <dx:ASPxButton ID="ASPxButton5" runat="server" Text="Gravar" AutoPostBack="False">
                        <ClientSideEvents Click="function(s, e) {
    MostrarFLoadingPanel('Carregando, por favor aguarde...');
	cbGravarSetor.PerformCallback('temVarios');
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbGravarSetor" runat="server" ClientInstanceName="cbGravarSetor" OnCallback="cbGravarSetor_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupSetor.Hide();
    EsconderFLoadingPanel();
}" />
                    </dx:ASPxCallback>
                    <asp:ObjectDataSource ID="odsSetores" runat="server" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsSetores_Selecting" SelectMethod="RetornaSetoresPorProcesso" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL" UpdateMethod="Update">
                        <SelectParameters>
                            <asp:Parameter Name="idProcesso" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupDocs" runat="server" ScrollBars="Vertical" MaxHeight="500px" ClientInstanceName="popupDocs" HeaderText="Documentos do processo" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="1200px">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gvDocumentos" runat="server" AutoGenerateColumns="False" Theme="MetropolisBlue" Width="100%" ClientInstanceName="gvDocumentos" KeyFieldName="IdDocumentoProcesso" EnablePagingGestures="False" OnCustomCallback="gvDocumentos_CustomCallback" OnCustomUnboundColumnData="gvDocumentos_CustomUnboundColumnData" OnCustomButtonInitialize="gvDocumentos_CustomButtonInitialize">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
    if (e.buttonID == 'btnDownloadArq') {
        MostrarFLoadingPanel();
        gvDocumentos.GetRowValues(e.visibleIndex,'IdArquivo', DownloadArquivoNovo);
    }
}"
                        EndCallback="function(s, e) { popupDocs.UpdatePosition(); }" />
                    <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                    <SettingsPager PageSize="5"></SettingsPager>
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" VisibleIndex="0" Width="100px">
                            <DataItemTemplate>
                                <dx:ASPxRadioButtonList ID="rblSituacao" runat="server" ClientEnabled="false" ClientInstanceName="rblSituacao" EnableTheming="True" OnInit="rblSituacao_Init" RepeatDirection="Vertical" Theme="MetropolisBlue" ValueType="System.Int32">
                                    <ClientSideEvents ValueChanged="function(s, e) {
	cbpComandosGrid.SetVisible(true);
}" />
                                    <Items>
                                        <dx:ListEditItem Text="Deferido" Value="1" />
                                        <dx:ListEditItem Text="Indeferido" Value="2" />
                                        <dx:ListEditItem Text="Aguardando análise" Value="0" />
                                    </Items>
                                    <Border BorderStyle="None" />
                                </dx:ASPxRadioButtonList>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="IdDocumentoProcesso" VisibleIndex="1" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="IdProcesso" VisibleIndex="2" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Documento" FieldName="NomeDocumento" VisibleIndex="4" Width="150px">
                            <DataItemTemplate>
                                <dx:ASPxLabel ID="txtNomeDocumento" runat="server" ClientInstanceName="txtNomeDocumento" EnableTheming="True" OnInit="txtNomeDocumento_Init" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="IdArquivo" FieldName="IdArquivo" Visible="false" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="8">
                            <DataItemTemplate>
                                <dx:ASPxLabel ID="txtObservacao" runat="server" ClientInstanceName="txtObservacao" EnableTheming="True" OnInit="txtObservacao_Init" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                                </dx:ASPxLabel>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de envio" FieldName="DataEnvio" VisibleIndex="5" Width="70px">
                            <PropertiesTextEdit DisplayFormatString="d">
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn ButtonType="Image" Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="9" Width="30px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="btnDownloadArq">
                                    <Image IconID="actions_download_16x16office2013" ToolTip="Download do documento">
                                    </Image>
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="IdArquivoCMSDK" FieldName="IdArquivoCMSDK" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                </dx:ASPxGridView>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupGerarLanc" runat="server" Width="800px" ClientInstanceName="popupGerarLanc" HeaderText="Gerar Lançamento" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="True" Theme="MetropolisBlue">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gvAtosLanc" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvAtosLanc" Width="100%" KeyFieldName="Id" OnCustomCallback="gvAtosLanc_CustomCallback" OnCustomUnboundColumnData="gvAtosLanc_CustomUnboundColumnData" Theme="MetropolisBlue" OnLoad="gvAtosLanc_Load">
                    <Columns>
                        <dx:GridViewCommandColumn ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="35px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="Ato.Descricao" ShowInCustomizationForm="True" VisibleIndex="8" Caption="Descrição">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="atoValor" ShowInCustomizationForm="True" VisibleIndex="9" Caption="Valor" UnboundType="String" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Quantidade" FieldName="Qtde" ShowInCustomizationForm="True" VisibleIndex="14" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="16">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Ato.Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="17">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                </dx:ASPxGridView>
                <br />
                <dx:ASPxButton ID="ASPxButton3" runat="server" AutoPostBack="False" Text="Gerar Lançamento" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
                            popupExerc.Show();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbGeraLancamento" runat="server" ClientInstanceName="cbGeraLancamento" OnCallback="cbGeraLancamento_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
    EsconderFLoadingPanel();
	popupGerarLanc.Hide();
	popupExerc.Hide();
	gvSubPrincipal.PerformCallback();
}" />
                </dx:ASPxCallback>
                <dx:ASPxPopupControl ID="popupExerc" runat="server" Theme="MetropolisBlue" Width="400px" ClientInstanceName="popupExerc" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" HeaderText="Gerar lançamento">
                    <ContentCollection>
                        <dx:PopupControlContentControl runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Escolha o exercício do lançamento:">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxSpinEdit ID="spExerc" runat="server" Number="0" Theme="MetropolisBlue">
                                        </dx:ASPxSpinEdit>
                                    </td>
                                </tr>
                            </table>
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton4" runat="server" Text="Gerar" AutoPostBack="False" Theme="MetropolisBlue" Height="20px" Width="61px">
                                    <ClientSideEvents Click="function(s, e) {
    MostrarFLoadingPanel();
	cbGeraLancamento.PerformCallback();

}" />
                                </dx:ASPxButton>
                            </div>
                        </dx:PopupControlContentControl>
                    </ContentCollection>
                </dx:ASPxPopupControl>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <br />
    <dx:ASPxPopupControl ID="popupAndamento" runat="server" Theme="MetropolisBlue" ClientInstanceName="popupAndamento" HeaderText="Andamento do processo no Visa" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="1000px">
        <ClientSideEvents Shown="function(s, e) {
	OnPCInit();
}"></ClientSideEvents>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpProcVisa" runat="server" Width="100%" ClientInstanceName="cbpProcVisa" OnCallback="cbpProcVisa_Callback" Theme="MetropolisBlue" Height="400px" ScrollBars="Vertical">
                    <ClientSideEvents EndCallback="function(s, e) {
	popupAndamento.UpdatePosition();
}" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Font-Bold="True" Font-Size="Small" Text="Análise de documentação" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbAnaliseObs" runat="server" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxGridView ID="gridAnaliseDocumentacao" ClientInstanceName="gridAnaliseDocumentacao" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gridAnaliseDocumentacao_CustomUnboundColumnData" OnCustomCallback="gridAnaliseDocumentacao_CustomCallback">
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="AnaliseDocumentacao.Processo.Id" ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="AnaliseDocumentacao.Processo" ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Solicitação" FieldName="DataSolicitacao" ShowInCustomizationForm="True" VisibleIndex="2" Width="120px">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Conclusão" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="3" Width="120px">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataCheckColumn Caption="Aprovado" FieldName="Aprovado" UnboundType="Boolean" ShowInCustomizationForm="True" VisibleIndex="9" Width="65px">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataTextColumn Caption="Setor" FieldName="SETOR" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="5" Width="120px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Usuários" FieldName="Fiscal" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="6">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="AnaliseDocumentacao.Observacao" ShowInCustomizationForm="True" VisibleIndex="8">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <SettingsText Title="Análise de documentação" EmptyDataRow="Não foram localizadas análises para este processo" />
                            </dx:ASPxGridView>

                            <div>
                                <cc1:FHyperLink ID="hlAdicionarProcessoAoFluxo" runat="server" Theme="MetropolisBlue" Text="Adicionar processo ao fluxo." ClientInstanceName="hlAdicionarProcessoAoFluxo" OnLoad="hlAdicionarProcessoAoFluxo_Load">
                                    <ClientSideEvents Click="function(s, e) {

                                                                    CallBackAdicionarProcessoAoFluxo.PerformCallback();
	                                                                //gridAnaliseDocumentacao.Refresh();
                                                                }" />
                                </cc1:FHyperLink>
                            </div>

                            <dx:ASPxCallback ID="CallBackAdicionarProcessoAoFluxo" runat="server" ClientInstanceName="CallBackAdicionarProcessoAoFluxo" OnCallback="CallBackAdicionarProcessoAoFluxo_Callback">
                                <ClientSideEvents EndCallback="function(s, e) {
                                                                 cbpProcVisa.PerformCallback();       
                                                                }" />
                            </dx:ASPxCallback>

                            <br />
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Font-Bold="True" Font-Size="Small" Text="Fiscalizações" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbFiscObs" runat="server" Theme="MetropolisBlue">
                            </dx:ASPxLabel>

                            <dx:ASPxGridView ID="gridFiscalizacao" ClientInstanceName="gridFiscalizacao" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gridFiscalizacao_CustomUnboundColumnData" OnCustomCallback="gridFiscalizacao_CustomCallback" KeyFieldName="Id">
                                <ClientSideEvents EndCallback="function(s, e) {
	popupAndamento.UpdatePosition();
}" />
                                <Columns>
                                    <dx:GridViewDataDateColumn FieldName="DataInclusão" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Conclusão" Width="120px" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="4">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="9">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Parecer" ShowInCustomizationForm="True" VisibleIndex="11" Visible="False">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn FieldName="AnaliseAtual" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataDateColumn FieldName="DataParecer" ShowInCustomizationForm="True" Visible="False" VisibleIndex="13">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn FieldName="DataDeferimento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="15">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" Width="100px" FieldName="Fiscalizacao.Processo" ShowInCustomizationForm="True" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Numero" Visible="false">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Exercicio" Visible="false" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" VisibleIndex="7">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Fiscais" FieldName="Fiscais" ShowInCustomizationForm="True" VisibleIndex="10" UnboundType="String">
                                        <DataItemTemplate>
                                            <asp:Table ID="tbFiscalData" runat="server">
                                            </asp:Table>
                                        </DataItemTemplate>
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
                                <SettingsText Title="Fiscalização" EmptyDataRow="Não localizado fiscalizações para este processo." />
                                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                                <Templates>
                                    <DetailRow>
                                        <dx:ASPxLabel ID="lbParecer" runat="server" ClientInstanceName="lbParecer" Theme="MetropolisBlue" OnInit="lbParecer_Init">
                                        </dx:ASPxLabel>
                                    </DetailRow>
                                </Templates>
                            </dx:ASPxGridView>
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Font-Bold="True" Font-Size="Small" Text="Setor administrativo (Impressão/Assinatura/Retirada)" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbAdmObs" runat="server" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxGridView ID="gridProcAdm" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gridProcAdm" OnCustomCallback="gridProcAdm_CustomCallback" OnCustomUnboundColumnData="gridProcAdm_CustomUnboundColumnData">
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="ProcessoNum" ShowInCustomizationForm="True" VisibleIndex="1" UnboundType="String">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Nome da pessoa" FieldName="NomePessoaRetirada" ShowInCustomizationForm="True" VisibleIndex="7">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de assinatura" FieldName="DataAssinatura" ShowInCustomizationForm="True" VisibleIndex="4">
                                        <PropertiesDateEdit DisplayFormatString="">
                                        </PropertiesDateEdit>
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de retirada" FieldName="DataRetirada" ShowInCustomizationForm="True" VisibleIndex="6">
                                        <PropertiesDateEdit DisplayFormatString="">
                                        </PropertiesDateEdit>
                                    </dx:GridViewDataDateColumn>
                                </Columns>
                                <SettingsText Title="Processo administrativo" EmptyDataRow="Não foi encontrado item no setor administrativo para este processo" />
                            </dx:ASPxGridView>
                            <br />
                            <br />
                            <dx:ASPxPanel ID="pnRemoveProc" runat="server" Width="100%" ClientInstanceName="pnRemoveProc" OnLoad="pnRemoveProc_Load">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <div id="info-text" class="grid-texto">
                                            <span style="color: rgb(34, 34, 34); font-family: arial, sans-serif; font-size: 12.8000001907349px; font-style: normal; font-variant: normal; font-weight: bold; letter-spacing: normal; line-height: normal; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; display: inline !important; float: none; background-color: rgb(255, 255, 255);">Atenção!</span> O comando abaixo deve ser utilizado somente para <span style="color: rgb(34, 34, 34); font-family: arial, sans-serif; font-size: 12.8000001907349px; font-style: normal; font-variant: normal; font-weight: bold; letter-spacing: normal; line-height: normal; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; display: inline !important; float: none; background-color: rgb(255, 255, 255);">processos que já foram 
                                emitidos, ou estão sendo tramitados pelo ERP</span> e que não 
                                devem aparecer para andamento no novo sistema VISA.

                                        </div>
                                        <dx:ASPxHyperLink ID="hlRemProc" runat="server" ClientInstanceName="hlRemProc" Text="Remover processo das telas de análise de documentação e fiscalização" OnLoad="hlRemProc_Load">
                                            <ClientSideEvents Click="function(s, e) {
	popupRemProc.Show();
	popupAndamento.UpdatePosition();
}" />
                                        </dx:ASPxHyperLink>

                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>

                            <dx:ASPxCallback ID="cbRevProc" runat="server" ClientInstanceName="cbRevProc" OnCallback="cbRevProc_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
	popupRemProc.Hide();
	cbpProcVisa.PerformCallback();
	popupAndamento.UpdatePosition();
	gridPrincipal.PerformCallback();
}" />
                            </dx:ASPxCallback>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupRemProc" DefaultButton="btnSim" runat="server" Theme="MetropolisBlue" Width="400px" HeaderText="Você tem certeza?" ClientInstanceName="popupRemProc" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server" Font-Strikeout="False">
                <div align="center">
                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Atenção, este comando deve ser utilizado somente para processos que já foram emitidos, ou estão sendo tramitados pelo ERP e que não devem aparecer para andamento no novo sistema VISA, isso removera o processo de análises de documentação e  da fiscalização, você tem certeza que deseja fazer isto?" Theme="MetropolisBlue">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <dx:ASPxButton Style="margin: 5px" ID="btnSimRev" runat="server" AutoPostBack="False" Text="Sim" Theme="MetropolisBlue" Width="70px">
                        <ClientSideEvents Click="function(s, e) {
	cbRevProc.PerformCallback();
}" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="btnNaoRev" runat="server" AutoPostBack="False" Text="Não" Theme="MetropolisBlue" Width="70px">
                        <ClientSideEvents Click="function(s, e) {
	popupRemProc.Hide();
}" />
                    </dx:ASPxButton>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popcIncBaixaRespTecnicos" runat="server"
        ClientInstanceName="popcIncBaixaRespTecnicos" EnableHotTrack="False"
        HeaderText="Inclusão/Baixa de responsáveis técnicos" Modal="True"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        Width="725px">
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                <dx:ASPxGridView ID="gridIncBaixaRespTecnico" runat="server"
                    ClientInstanceName="gridIncBaixaRespTecnico"
                    OnCustomCallback="gridIncBaixaRespTecnico_CustomCallback" Width="100%"
                    AutoGenerateColumns="False" KeyFieldName="ID"
                    OnDetailRowExpandedChanged="gridIncBaixaRespTecnico_DetailRowExpandedChanged">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="ID" Visible="False"
                            VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de emissão" FieldName="DATA_EMISSAO"
                            VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de petição" FieldName="DATA_PETICAO"
                            VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Tipo" FieldName="TIPO"
                            VisibleIndex="6" Width="90px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Alvará/Exercicio" FieldName="ALVARA_EXERCICIO"
                            VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Processo/Exercício"
                            FieldName="PROCESSO_EXERCICIO" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="SITUACAO"
                            VisibleIndex="5" Width="100px">
                            <PropertiesComboBox Spacing="0">
                                <Items>
                                    <dx:ListEditItem Text="Pendente" Value="0" />
                                    <dx:ListEditItem Text="Aprovado" Value="1" />
                                    <dx:ListEditItem Text="Reprovado" Value="2" />
                                </Items>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                    </Columns>
                    <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True"
                        ColumnResizeMode="NextColumn" />
                    <SettingsDetail ShowDetailRow="True" AllowOnlyOneMasterRowExpanded="True" />
                    <Styles>
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                    <Templates>
                        <DetailRow>
                            <dx:ASPxGridView ID="gridRespTecnico" runat="server"
                                AutoGenerateColumns="False"
                                DataSourceID="fsdsRespTecnicos" KeyFieldName="ID"
                                Width="100%">
                                <Styles>
                                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                    </Header>
                                    <LoadingPanel ImageSpacing="5px">
                                    </LoadingPanel>
                                </Styles>
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Id" FieldName="ID" Visible="False"
                                        VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="NOME" VisibleIndex="1"
                                        Width="400px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Nro conselho" FieldName="NRO_CONSELHO"
                                        VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <StylesPager>
                                    <PageNumber ForeColor="#3E4846">
                                    </PageNumber>
                                    <Summary ForeColor="#1E395B">
                                    </Summary>
                                </StylesPager>
                                <StylesEditors ButtonEditCellSpacing="0">
                                    <ProgressBar Height="21px">
                                    </ProgressBar>
                                </StylesEditors>
                            </dx:ASPxGridView>
                        </DetailRow>
                    </Templates>
                </dx:ASPxGridView>
                <cc1:FSqlDataSource ID="fsdsIncBaixaRespTecnicos" runat="server">
                </cc1:FSqlDataSource>
                <cc1:FSqlDataSource ID="fsdsRespTecnicos" runat="server">
                </cc1:FSqlDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popcResponsTecnicos" runat="server"
        ClientInstanceName="popcResponsTecnicos" EnableHotTrack="False" Modal="True"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        Width="800px" HeaderText="Responsáveis técnicos">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridResponsTecnicos" runat="server"
                    AutoGenerateColumns="False" Width="100%" ClientInstanceName="gridResponsTecnicos" OnCustomCallback="gridResponsTecnicos_CustomCallback" OnLoad="gridResponsTecnicos_Load">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nome"
                            FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1" Width="400px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nro conselho"
                            FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText EmptyDataRow="Não foram encontrados responsáveis técnicos para este processo" Title="Responsáveis técnicos" />
                    <Styles>
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
                <br />
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupImovel" runat="server" Theme="MetropolisBlue" Width="800px" ClientInstanceName="popupImovel" HeaderText="Imóveis" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" CloseAction="CloseButton" Modal="True">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gvImoveis" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvImoveis" OnCustomCallback="gvImoveis_CustomCallback" KeyFieldName="Id" OnLoad="gvImoveis_Load">
                    <ClientSideEvents EndCallback="function(s, e) {
	popupImovel.UpdatePosition();
}" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Ativo" ShowInCustomizationForm="True" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="EnderecoFisicoImovel" ReadOnly="True" ShowInCustomizationForm="True" VisibleIndex="2" Caption="Endereço">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AreaTributavelCartografia" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="MaterialPredominante" ShowInCustomizationForm="True" Visible="False" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Ocupacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="8">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PadraoAcabamento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="FracaoIdealCartografia" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AreaRealCartografia" ShowInCustomizationForm="True" Visible="False" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AnoUltimaReforma" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AnoCadastro" ShowInCustomizationForm="True" Visible="False" VisibleIndex="13">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ComplementoContribuinte" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="UnidadeAvaliacao" ShowInCustomizationForm="True" VisibleIndex="15" Caption="Unidade de avaliação">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Esquadrias" ShowInCustomizationForm="True" Visible="False" VisibleIndex="16">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Cobertura" ShowInCustomizationForm="True" Visible="False" VisibleIndex="17">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PinturaExterna" ShowInCustomizationForm="True" Visible="False" VisibleIndex="18">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="RevestimentoExterno" ShowInCustomizationForm="True" Visible="False" VisibleIndex="19">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Estrutura" ShowInCustomizationForm="True" Visible="False" VisibleIndex="20">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AreaConstruida" ShowInCustomizationForm="True" Visible="False" VisibleIndex="21">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="TipoUso" ShowInCustomizationForm="True" Visible="False" VisibleIndex="22">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Tipologia" ShowInCustomizationForm="True" VisibleIndex="23">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PavNumeroTotal" ShowInCustomizationForm="True" Visible="False" VisibleIndex="24">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PavNumeroUnidade" ShowInCustomizationForm="True" Visible="False" VisibleIndex="25">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="PavNumeroLocalizacaoUnid" ShowInCustomizationForm="True" Visible="False" VisibleIndex="26">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AnoConstrucao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="27">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumeroProjeto" ShowInCustomizationForm="True" Visible="False" VisibleIndex="28">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="AreaReal" ShowInCustomizationForm="True" Visible="False" VisibleIndex="29">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="FracaoIdeal" ShowInCustomizationForm="True" Visible="False" VisibleIndex="30">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Pontuacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="31">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumeroHidrometroSAMAE" ShowInCustomizationForm="True" Visible="False" VisibleIndex="32">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumeroContadorCELESC" ShowInCustomizationForm="True" Visible="False" VisibleIndex="33">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="StatusRecadastramento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="34">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumeroCadastroAnterior" ShowInCustomizationForm="True" Visible="False" VisibleIndex="35">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Localizacao" ShowInCustomizationForm="True" VisibleIndex="3" Caption="Localização">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="RegimeUtilizacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="36">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="LocalizacaoUnidadeLote" ShowInCustomizationForm="True" Visible="False" VisibleIndex="37">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Disposicao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="38">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="EstadoConservacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="39">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="SituacaoAvaliacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="40">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="DisplayCartografia" ReadOnly="True" ShowInCustomizationForm="True" Visible="False" VisibleIndex="41">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="42">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn Caption=" " ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="30px">
                        </dx:GridViewCommandColumn>
                    </Columns>
                    <SettingsBehavior AllowSelectSingleRowOnly="True" />
                    <Settings ShowTitlePanel="True" />
                    <SettingsText EmptyDataRow="Não foram encontrados imóveis para este processo" Title="Imóveis" />
                </dx:ASPxGridView>
                <br />
                <div align="center">
                    <dx:ASPxButton ID="ASPxButton2" runat="server" AutoPostBack="False" HorizontalAlign="Center" Text="Alterar" Theme="MetropolisBlue">
                        <ClientSideEvents Click="function(s, e) {
    MostrarFLoadingPanel();
	cbGravaImovel.PerformCallback();
}" />
                    </dx:ASPxButton>
                </div>
                <dx:ASPxCallback ID="cbGravaImovel" runat="server" OnCallback="cbGravaImovel_Callback" ClientInstanceName="cbGravaImovel">
                    <ClientSideEvents CallbackComplete="function(s, e) {    
	popupImovel.Hide();
    EsconderFLoadingPanel();
}" />
                </dx:ASPxCallback>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupConfCanc" DefaultButton="btnSim" runat="server" Theme="MetropolisBlue" Width="400px" HeaderText="Deseja cancelar o processo?" ClientInstanceName="popupConfCanc" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server" Font-Strikeout="False">
                <div align="center">
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Você tem certeza que deseja cancelar este processo?" Theme="MetropolisBlue">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <dx:ASPxMemo ID="memoCancProc" runat="server" Caption="Motivo" ClientInstanceName="memoCancProc" Height="71px" Theme="MetropolisBlue" Width="100%">
                        <CaptionSettings Position="Top" RequiredMark="" />
                        <ValidationSettings ValidationGroup="gpCancProc" Display="Dynamic">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </dx:ASPxMemo>
                    <br />
                    <br />
                    <dx:ASPxButton Style="margin: 5px" ID="btnSim" runat="server" AutoPostBack="False" Text="Sim" Theme="MetropolisBlue" Width="70px">
                        <ClientSideEvents Click="function(s, e) {
                                                     if (ASPxClientEdit.ValidateGroup('gpCancProc')) {
	                                                     cbCancelarProc.PerformCallback();
                                                     }
                                                 }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="btnNao" runat="server" AutoPostBack="False" Text="Não" Theme="MetropolisBlue" Width="70px">
                        <ClientSideEvents Click="function(s, e) {
	popupConfCanc.Hide();
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbCancelarProc" runat="server" ClientInstanceName="cbCancelarProc" OnCallback="cbCancelarProc_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupConfCanc.Hide();
}" />
                    </dx:ASPxCallback>

                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupTrocaTpProc" runat="server" HeaderText="Trocar o tipo do processo" Theme="MetropolisBlue" Width="750px" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="popupTrocaTpProc" Modal="True">
        <ClientSideEvents PopUp="function(s, e) {
	cbpTrocaTpProc.PerformCallback();
}" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpTrocaTpProc" runat="server" Width="100%" ClientInstanceName="cbpTrocaTpProc" OnCallback="cbpTrocaTpProc_Callback" Theme="MetropolisBlue">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxComboBox ID="comboNovoTipoProcesso" runat="server" Caption="Novo tipo de processo" Theme="MetropolisBlue">
                                <CaptionSettings HorizontalAlign="Center" VerticalAlign="Middle" />
                                <ValidationSettings ValidationGroup="gpTrocaTipoProc">
                                </ValidationSettings>
                            </dx:ASPxComboBox>
                            <br />
                            <dx:ASPxRadioButtonList ID="rblProcAntSelect" runat="server" EnableTheming="True" Theme="MetropolisBlue" RepeatDirection="Horizontal" Width="100%" ClientInstanceName="rblProcAntSelect">
                                <ClientSideEvents ValueChanged="function(s, e) {
	                                if(rblProcAntSelect.GetValue() == 1)
                                    {
                                        lbProcAnt.SetVisible(false);
                                        gvProcAtual.SetVisible(false);
                                        gvProcAnterior.SetVisible(true);
                                    }
                                    else
                                    {
                                        lbProcAnt.SetVisible(true);
                                        gvProcAtual.SetVisible(true);
                                        gvProcAnterior.SetVisible(false);
                                    }
}" />
                                <Items>
                                    <dx:ListEditItem Text="Processo vinculado" Selected="true" Value="0" />
                                    <dx:ListEditItem Text="Vincular um novo processo" Value="1" />
                                </Items>
                            </dx:ASPxRadioButtonList>
                            <br />
                            <dx:ASPxLabel ID="lbProcAnt" Width="100%" runat="server" Text="Este processo já esta vinculado ao processo, por conta do processo selecionado ser uma revalidação ou uma baixa. Caso queira selecionar outro processo, selecione a opção 'Vincular um novo processo'" ClientInstanceName="lbProcAnt">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxGridView ID="gvProcAtual" runat="server" Theme="MetropolisBlue" Width="100%" EnableRowsCache="false" AutoGenerateColumns="false" ClientInstanceName="gvProcAtual" OnBeforePerformDataSelect="gvProcAtual_BeforePerformDataSelect">
                                <SettingsBehavior AllowSelectSingleRowOnly="True" />
                                <Columns>
                                    <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="0" SelectAllCheckboxMode="Page" ShowSelectCheckbox="True">
                                    </dx:GridViewCommandColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="PROCESSO" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" ShowInCustomizationForm="True" Visible="False" UnboundType="String" VisibleIndex="6">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de validade" FieldName="DATA_VALIDADE" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="5">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de petição" FieldName="DATA_PETICAO" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="3">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de emissão" FieldName="DATA_EMISSAO" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="4">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Tipo do processo" FieldName="TIPO_PROCESSO" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                            </dx:ASPxGridView>
                            <br />
                            <dx:ASPxGridView ID="gvProcAnterior" EnableRowsCache="false" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="false" ClientInstanceName="gvProcAnterior" OnBeforePerformDataSelect="gvProcAnterior_BeforePerformDataSelect">
                                <Settings ShowTitlePanel="True" />
                                <SettingsBehavior AllowSelectSingleRowOnly="True" />
                                <SettingsText Title="Selecione o processo anterior" />
                                <Columns>
                                    <dx:GridViewCommandColumn ShowInCustomizationForm="True" VisibleIndex="0">
                                    </dx:GridViewCommandColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="PROCESSO" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="ID" FieldName="ID" ShowInCustomizationForm="True" Visible="False" UnboundType="String" VisibleIndex="6">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de validade" FieldName="DATA_VALIDADE" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="5">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de petição" FieldName="DATA_PETICAO" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="3">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Data de emissão" FieldName="DATA_EMISSAO" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="4">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Tipo do processo" FieldName="TIPO_PROCESSO" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                            </dx:ASPxGridView>
                            <br />
                            <dx:ASPxMemo ID="memoMotivo" runat="server" Caption="Motivo da mudança de tipo de processo" Height="71px" Theme="MetropolisBlue" Width="100%">
                                <CaptionSettings Position="Top" />
                                <ValidationSettings ValidationGroup="gpTrocaTipoProc">
                                </ValidationSettings>
                            </dx:ASPxMemo>
                            <br />
                            <div align="center">
                                <dx:ASPxButton ID="ASPxButton8" runat="server" Text="Trocar o tipo do processo" AutoPostBack="False" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="function(s, e) {
	if(ASPxClientEdit.ValidateGroup('gpTrocaTipoProc'))
    {
        cbTrocaTipoProc.PerformCallback();
    }
}" />
                                </dx:ASPxButton>
                                <dx:ASPxCallback ID="cbTrocaTipoProc" runat="server" ClientInstanceName="cbTrocaTipoProc" OnCallback="cbTrocaTipoProc_Callback">
                                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupTrocaTpProc.Hide();
	gridPrincipal.PerformCallback();
}" />
                                </dx:ASPxCallback>
                                <dx:ASPxHiddenField ID="hfListaTrocaProc" runat="server">
                                </dx:ASPxHiddenField>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popcLancamTaxas" runat="server" EnableHotTrack="False"
        HeaderText="Lançamento de taxas"
        ClientInstanceName="popcLancamTaxas" Modal="True"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        Width="1000px" Theme="MetropolisBlue">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridLancamentoTaxas" runat="server" Theme="MetropolisBlue" AutoGenerateColumns="False" KeyFieldName="Id" Width="100%" ClientInstanceName="gridLancamentoTaxas" OnCustomCallback="gridLancamentoTaxas_CustomCallback" OnLoad="gridLancamentoTaxas_Load">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Valor lançado (R$)"
                            FieldName="ValorLancamento" VisibleIndex="3" Width="180px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Exercicio" FieldName="Exercicio"
                            VisibleIndex="2" Width="90px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Caption="Lancamento" Width="90px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Valor atualizado (R$)" FieldName="ValorAtualizado"
                            VisibleIndex="4" Width="180px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Situação"
                            FieldName="LancSituacao" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataButtonEditColumn Caption=" " FieldName="Id" VisibleIndex="7" Width="16px">
                            <DataItemTemplate>
                                <dx:ASPxButton ID="btnImprimirBoleto" runat="server" AutoPostBack="false" OnClick="btnImprimirBoleto_Click" OnInit="btnImprimirBoleto_Init" RenderMode="Link" Theme="MetropolisBlue" UseSubmitBehavior="false">
                                    <Image IconID="print_print_16x16gray">
                                    </Image>
                                </dx:ASPxButton>
                            </DataItemTemplate>
                        </dx:GridViewDataButtonEditColumn>

                    </Columns>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText EmptyDataRow="Não foi encontrado lançamentos para este processo" Title="Lançamentos" />
                    <Styles>
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
                <br />
                <dx:ASPxGridView ID="gridMotivosDeCancelamentoTaxas" ClientInstanceName="gridMotivosDeCancelamentoTaxas" runat="server" Width="100%" Theme="MetropolisBlue" KeyFieldName="Id" DataSourceID="odsMotivosCancelamentosTaxas" AutoGenerateColumns="False">
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Histórico" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Operação" FieldName="Operacao" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Usuário" FieldName="Usuario.Nome" VisibleIndex="3" Width="125px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data" FieldName="DataLog" VisibleIndex="4" Width="70px">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                    </Columns>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsMotivosCancelamentosTaxas" runat="server" OnSelecting="odsMotivosCancelamentosTaxas_Selecting" DataObjectTypeName="FEESC.Model.CDL.Visa.VsVisaLogCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaLogPorIdProcessoCodTipoLog" TypeName="FEESC.Model.BLL.Visa.VsVisaLogBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="idProcesso" Type="Int32"></asp:Parameter>
                        <asp:Parameter Name="tipoLog" Type="Object"></asp:Parameter>
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupOcorrencias" Theme="MetropolisBlue" ClientInstanceName="popupOcorrencias" Width="1000px" Modal="true" HeaderText="Ocorrências" runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxGridView ID="gvFiscOcorrencias" runat="server" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvFiscOcorrencias" DataSourceID="odsOcorrenciaFisc">
                    <SettingsText Title="Fiscalizações por setor" />
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Observações" FieldName="Observacao" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" VisibleIndex="0" Width="125px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data de criação" FieldName="DataCriacao" ShowInCustomizationForm="True" VisibleIndex="1" Width="90px">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                    </Columns>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsOcorrenciaFisc" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalizacaoOcorrenciaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsOcorrenciaFisc_Selecting" SelectMethod="RetornaListaOcorrenPorIdProcesso" TypeName="FEESC.Model.BLL.Visa.FiscalizacaoOcorrenciaBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="idProcesso" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxHiddenField ID="hfIdFiscOcorrencias" ClientInstanceName="hfIdFiscOcorrencias" runat="server"></dx:ASPxHiddenField>
</asp:Content>
