<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="EmissaoAlvara.aspx.cs" Inherits="Visa.Pages.Alvara.EmissaoMultAlvara.EmissaoAlvara" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../../UserControl/Generico/Display/UcAlerta.ascx" TagName="UcAlerta"
    TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript" language="javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.11.1/jquery.min.js"></script>
    <script type="text/javascript">
        var unitPriceColumnVisible = true;

        function SetUnitPriceColumnVisibility(visible) {
            unitPriceColumnVisible = visible;

            var disp = visible ? 'table-cell' : 'none';
            document.getElementsByClassName("td.unitPriceColumn").style.display = disp;
        }

        function RestoreUnitPriceColumnVisibility() {
            SetUnitPriceColumnVisibility(unitPriceColumnVisible);
        }

        //Event handlers
        function gvProducts_Init(s, e) {
            RestoreUnitPriceColumnVisibility();
        }

        function gvProducts_EndCallback(s, e) {
            RestoreUnitPriceColumnVisibility();
        }

        function cbUnitPrice_Init(s, e) {
            s.SetValue(unitPriceColumnVisible);
        }

        function cbUnitPrice_CheckedChanged(s, e) {
            SetUnitPriceColumnVisibility(s.GetValue());
        }

        function AddNewStyleRule() {
            $("td.unitPriceColumn").css("display", "none");
        }

    </script>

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

        td.unitPriceColumn {
            display: table-cell;
        }

        .botaoPesquisar {
            margin-top: 5px;
        }

        a {
            cursor: pointer;
        }

        .auto-style1 {
            height: 15px;
        }
    </style>
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" HeaderText="Filtros">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
                <dx:ASPxRadioButtonList ID="rbpFiltros" runat="server" ClientInstanceName="rbpFiltros"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    RepeatColumns="2" RepeatDirection="Horizontal" SelectedIndex="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    ValueType="System.Int32" Width="550px">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="Aguardando Deferimento do Setor Administrativo"
                            Value="0" />
                        <dx:ListEditItem Text="Aguardando Emissão" Value="1" />
                        <dx:ListEditItem Text="Aguardando Assinatura" Value="2" />
                        <dx:ListEditItem Text="Aguardando Retirada" Value="3" />
                    </Items>
                    <Border BorderStyle="None" />
                </dx:ASPxRadioButtonList>
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="lbDe" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="De:" ClientInstanceName="lbDe" ClientEnabled="False">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="dtInicio" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                ClientInstanceName="dtInicio" ClientEnabled="False">
                                <CalendarProperties>
                                    <HeaderStyle Spacing="1px" />
                                </CalendarProperties>
                                <ButtonStyle Width="13px">
                                </ButtonStyle>
                            </dx:ASPxDateEdit>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="lbAte" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Até:" ClientInstanceName="lbAte" ClientEnabled="False">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="dtFim" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                ClientInstanceName="dtFim" ClientEnabled="False">
                                <CalendarProperties>
                                    <HeaderStyle Spacing="1px" />
                                </CalendarProperties>
                                <ButtonStyle Width="13px">
                                </ButtonStyle>
                            </dx:ASPxDateEdit>
                        </td>
                    </tr>
                </table>
                <dx:ASPxCheckBox ID="cbAlvPagos" runat="server" CheckState="Unchecked" ClientInstanceName="cbAlvPagos" ClientVisible="False" Text="Somente alvarás pagos" Theme="Office2010Blue">
                </dx:ASPxCheckBox>
                <br />
                <div class="botaoPesquisar">
                    <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Pesquisar" AutoPostBack="False">
                        <ClientSideEvents Click="function(s, e) {
	gridPrincipal.PerformCallback();
	gridPrincipal.CollapseDetailRow(hfId.Get('visibleIndex'));
	menuPrint.GetItemByName('btnMultAssinatura').SetEnabled(false);
	menuPrint.GetItemByName('btnMultPrint').SetEnabled(false);

}" />
                    </cc1:FButton>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxMenu ID="menuPrint" runat="server" EnableTheming="True" Theme="Office2010Blue" ClientInstanceName="menuPrint" ClientVisible="False">
        <ClientSideEvents ItemClick="function(s, e) {
	if(e.item.name == 'btnMultPrint' &amp;&amp; gridPrincipal.GetSelectedRowCount() &gt;= 1)
		cbMultPrint.PerformCallback();

	if(e.item.name == 'btnMultAssinatura' &amp;&amp; gridPrincipal.GetSelectedRowCount() &gt;= 1)
		cbMultAssinaturas.PerformCallback();

}" />
        <Items>
            <dx:MenuItem Name="btnMultPrint" Text="Emitir Alvarás Selecionados" ClientEnabled="False">
                <Image IconID="print_printviapdf_16x16" ToolTip="Emitir Alvarás Selecionados">
                </Image>
            </dx:MenuItem>
            <dx:MenuItem Name="btnMultAssinatura" Text="Preencher Data de Assinatura " ClientEnabled="False">
                <Image IconID="edit_edit_16x16">
                </Image>
            </dx:MenuItem>
        </Items>
    </dx:ASPxMenu>

    <dx:ASPxCallback ID="cbMultPrint" runat="server" ClientInstanceName="cbMultPrint" OnCallback="cbMultPrint_Callback">
        <ClientSideEvents CallbackComplete="function(s, e) {
	gridPrincipal.PerformCallback();
}" />
    </dx:ASPxCallback>

    <dx:ASPxCallback ID="cbMultAssinaturas" runat="server" OnCallback="cbMultAssinaturas_Callback" ClientInstanceName="cbMultAssinaturas">
        <ClientSideEvents CallbackComplete="function(s, e) {
	gridPrincipal.PerformCallback();
}" />
    </dx:ASPxCallback>

    <div>
        <dx:ASPxGridView ID="gridPrincipal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Width="100%" DataSourceID="FSqlDataSource1" KeyFieldName="ID_PROCESSO"
            ClientInstanceName="gridPrincipal" OnDetailRowExpandedChanged="gridPrincipal_DetailRowExpandedChanged"
            AutoGenerateColumns="False"
            OnCustomCallback="gridPrincipal_CustomCallback"
            OnCustomUnboundColumnData="gridPrincipal_CustomUnboundColumnData">
            <Templates>
                <DetailRow>
                    <uc1:UcAlerta ID="alerta" runat="server" Visible="False" />
                    <br />
                    <dx:ASPxGridView ID="gvSubPrincipal" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" OnCustomUnboundColumnData="gvSubPrincipal_CustomUnboundColumnData"
                        ClientInstanceName="gvSubPrincipal" KeyFieldName="Id" OnCustomCallback="gvSubPrincipal_CustomCallback" OnLoad="gvSubPrincipal_Load">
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
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="ID" Visible="False" VisibleIndex="0">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" VisibleIndex="2"
                                Width="40px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Valor Lançado" FieldName="ValorLancamento"
                                Name="ValLanc" UnboundType="String" VisibleIndex="3">
                                <PropertiesTextEdit>
                                    <Style HorizontalAlign="Right">
                                        </Style>
                                </PropertiesTextEdit>
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Valor Atualizado" FieldName="ValorAtualizado"
                                Name="ValAtu" UnboundType="String" VisibleIndex="4">
                                <PropertiesTextEdit>
                                    <Style HorizontalAlign="Right">
                                        </Style>
                                </PropertiesTextEdit>
                                <CellStyle HorizontalAlign="Right">
                                </CellStyle>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Situação" FieldName="LancSituacao"
                                VisibleIndex="5">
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
                    <asp:ObjectDataSource ID="odsSubPrincipal" runat="server" SelectMethod="RetornaLancamentosPorProcesso"
                        TypeName="FEESC.Model.BLL.Siatu.LancamentoBLL" OnSelecting="odsSubPrincipal_Selecting" DataObjectTypeName="FEESC.Model.CDL.Siatu.LancamentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" UpdateMethod="Update">
                        <SelectParameters>
                            <asp:Parameter Name="idProcesso" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Ações disponíveis para este alvará :"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Font-Bold="True">
                    </dx:ASPxLabel>
                    <br />
                    <div>
                        <cc1:FHyperLink Cursor="hand" ID="hlEmitir" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                            CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Emitir alvará" ClientInstanceName="hlEmitir"
                            ClientVisible="False" Font-Bold="True" OnLoad="hlEmitir_Load">
                            <ClientSideEvents Click="function(s, e) {
	cbEmitirAlvara.PerformCallback();
}" />
                        </cc1:FHyperLink>
                    </div>
                    <div>
                        <cc1:FHyperLink ID="hlAnalise" runat="server" ClientInstanceName="hlAnalise" ClientVisible="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Análises da fiscalização" Font-Bold="True">
                            <ClientSideEvents Click="function(s, e) {
	popupAnalise.Show();
	gvFiscSetor.PerformCallback();
}" />
                        </cc1:FHyperLink>
                    </div>
                    <div>
                        <cc1:FHyperLink ID="hlAssinar" runat="server" ClientInstanceName="hlAssinar" ClientVisible="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Preencher data da assinatura" Font-Bold="True">
                            <ClientSideEvents Click="function(s, e) {
	cbPreencheData.PerformCallback();
}"
                                Init="function(s, e) {
	if(rbpFiltros.GetValue() == 2)
		hlAssinar.SetClientVisible(true);
}" />
                        </cc1:FHyperLink>
                    </div>
                    <div>
                        <cc1:FHyperLink ID="hlRetirar" runat="server" ClientInstanceName="hlRetirar" ClientVisible="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Preencher data da retirada" Font-Bold="True">
                            <ClientSideEvents Click="function(s, e) {
	popupRetirada.Show();
}"
                                Init="function(s, e) {
		if(rbpFiltros.GetValue() == 3)
		   hlRetirar.SetClientVisible(true);
}" />
                        </cc1:FHyperLink>
                    </div>
                    <cc1:FHyperLink ID="hlAtos0" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Editar observação do alvará">
                        <ClientSideEvents Click="function(s, e) {
	cbPanelObsAlv.PerformCallback();
	popupObsAlv.Show();
}" />
                    </cc1:FHyperLink>

                    <br />

                    <cc1:FHyperLink Cursor="hand" ID="hlAtos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Visualizar atos do alvará">
                        <ClientSideEvents Click="function(s, e) {
	gvAtos.PerformCallback();
	popupAtos.Show();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="hlTecnicos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Visualizar técnicos do alvará">
                        <ClientSideEvents Click="function(s, e) {
	gvTecnicos.PerformCallback();
	popupTecnicos.Show();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <div>
                        <cc1:FHyperLink ID="hlAtosLanc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Gerar lançamentos dos atos" ClientVisible="False">
                            <ClientSideEvents Click="function(s, e) {
	gvAtosLanc.PerformCallback();
	popupGerarLanc.Show();
}" />
                        </cc1:FHyperLink>
                    </div>
                    <cc1:FHyperLink ID="hlDados" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        Style="cursor: pointer;" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1"
                        Text="Visualizar dados para contato">
                        <ClientSideEvents Click="function(s, e) {
	gvDadosContato.PerformCallback();
	popupDadosContato.Show();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink ID="hlDataVal" runat="server" ClientInstanceName="hlDataVal" ClientVisible="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Alterar data de validade">
                        <ClientSideEvents Click="function(s, e) {
	popupAlteraValidade.PerformCallback();
	popupAlteraValidade.Show();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <dx:ASPxLoadingPanel ID="ldEmissao" runat="server" ClientInstanceName="ldEmissao"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        HorizontalAlign="Center" ImageSpacing="5px" Modal="True" VerticalAlign="Middle">
                        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </Image>
                    </dx:ASPxLoadingPanel>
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
            <SettingsBehavior ColumnResizeMode="NextColumn" FilterRowMode="OnClick" />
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
	if(rbpFiltros.GetValue() == 2 || rbpFiltros.GetValue() == 1)
		menuPrint.SetClientVisible(true);
	else
		menuPrint.SetClientVisible(false);
}"
                SelectionChanged="function(s, e) {
	if(gridPrincipal.GetSelectedRowCount() &gt;= 1) 
	{
		if(menuPrint.GetItemByName('btnMultPrint').GetEnabled() == false)
		{		
			gridPrincipal.PerformCallback('ColSelect');

			if(rbpFiltros.GetValue() == 2)
				menuPrint.GetItemByName('btnMultAssinatura').SetEnabled(true);

			menuPrint.GetItemByName('btnMultPrint').SetEnabled(true);
		}
	}
	else
	{
		gridPrincipal.PerformCallback();
		menuPrint.GetItemByName('btnMultAssinatura').SetEnabled(false);
		menuPrint.GetItemByName('btnMultPrint').SetEnabled(false);
	}
}" />
            <Columns>
                <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="13">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID" VisibleIndex="14" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Processo" FieldName="PROCESSO" VisibleIndex="2" Width="120px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Alvará" FieldName="NUMERO_ALVARA" VisibleIndex="7"
                    Width="90px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" VisibleIndex="4"
                    Width="140px" Name="CpfCnpj" UnboundType="String">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="CMC" FieldName="Pessoa.Cmc" VisibleIndex="6"
                    Width="60px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataComboBoxColumn Caption="Tipo do processo" FieldName="ID_TIPO_PROCESSO" VisibleIndex="3" Width="220px">
                    <PropertiesComboBox ValueType="System.Int32">
                        <Items>
                            <dx:ListEditItem Text="Inicial" Value="2" />
                            <dx:ListEditItem Text="Revalidação" Value="3" />
                            <dx:ListEditItem Text="Inclusão de Responsável Técnico" Value="10" />
                            <dx:ListEditItem Text="Baixa de Responsável Técnico" Value="42" />
                            <dx:ListEditItem Text="Segunda Via" Value="123" />
                            <dx:ListEditItem Text="Baixa de Alvará Sanitário" Value="7" />
                            <dx:ListEditItem Text="Inclusão de atividade" Value="61" />
                        </Items>
                    </PropertiesComboBox>
                </dx:GridViewDataComboBoxColumn>
                <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="RAZAO_SOCIAL" VisibleIndex="5">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataDateColumn Caption="Data Petição" FieldName="DATA_PETICAO" VisibleIndex="8"
                    Width="86px">
                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" Spacing="0" UseMaskBehavior="True">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataTextColumn FieldName="ID_INCLUSAO" Visible="False"
                    VisibleIndex="19">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_BAIXA" Visible="False"
                    VisibleIndex="20">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="DATA_ASSINATURA" VisibleIndex="17" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="DATA_RETIRADA" Visible="False"
                    VisibleIndex="18">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_CONTROLE" Visible="False"
                    VisibleIndex="16">
                </dx:GridViewDataTextColumn>
                <dx:GridViewCommandColumn ShowApplyFilterButton="True" VisibleIndex="22" Width="60px">
                </dx:GridViewCommandColumn>
                <dx:GridViewCommandColumn Name="Select" ShowSelectCheckbox="True" VisibleIndex="1" Width="35px">
                    <HeaderStyle CssClass="unitPriceColumn" />
                    <CellStyle CssClass="unitPriceColumn" />
                    <FooterCellStyle CssClass="unitPriceColumn" />
                    <GroupFooterCellStyle CssClass="unitPriceColumn" />
                </dx:GridViewCommandColumn>
                <dx:GridViewDataDateColumn Caption="Data de Emissão" FieldName="DATA_EMISSAO" VisibleIndex="10" Width="110px">
                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataDateColumn Caption="Data de validade do alvará" FieldName="DATA_VALIDADE" VisibleIndex="12">
                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataTextColumn FieldName="ID_INCLUSAO_ATIV" Visible="False" VisibleIndex="21">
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
        <dx:ASPxHiddenField ID="hfId" runat="server" ClientInstanceName="hfId">
        </dx:ASPxHiddenField>
        <dx:ASPxCallback ID="cbEmitirAlvara" runat="server" ClientInstanceName="cbEmitirAlvara"
                        OnCallback="cbEmitirAlvara_Callback">
            <ClientSideEvents EndCallback="function(s, e) {
    ldEmissao.Hide();
}"
                            BeginCallback="function(s, e) {
	ldEmissao.Show();
}" />
        </dx:ASPxCallback>
        <dx:ASPxCallback ID="cbPreencheData" runat="server"
                        ClientInstanceName="cbPreencheData" OnCallback="cbPreencheData_Callback">
            <ClientSideEvents BeginCallback="function(s, e) {
	ldEmissao.Show();
}"
                            EndCallback="function(s, e) {
	ldEmissao.Hide();
	gridPrincipal.PerformCallback();
}" CallbackComplete="function(s, e) {
		gridPrincipal.PerformCallback();
}" />
        </dx:ASPxCallback>
        <cc1:FSqlDataSource ID="FSqlDataSource1" runat="server" ProviderName="System.Data.OracleClient">
        </cc1:FSqlDataSource>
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
        <dx:ASPxPopupControl ID="popupAlteraValidade" runat="server" Theme="Office2010Blue" Width="450px" ClientInstanceName="popupAlteraValidade" HeaderText="Alterar data de validade" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" OnWindowCallback="popupAlteraValidade_WindowCallback">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <table width="80%" align="center">
                        <tr>
                            <td width="40px">
                                <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Data:" Theme="Office2010Blue" Width="50px">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxDateEdit ID="dtDataValidade" runat="server" Theme="Office2010Blue" ClientInstanceName="dtDataValidade" Width="100%">
                                </dx:ASPxDateEdit>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2" align="center">
                                <div>
                                    <dx:ASPxButton ID="ASPxButton3" runat="server" AutoPostBack="False" Text="Alterar" Theme="Office2010Blue">
                                        <ClientSideEvents Click="function(s, e) {
	cbAlteraValidade.PerformCallback();
}" />
                                    </dx:ASPxButton>
                                    <dx:ASPxCallback ID="cbAlteraValidade" runat="server" ClientInstanceName="cbAlteraValidade" OnCallback="cbAlteraValidade_Callback">
                                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupAlteraValidade.Hide();
}" />
                                    </dx:ASPxCallback>
                                </div>
                            </td>
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupObsAlv" runat="server" Theme="Office2010Blue" Width="800px" ClientInstanceName="popupObsAlv" HeaderText="Observação do alvará sanitário" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Observação:" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                    <dx:ASPxCallbackPanel ID="cbPanelObsAlv" runat="server" DefaultButton="btnObsAlv" Width="100%" ClientInstanceName="cbPanelObsAlv" OnCallback="cbPanelObsAlv_Callback">
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <dx:ASPxMemo ID="memoObsAlv" runat="server" ClientInstanceName="memoObsAlv" Height="71px" Theme="Office2010Blue" Width="100%">
                                </dx:ASPxMemo>
                                <br />
                                <div align="center">
                                    <dx:ASPxButton ID="btnObsAlv" runat="server" AutoPostBack="False" Text="Gravar" Theme="Office2010Blue" ClientInstanceName="btnObsAlv">
                                        <ClientSideEvents Click="function(s, e) {
	cbObsAlv.PerformCallback();
	popupObsAlv.Hide();
}" />
                                    </dx:ASPxButton>
                                </div>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>

                    <dx:ASPxCallback ID="cbObsAlv" runat="server" ClientInstanceName="cbObsAlv" OnCallback="cbObsAlv_Callback">
                    </dx:ASPxCallback>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupGerarLanc" runat="server" Width="800px" ClientInstanceName="popupGerarLanc" HeaderText="Gerar Lançamento" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="True" Theme="Office2010Blue">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxGridView ID="gvAtosLanc" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvAtosLanc" DataSourceID="odsAtosLanc" Width="100%" KeyFieldName="Id" OnCustomCallback="gvAtosLanc_CustomCallback" OnCustomUnboundColumnData="gvAtosLanc_CustomUnboundColumnData" Theme="Office2010Blue">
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
                    <asp:ObjectDataSource ID="odsAtosLanc" runat="server" OnSelecting="odsAtosLanc_Selecting" SelectMethod="RetornaAtosAtivosDoAlvara" TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioAtoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.AlvaraSanitarioAtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" UpdateMethod="Update">
                        <SelectParameters>
                            <asp:Parameter Name="idAlv" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <br />
                    <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" Text="Gerar Lançamento" EnableTheming="True" Theme="Office2010Blue">
                        <ClientSideEvents Click="function(s, e) {
                            popupExerc.Show();
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbGeraLancamento" runat="server" ClientInstanceName="cbGeraLancamento" OnCallback="cbGeraLancamento_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupGerarLanc.Hide();
	popupExerc.Hide();
	gvSubPrincipal.PerformCallback();
}" />
                    </dx:ASPxCallback>
                    <dx:ASPxPopupControl ID="popupExerc" runat="server" Theme="Office2010Blue" Width="400px" ClientInstanceName="popupExerc" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" HeaderText="Gerar lançamento">
                        <ContentCollection>
                            <dx:PopupControlContentControl runat="server">
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Escolha o exercício do lançamento:">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxSpinEdit ID="spExerc" runat="server" Number="0" Theme="Office2010Blue">
                                            </dx:ASPxSpinEdit>
                                        </td>
                                    </tr>
                                </table>
                                <div align="center">
                                    <dx:ASPxButton ID="ASPxButton2" runat="server" Text="Gerar" AutoPostBack="False" Theme="Office2010Blue" Height="20px" Width="61px">
                                            <ClientSideEvents Click="function(s, e) {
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
        <dx:ASPxPopupControl ID="popupRetirada" runat="server" Theme="Office2010Blue" Width="515px" ClientInstanceName="popupRetirada" HeaderText="Concluir Retirada" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Nome da pessoa que retirou o alvára sanitário: " Theme="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxTextBox ID="tbNomeRet" runat="server" Theme="Office2010Blue" Width="170px">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="GroupRet">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style1">
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Data em que a pessoa retirou o alvára sanitário: " Theme="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxDateEdit ID="dtDataRet" runat="server" Theme="Office2010Blue" EditFormat="DateTime">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="GroupRet">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxDateEdit>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <div style="width: 100%; text-align: center;">
                        <dx:ASPxButton ID="btnGravaRet" runat="server" Text="Gravar" AutoPostBack="False" HorizontalAlign="Center" Theme="Office2010Blue" VerticalAlign="Middle" ValidationGroup="GroupRet">
                            <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('GroupRet'))
    {
		cbGravarRet.PerformCallback();
	}
}" />
                        </dx:ASPxButton>
                        <dx:ASPxCallback ID="cbGravarRet" runat="server" ClientInstanceName="cbGravarRet" OnCallback="cbGravarRet_Callback">
                            <ClientSideEvents CallbackComplete="function(s, e) {
	popupRetirada.Hide();
    gridPrincipal.PerformCallback();
}"
                                EndCallback="function(s, e) {
	popupRetirada.Hide();
    gridPrincipal.PerformCallback();
}" />
                        </dx:ASPxCallback>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupTecnicos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px" ClientInstanceName="popupTecnicos" HeaderText="Responsáveis Técnicos"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxGridView ID="gvTecnicos" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvTecnicos"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        DataSourceID="odsTecnicos" Width="100%" KeyFieldName="Id" OnCustomCallback="gvTecnicos_CustomCallback"
                        EnableRowsCache="False">
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Nome" FieldName="Pessoa.Nome" VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="Pessoa.CpfCnpjFormatado"
                                VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Conselho Técnico" FieldName="ConselhoTecnico"
                                VisibleIndex="3">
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
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                    <asp:ObjectDataSource ID="odsTecnicos" runat="server" SelectMethod="RetornaRespTecAnalise"
                        OnSelecting="odsTecnicos_Selecting" TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL">
                        <SelectParameters>
                            <asp:Parameter Name="id_analise" Type="Int32" />
                            <asp:Parameter Name="tp_analise" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupObs" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px" ClientInstanceName="popupObs" HeaderText="Observação" Modal="True"
            PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxLabel ID="ASPxLabel6" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Observação:">
                    </dx:ASPxLabel>
                    <dx:ASPxCallbackPanel ID="cbpMemo" runat="server" ClientInstanceName="cbpMemo" OnCallback="cbpMemo_Callback"
                        Width="100%">
                        <PanelCollection>
                            <dx:PanelContent runat="server">
                                <dx:ASPxMemo ID="memoObsRep" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Height="71px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="100%">
                                </dx:ASPxMemo>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                    <br />
                    <dx:ASPxButton ID="btnGravarObs" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Gravar">
                        <ClientSideEvents Click="function(s, e) {
	cbGravarObs.PerformCallback();
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbGravarObs" runat="server" ClientInstanceName="cbGravarObs"
                        OnCallback="cbGravarObs_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupObs.Hide();
	gvFiscSetor.PerformCallback();
	ldObs.Hide();
}"
                            BeginCallback="function(s, e) {
	ldObs.Show();
}" />
                    </dx:ASPxCallback>
                    <dx:ASPxLoadingPanel ID="ldObs" runat="server" ClientInstanceName="ldObs" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ImageSpacing="5px" Modal="True">
                        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </Image>
                    </dx:ASPxLoadingPanel>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupAnalise" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px" ClientInstanceName="popupAnalise" HeaderText="Análises da fiscalização"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxGridView ID="gvFiscSetor" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvFiscSetor"
                        DataSourceID="odsFiscSetor" OnCustomCallback="gvFiscSetor_CustomCallback" KeyFieldName="Id">
                        <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfAnalises.Set('visibleIndex', e.visibleIndex);
}"
                            CustomButtonClick="function(s, e) {
	hfAnalises.Set('visibleIndex', e.visibleIndex);

	if(e.buttonID == 'btnAprov')
	{
		cbAprovar.PerformCallback();
	}
	else if(e.buttonID == 'btnRepro')
	{
		popupObs.Show();
		cbpMemo.PerformCallback();
	}
}" />
                        <Columns>
                            <dx:GridViewCommandColumn ShowClearFilterButton="true" VisibleIndex="9">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="btnAprov" Text="Aprovar">
                                    </dx:GridViewCommandColumnCustomButton>
                                    <dx:GridViewCommandColumnCustomButton ID="btnRepro" Text="Reprovar">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataDateColumn FieldName="DataInclusão" VisibleIndex="0" Caption="Data de Inclusão"
                                Width="80px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataDateColumn FieldName="DataConclusao" VisibleIndex="1" Caption="Data de Conclusão"
                                Width="80px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataComboBoxColumn Caption="Status" FieldName="Status" VisibleIndex="3">
                                <PropertiesComboBox Spacing="0" ValueType="System.Int32">
                                    <Items>
                                        <dx:ListEditItem Text="Aguardando envio para fiscal" Value="0" />
                                        <dx:ListEditItem Text="Enviado para o fiscal" Value="1" />
                                        <dx:ListEditItem Text="Aguardando aprovação do coordenador" Value="2" />
                                        <dx:ListEditItem Text="Deferido pelo coordenador" Value="3" />
                                        <dx:ListEditItem Text="Indeferido pelo coordenador" Value="4" />
                                        <dx:ListEditItem Text="Deferido pelo setor administrativo" Value="5" />
                                        <dx:ListEditItem Text="Indeferido pelo setor administrativo" Value="6" />
                                    </Items>
                                </PropertiesComboBox>
                            </dx:GridViewDataComboBoxColumn>
                            <dx:GridViewDataTextColumn FieldName="Observacao" VisibleIndex="4" Visible="False">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Parecer" VisibleIndex="5" Visible="False">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn FieldName="DataParecer" VisibleIndex="6" Caption="Data do Parecer"
                                Width="80px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataDateColumn FieldName="DataDeferimento" VisibleIndex="7" Caption="Data do Deferimento"
                                Width="80px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="false" VisibleIndex="8">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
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
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Fiscal:">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lbFiscalPar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" OnInit="lbFiscalPar_Init">
                                            </dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Deferimento do fiscal:">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>
                                            <dx:ASPxLabel ID="lbDefFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" OnInit="lbDefFisc_Init">
                                            </dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                                <dx:ASPxLabel ID="ASPxLabel5" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Parecer do fiscal:">
                                </dx:ASPxLabel>
                                <dx:ASPxMemo ID="memoParecer" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Height="71px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="100%" ClientEnabled="False" ClientInstanceName="memoParecer" OnInit="memoParecer_Init">
                                </dx:ASPxMemo>
                            </DetailRow>
                        </Templates>
                    </dx:ASPxGridView>
                    <asp:ObjectDataSource ID="odsFiscSetor" runat="server" OnSelecting="odsFiscSetor_Selecting"
                        SelectMethod="RetornaFiscSetoresAtuaisDaFiscalizacao" TypeName="FEESC.Model.BLL.Visa.VsFiscalizacaoSetorBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idFisc" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <dx:ASPxHiddenField ID="hfAnalises" runat="server" ClientInstanceName="hfAnalises">
                    </dx:ASPxHiddenField>
                    <dx:ASPxCallback ID="cbAprovar" runat="server" ClientInstanceName="cbAprovar" OnCallback="cbAprovar_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	gvFiscSetor.PerformCallback();
	ldAnalise.Hide();
}"
                            BeginCallback="function(s, e) {
	ldAnalise.Show();
}" />
                    </dx:ASPxCallback>
                    <dx:ASPxLoadingPanel ID="ldAnalise" runat="server" ClientInstanceName="ldAnalise"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        ImageSpacing="5px" Modal="True">
                        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </Image>
                    </dx:ASPxLoadingPanel>
                    <br />
                    <dx:ASPxButton ID="btnIndefFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Concluir análise" ClientInstanceName="btnConcFisc" AutoPostBack="False"
                        Width="150px">
                        <ClientSideEvents Click="function(s, e) {
	cbConcAnalise.PerformCallback();
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbConcAnalise" runat="server" ClientInstanceName="cbConcAnalise"
                        OnCallback="cbConcAnalise_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupAnalise.Hide();
	gridPrincipal.PerformCallback();
	ldAnalise.Hide();
	gvFiscSetor.CollapseAll();
	gridPrincipal.CollapseAll();
}"
                            BeginCallback="function(s, e) {
	ldAnalise.Show();
}" />
                    </dx:ASPxCallback>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupDadosContato" runat="server" ClientInstanceName="popupDadosContato"
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
            EnableHotTrack="False" HeaderText="Dados para Contato" Modal="True" PopupHorizontalAlign="WindowCenter"
            PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl4" runat="server">
                    <dx:ASPxGridView ID="gvDadosContato" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvDadosContato"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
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
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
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
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
        <dx:ASPxPopupControl ID="popupAtos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px" ClientInstanceName="popupAtos" HeaderText="Atos do Alvará" Modal="True"
            PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxGridView ID="gvAtos" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" DataSourceID="odsAtos" Width="100%" ClientInstanceName="gvAtos"
                        OnCustomCallback="gvAtos_CustomCallback" EnableRowsCache="False" KeyFieldName="Id">
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="1" Width="60px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Quantidade" FieldName="Qtd" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="3" Width="50px">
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
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                    <asp:ObjectDataSource ID="odsAtos" runat="server" SelectMethod="RetornaAtosAtivosAlvara"
                        TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioAtoBLL" OnSelecting="odsAtos_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="idAlvaraSanitario" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
    </div>
</asp:Content>
