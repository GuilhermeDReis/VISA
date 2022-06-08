<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AlvaraSanitario.aspx.cs" Inherits="Visa.Pages.Alvara.Alvara.AlvaraSanitario" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>










<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .linhahorizontal {
            margin: 0;
            padding: 0;
            height: 38px;
        }

            .linhahorizontal ul {
                list-style: none;
            }

            .linhahorizontal li {
                display: inline;
                padding: 0px;
                margin: 0;
                width: 215px;
                height: 20px;
            }

        .linha {
            float: left;
            width: 66px;
            height: 20px;
        }

        .botaoPesquisar {
            margin-top: 5px;
        }

        .style1 {
            height: 16px;
        }

        .style2 {
            height: 14px;
        }
    </style>
    <script>
        function apenasNumeros(evt) {
            // Apenas números
            var charCode;
            if (window.event) { // IE
                charCode = evt.keyCode;
            } else if (evt.which) { // Safari 4, Firefox 3.0.4
                charCode = evt.which
            }
            //if (charcode == 17 || charcode == 86) {
            //    return true;
            //}
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            return true;
        }

    </script>

    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%"
        HeaderText="Filtros">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxRadioButton ID="radButCpfCnpj" runat="server" Text="CPF/CNPJ"
                                Checked="True" ClientInstanceName="radButCpfCnpj" GroupName="filtroCpfProcesso">
                                <ClientSideEvents CheckedChanged="function(s, e) {
	if(s.GetChecked()){
		tbxProcesso.SetEnabled(false);
		tbxCpfCnpj.SetEnabled(true);
		checkBoxAlvarasVigentes.SetEnabled(true);
	}
}" />
                            </dx:ASPxRadioButton>
                        </td>
                        <td>
                            <dx:ASPxRadioButton ID="radButProcesso" runat="server" Text="Processo"
                                ClientInstanceName="radButProcesso" GroupName="filtroCpfProcesso">
                                <ClientSideEvents CheckedChanged="function(s, e) {
	if(s.GetChecked()){
		tbxProcesso.SetEnabled(true);
		tbxCpfCnpj.SetEnabled(false);
		checkBoxAlvarasVigentes.SetEnabled(false);
	}
}" />
                            </dx:ASPxRadioButton>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="style1">
                            <dx:ASPxLabel ID="lblCpfCnpj" runat="server" Text="CPF/CNPJ"
                                ClientInstanceName="lblCpfCnpj">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxTextBox ID="tbxCpfCnpj" runat="server" Height="22px" Width="175px"
                                ClientInstanceName="tbxCpfCnpj" onkeypress="return apenasNumeros(event);"
                                MaxLength="14">
                                <%--<ClientSideEvents KeyPress="function(s, e) {
	                                if (event.keyCode &lt; 48 || event.keyCode &gt; 57) 
	                                {
	                                    event.keyCode = 0;
	                                }
                                }"/>--%>
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxCheckBox ID="checkBoxAlvarasVigentes" runat="server"
                                CheckState="Unchecked" Text="Somente alvarás vigentes"
                                ClientInstanceName="checkBoxAlvarasVigentes">
                            </dx:ASPxCheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="style2">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td class="style1">
                            <dx:ASPxLabel ID="lblProcesso" runat="server" Text="Processo"
                                ClientInstanceName="lblProcesso">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxTextBox ID="tbxProcesso" runat="server" Width="170px"
                                ClientInstanceName="tbxProcesso" ClientEnabled="False">
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="botaoPesquisar">
                                <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Pesquisar" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
									gridPrincipal.PerformCallback();
                                }" />
                                </cc1:FButton>
                            </div>
                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <div>
        <dx:ASPxGridView ID="gridPrincipal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False"
            KeyFieldName="Id" ClientInstanceName="gridPrincipal"
            OnDetailRowExpandedChanged="gridPrincipal_DetailRowExpandedChanged"
            OnCustomUnboundColumnData="gridPrincipal_CustomUnboundColumnData"
            OnCustomCallback="gridPrincipal_CustomCallback">
            <Templates>
                <DetailRow>
                    <dx:ASPxGridView ID="gridAto" runat="server" AutoGenerateColumns="False"
                        Caption="Atos do alvará"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" DataSourceID="odsAlvaraSanitarioAto"
                        KeyFieldName="Id" Width="100%">
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                        </Styles>
                        <ImagesFilterControl>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </ImagesFilterControl>
                        <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanelOnStatusBar>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <Columns>
                            <dx:GridViewDataComboBoxColumn FieldName="Status" VisibleIndex="2">
                                <PropertiesComboBox Spacing="0">
                                    <Items>
                                        <dx:ListEditItem Text="Ativo" Value="1" />
                                        <dx:ListEditItem Text="Ativo - Adicionado pelo Fiscal" Value="2" />
                                        <dx:ListEditItem Text="Inativo - Removido pelo Fiscal" Value="3" />
                                    </Items>
                                </PropertiesComboBox>
                            </dx:GridViewDataComboBoxColumn>
                            <dx:GridViewDataTextColumn FieldName="Qtde" VisibleIndex="4"
                                Caption="Quantidade">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Ato" FieldName="Ato.Descricao"
                                VisibleIndex="1" Width="280px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo"
                                VisibleIndex="0" Width="170px">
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
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Ações disponíveis para este alvará:"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Font-Bold="True">
                    </dx:ASPxLabel>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1"
                        Text="Visualizar responsáveis técnicos">
                        <ClientSideEvents Click="function(s, e) {
	popcResponsTecnicos.SetVisible(true);
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1"
                        Text="Visualizar lançamento de taxas">
                        <ClientSideEvents Click="function(s, e) {
	popcLancamTaxas.SetVisible(true);
}" />
                    </cc1:FHyperLink>
                    <br />
                    <div>
                        <cc1:FHyperLink Cursor="hand" ID="hlBaixaRespTecnLegado" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" ForeColor="#3390E1"
                            Text="Baixa de responsável técnico (legado)">
                            <ClientSideEvents Click="function(s, e) {
	popcBaixaRespTecnLegado.SetVisible(true);
}" />
                        </cc1:FHyperLink>
                    </div>
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Imprimir alvará">
                        <ClientSideEvents Click="function(s, e) {
	callbackImprimir.PerformCallback();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink ID="FHyperLink6" runat="server"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue"
                        Text="Corrigir imóvel do alvará sanitário"
                        Cursor="hand" ForeColor="#3390E1">
                        <ClientSideEvents Click="function(s, e) {
	popupImovel.Show();
	gvImoveis.PerformCallback();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink ID="FHyperLink5" runat="server"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue"
                        Text="Visualizar processos de inclusão/baixa de responsáveis técnicos"
                        Cursor="hand" ForeColor="#3390E1">
                        <ClientSideEvents Click="function(s, e) {
	popcIncBaixaRespTecnicos.SetVisible(true);
	gridIncBaixaRespTecnico.PerformCallback();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink ID="FHyperLink7" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Cancelar processo">
                        <ClientSideEvents Click="function(s, e) {
	popcIncBaixaRespTecnicos.SetVisible(true);
	gridIncBaixaRespTecnico.PerformCallback();
}" />
                    </cc1:FHyperLink>
                    <dx:ASPxCallback ID="callbackImprimir" runat="server"
                        ClientInstanceName="callbackImprimir" OnCallback="callbackImprimir_Callback">
                    </dx:ASPxCallback>
                    <br />
                    <dx:ASPxPopupControl ID="popcResponsTecnicos" runat="server"
                        ClientInstanceName="popcResponsTecnicos"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" EnableHotTrack="False" Modal="True"
                        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="400px" HeaderText="Responsáveis técnicos">
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <ContentCollection>
                            <dx:PopupControlContentControl runat="server">
                                <dx:ASPxGridView ID="gridResponsTecnicos" runat="server"
                                    AutoGenerateColumns="False"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" DataSourceID="odsResponsTecnicos" Width="100%">
                                    <Columns>
                                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Nome"
                                            FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1" Width="200px">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Nro conselho"
                                            FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="2">
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanelOnStatusBar>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </Images>
                                    <ImagesFilterControl>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </ImagesFilterControl>
                                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue">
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
                    <dx:ASPxPopupControl ID="popcLancamTaxas" runat="server"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" EnableHotTrack="False"
                        HeaderText="Lançamento de taxas"
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        ClientInstanceName="popcLancamTaxas" Modal="True"
                        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
                        Width="750px">
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <ContentCollection>
                            <dx:PopupControlContentControl runat="server">
                                <dx:ASPxGridView ID="gridLancamentoTaxas" runat="server"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" AutoGenerateColumns="False"
                                    DataSourceID="odsAlvaraSanitarioLancam" KeyFieldName="Id" Width="100%">
                                    <Columns>
                                        <dx:GridViewDataTextColumn Caption="Valor lançado (R$)"
                                            FieldName="Lancamento.ValorLancamento" VisibleIndex="3" Width="180px">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Exercicio" FieldName="Lancamento.Exercicio"
                                            VisibleIndex="2" Width="90px">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Lancamento" FieldName="Lancamento.Id"
                                            VisibleIndex="1" Width="90px">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Valor atualizado (R$)"
                                            FieldName="Lancamento.ValorAtualizado" VisibleIndex="4" Width="180px">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Situação"
                                            FieldName="Lancamento.LancSituacao" VisibleIndex="5">
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanelOnStatusBar>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </Images>
                                    <ImagesFilterControl>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </ImagesFilterControl>
                                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue">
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
                    <dx:ASPxPopupControl ID="popcBaixaRespTecnLegado" runat="server"
                        ClientInstanceName="popcBaixaRespTecnLegado"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" EnableHotTrack="False"
                        HeaderText="Baixa de responsáveis técnicos (legado)" Modal="True"
                        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="400px">
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <ContentCollection>
                            <dx:PopupControlContentControl runat="server">
                                <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" DataSourceID="odsBaixaResponTecnLegado"
                                    KeyFieldName="Id" Width="100%">
                                    <Columns>
                                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Nro conselho"
                                            FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="2">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataTextColumn Caption="Nome"
                                            FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1" Width="200px">
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanelOnStatusBar>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </Images>
                                    <ImagesFilterControl>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </ImagesFilterControl>
                                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue">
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
                        <LoadingPanelStyle ImageSpacing="5px">
                        </LoadingPanelStyle>
                    </dx:ASPxPopupControl>
                    <br />
                </DetailRow>
                <TitlePanel>
                    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Aviso" Modal="True"
                        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="302px">
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <ContentCollection>
                            <dx:PopupControlContentControl runat="server">
                                <dx:ASPxLabel ID="ASPxLabelAviso" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="ASPxLabel">
                                </dx:ASPxLabel>
                            </dx:PopupControlContentControl>
                        </ContentCollection>
                        <LoadingPanelStyle ImageSpacing="5px">
                        </LoadingPanelStyle>
                    </dx:ASPxPopupControl>
                    <dx:ASPxLabel ID="lbTitulo" runat="server" Text="Título" OnInit="lbTitulo_Init">
                    </dx:ASPxLabel>
                </TitlePanel>
            </Templates>
            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" ColumnResizeMode="NextColumn" />
            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                </Header>
                <LoadingPanel ImageSpacing="5px">
                </LoadingPanel>
            </Styles>
            <ImagesFilterControl>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </ImagesFilterControl>
            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanelOnStatusBar>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </Images>
            <SettingsText Title="Título" />
            <ClientSideEvents DetailRowExpanding="function(s,e){hfId.Set('visibleIndex', e.visibleIndex);}" EndCallback="function(s, e) {

}" />
            <Columns>
                <dx:GridViewDataCheckColumn FieldName="AlvaraSanitarioAtual" Visible="False"
                    VisibleIndex="2">
                </dx:GridViewDataCheckColumn>
                <dx:GridViewDataComboBoxColumn FieldName="Ativo" Visible="False"
                    VisibleIndex="16" Width="65px">
                    <PropertiesComboBox Spacing="0">
                        <Items>
                            <dx:ListEditItem Text="Sim" Value="S" />
                        </Items>
                    </PropertiesComboBox>
                </dx:GridViewDataComboBoxColumn>
                <dx:GridViewDataTextColumn FieldName="NumeroAlvara" VisibleIndex="3"
                    Width="115px" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataCheckColumn FieldName="DocumentacaoEntregue" Visible="False"
                    VisibleIndex="11">
                </dx:GridViewDataCheckColumn>
                <dx:GridViewDataCheckColumn FieldName="ProjetoAprovado" Visible="False"
                    VisibleIndex="12">
                </dx:GridViewDataCheckColumn>
                <dx:GridViewDataDateColumn Caption="Data de Validade" FieldName="DataValidade"
                    VisibleIndex="15" Width="120px">
                    <PropertiesDateEdit Spacing="0">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataTextColumn FieldName="Exercicio" VisibleIndex="4" Width="80px"
                    Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataDateColumn Caption="Data de Emissão" FieldName="DataEmissao"
                    VisibleIndex="14" Width="120px">
                    <PropertiesDateEdit Spacing="0">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataDateColumn Caption="Data de Petição" FieldName="DataPeticao"
                    VisibleIndex="13" Width="145px">
                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy HH:mm:ss" Spacing="0">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataTextColumn FieldName="Obs" Visible="False" VisibleIndex="20">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="NroAlvaraAno" ReadOnly="True"
                    Visible="False" VisibleIndex="21">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="RazaoSocial" VisibleIndex="26"
                    Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="IdBairro" Visible="False"
                    VisibleIndex="27">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="IdLogradouro" Visible="False"
                    VisibleIndex="18">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="NumeroParede" Visible="False"
                    VisibleIndex="17">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="DescricaoLogradouro" Visible="False"
                    VisibleIndex="25">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="EhCovs" Visible="False" VisibleIndex="24">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataCheckColumn FieldName="DocumentacaoPendente" Visible="False"
                    VisibleIndex="23">
                </dx:GridViewDataCheckColumn>
                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="22">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="CPF/CNPJ"
                    FieldName="Pessoa.CpfCnpjFormatado" VisibleIndex="5" Width="135px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="CMC" FieldName="Pessoa.Cmc"
                    VisibleIndex="6" Width="60px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Nome" FieldName="Pessoa.Nome"
                    VisibleIndex="7" Width="170px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Situação Pessoa"
                    FieldName="Pessoa.Situacao" VisibleIndex="8" Width="125px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo.Numero"
                    VisibleIndex="9" Width="85px" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataComboBoxColumn Caption="Status" FieldName="Status"
                    VisibleIndex="19" Width="50px">
                    <PropertiesComboBox Spacing="0">
                        <Items>
                            <dx:ListEditItem Text="Aguardando pagamento" Value="1" />
                            <dx:ListEditItem Text="Pagamento realizado" Value="2" />
                            <dx:ListEditItem Text="Em Fiscalização" Value="3" />
                            <dx:ListEditItem Text="Fiscalizado" Value="21" />
                            <dx:ListEditItem Text="Aguardar complementação" Value="22" />
                            <dx:ListEditItem Text="Enviado para o Servidor" Value="29" />
                            <dx:ListEditItem Text="Fiscalizado" Value="31" />
                            <dx:ListEditItem Text="Aguardando complementação" Value="32" />
                            <dx:ListEditItem Text="Fiscalização Encerrada" Value="99" />
                        </Items>
                    </PropertiesComboBox>
                </dx:GridViewDataComboBoxColumn>
                <dx:GridViewDataTextColumn Caption="Número Alvará"
                    FieldName="NroAlvaraExercicio" UnboundType="String" VisibleIndex="0"
                    Width="125px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Processo" FieldName="ProcessoExe"
                    UnboundType="String" VisibleIndex="10" Width="85px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Tipo" FieldName="TipoProcesso.Nome"
                    VisibleIndex="1">
                </dx:GridViewDataTextColumn>
            </Columns>
            <StylesPager>
                <PageNumber ForeColor="#3E4846">
                </PageNumber>
                <Summary ForeColor="#1E395B">
                </Summary>
            </StylesPager>
            <Settings ShowTitlePanel="True" ShowFilterRow="True" />
            <StylesEditors ButtonEditCellSpacing="0">
                <ProgressBar Height="21px">
                </ProgressBar>
            </StylesEditors>
            <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        </dx:ASPxGridView>
        <dx:ASPxPopupControl ID="popcIncBaixaRespTecnicos" runat="server"
            ClientInstanceName="popcIncBaixaRespTecnicos"
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False"
            HeaderText="Inclusão/Baixa de responsáveis técnicos" Modal="True"
            PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="725px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                    <dx:ASPxGridView ID="gridIncBaixaRespTecnico" runat="server"
                        ClientInstanceName="gridIncBaixaRespTecnico"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" DataSourceID="fsdsIncBaixaRespTecnicos"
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
                        <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanelOnStatusBar>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </Images>
                        <ImagesFilterControl>
                            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                            </LoadingPanel>
                        </ImagesFilterControl>
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue">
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
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" DataSourceID="fsdsRespTecnicos" KeyFieldName="ID"
                                    Width="100%">
                                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue">
                                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                        </Header>
                                        <LoadingPanel ImageSpacing="5px">
                                        </LoadingPanel>
                                    </Styles>
                                    <ImagesFilterControl>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </ImagesFilterControl>
                                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanelOnStatusBar>
                                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                        </LoadingPanel>
                                    </Images>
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
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupCancProc" DefaultButton="btnSim" runat="server" Theme="Office2010Blue" Width="400px" HeaderText="Deseja cancelar o processo?" ClientInstanceName="popupCancProc" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server" Font-Strikeout="False">
                    <div align="center">
                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Você tem certeza que deseja cancelar este processo?" Theme="Office2010Blue">
                        </dx:ASPxLabel>
                        <br />
                        <br />
                        <dx:ASPxButton Style="margin: 5px" ID="btnSim" runat="server" AutoPostBack="False" Text="Sim" Theme="Office2010Blue" Width="70px">
                            <ClientSideEvents Click="function(s, e) {
	cbCancelarProc.PerformCallback();
}" />
                        </dx:ASPxButton>
                        <dx:ASPxButton ID="btnNao" runat="server" AutoPostBack="False" Text="Não" Theme="Office2010Blue" Width="70px">
                        </dx:ASPxButton>
                        <dx:ASPxCallback ID="cbCancelarProc" runat="server" ClientInstanceName="cbCancelarProc" OnCallback="cbCancelarProc_Callback">
                        </dx:ASPxCallback>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupImovel" runat="server" Theme="Office2010Blue" Width="800px" ClientInstanceName="popupImovel" HeaderText="Imóveis" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" CloseAction="CloseButton" Modal="True">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxGridView ID="gvImoveis" runat="server" Theme="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvImoveis" DataSourceID="odsImoveis" OnCustomCallback="gvImoveis_CustomCallback" KeyFieldName="Id">
                        <ClientSideEvents EndCallback="function(s, e) {
	popupImovel.UpdatePosition();
}" />
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Ativo" ShowInCustomizationForm="True" VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="EnderecoFisicoImovel" ReadOnly="True" ShowInCustomizationForm="True" VisibleIndex="2" Caption="Endereço">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="AreaTributavelCartografia" ShowInCustomizationForm="True" Visible="False" VisibleIndex="5">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="MaterialPredominante" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Ocupacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="7">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="PadraoAcabamento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="8">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="FracaoIdealCartografia" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="AreaRealCartografia" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="AnoUltimaReforma" ShowInCustomizationForm="True" Visible="False" VisibleIndex="11">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="AnoCadastro" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="ComplementoContribuinte" ShowInCustomizationForm="True" Visible="False" VisibleIndex="13">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="UnidadeAvaliacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Esquadrias" ShowInCustomizationForm="True" Visible="False" VisibleIndex="15">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Cobertura" ShowInCustomizationForm="True" Visible="False" VisibleIndex="16">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="PinturaExterna" ShowInCustomizationForm="True" Visible="False" VisibleIndex="17">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="RevestimentoExterno" ShowInCustomizationForm="True" Visible="False" VisibleIndex="18">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Estrutura" ShowInCustomizationForm="True" Visible="False" VisibleIndex="19">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="AreaConstruida" ShowInCustomizationForm="True" Visible="False" VisibleIndex="20">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="TipoUso" ShowInCustomizationForm="True" Visible="False" VisibleIndex="21">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Tipologia" ShowInCustomizationForm="True" Visible="False" VisibleIndex="22">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="PavNumeroTotal" ShowInCustomizationForm="True" Visible="False" VisibleIndex="23">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="PavNumeroUnidade" ShowInCustomizationForm="True" Visible="False" VisibleIndex="24">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="PavNumeroLocalizacaoUnid" ShowInCustomizationForm="True" Visible="False" VisibleIndex="25">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="AnoConstrucao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="26">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="NumeroProjeto" ShowInCustomizationForm="True" Visible="False" VisibleIndex="27">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="AreaReal" ShowInCustomizationForm="True" Visible="False" VisibleIndex="28">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="FracaoIdeal" ShowInCustomizationForm="True" Visible="False" VisibleIndex="29">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Pontuacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="30">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="NumeroHidrometroSAMAE" ShowInCustomizationForm="True" Visible="False" VisibleIndex="31">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="NumeroContadorCELESC" ShowInCustomizationForm="True" Visible="False" VisibleIndex="32">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="StatusRecadastramento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="33">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="NumeroCadastroAnterior" ShowInCustomizationForm="True" Visible="False" VisibleIndex="34">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Localizacao" ShowInCustomizationForm="True" VisibleIndex="3" Caption="Localização">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="RegimeUtilizacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="35">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="LocalizacaoUnidadeLote" ShowInCustomizationForm="True" Visible="False" VisibleIndex="36">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Disposicao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="37">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="EstadoConservacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="38">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="SituacaoAvaliacao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="39">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="DisplayCartografia" ReadOnly="True" ShowInCustomizationForm="True" Visible="False" VisibleIndex="40">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="41">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn Caption=" " ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="30px">
                            </dx:GridViewCommandColumn>
                        </Columns>
                        <SettingsBehavior AllowSelectSingleRowOnly="True" />
                    </dx:ASPxGridView>
                    <asp:ObjectDataSource ID="odsImoveis" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaImoveisPessoaJ" TypeName="FEESC.Model.BLL.Siatu.ViImovelUnidadeBLL" OnSelecting="odsImoveis_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="idPessoa" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <br />
                    <div align="center">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" HorizontalAlign="Center" Text="Alterar" Theme="Office2010Blue">
                            <ClientSideEvents Click="function(s, e) {
	cbGravaImovel.PerformCallback();
}" />
                        </dx:ASPxButton>
                    </div>
                    <dx:ASPxCallback ID="cbGravaImovel" runat="server" OnCallback="cbGravaImovel_Callback" ClientInstanceName="cbGravaImovel">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupImovel.Hide();
}" />
                    </dx:ASPxCallback>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <asp:ObjectDataSource ID="odsAlvaraSanitarioAto" runat="server"
            OnSelecting="odsAlvaraSanitarioAto_Selecting"
            SelectMethod="RetornaAtosAlvaraDoAlvara"
            TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioAtoBLL">
            <SelectParameters>
                <asp:Parameter Name="idAlvara" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="odsResponsTecnicos" runat="server"
            OnSelecting="odsResponsTecnicos_Selecting"
            SelectMethod="RetornaTecnicosPorAlvara"
            TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioTecnicoBLL">
            <SelectParameters>
                <asp:Parameter Name="idAlvara" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="odsAlvaraSanitarioLancam" runat="server"
            OnSelecting="odsAlvaraSanitarioLancam_Selecting"
            SelectMethod="RetornaLancamentosPorAlvara"
            TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioLancamentoBLL">
            <SelectParameters>
                <asp:Parameter Name="idAlvara" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="odsBaixaResponTecnLegado" runat="server"
            OnSelecting="odsBaixaResponTecnLegado_Selecting"
            SelectMethod="retornaResponTecnicoPorAlvara"
            TypeName="FEESC.Model.BLL.AlvaraBaixaRespTecnicoBLL">
            <SelectParameters>
                <asp:Parameter Name="idAlvara" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <cc1:FSqlDataSource ID="fsdsIncBaixaRespTecnicos" runat="server">
        </cc1:FSqlDataSource>
        <cc1:FSqlDataSource ID="fsdsRespTecnicos" runat="server">
        </cc1:FSqlDataSource>
        <dx:ASPxHiddenField ID="hfId" runat="server" ClientInstanceName="hfId">
        </dx:ASPxHiddenField>
    </div>
</asp:Content>
