<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="FiscalizacaoCoordenador.aspx.cs" Inherits="Visa.Pages.Coordenacao.FiscalizacaoCoordenacao" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>












<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    &nbsp;<style type="text/css">
        a {
            cursor: pointer;
        }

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

        .dxgvControl_Office2010Blue, .dxgvDisabled_Office2010Blue {
            border: 1px solid #8ba0bc;
            font: 8pt Verdana;
            background-color: #e4effa;
            color: Black;
            cursor: default;
        }

        .dxgvTitlePanel_Office2010Blue, .dxgvTable_Office2010Blue caption {
            font-size: 8pt;
            font-weight: normal;
            padding: 3px 3px 5px;
            background-color: White;
            border: 0;
            border-collapse: separate !important;
            overflow: hidden;
            font: 8ptVerdana;
            color: Black;
            cursor: pointer;
            white-space: nowrap;
            padding: 5px6px;
            background-color: White;
        }

        .dxgvPagerTopPanel_Office2010Blue, .dxgvPagerBottomPanel_Office2010Blue {
            background: #e4effa;
        }

        .dxeBase {
            font-family: Tahoma;
            font-size: 9pt;
        }
    </style><script type="text/javascript">
        function OnGetRowValues(valores) {
            if (valores[0] != null || valores[1] != null) {
                hlAddAtos.SetClientVisible(false);
                btnGravarAtos.SetClientVisible(false);
            }
            else {
                hlAddAtos.SetClientVisible(true);
                btnGravarAtos.SetClientVisible(true);
            }
        }

        function GetAtoEdit(value) {
            hfIdAto.Set("idAto", value);
            popupAtosEdit.Show();
            cbpAtosEdit.PerformCallback();
        }
    </script><dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" HeaderText="Filtros">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
                <div class="botaoPesquisar">
                    <table>
                        <tr>
                            <td colspan="5">
                                <dx:ASPxRadioButtonList ID="rbpFiltros" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" RepeatColumns="2" RepeatDirection="Horizontal" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    ClientInstanceName="rbpFiltros" SelectedIndex="0" ValueType="System.Int32">
                                    <Items>
                                        <dx:ListEditItem Text="Processos aguardando envio para fiscais" Value="0" Selected="True" />
                                        <dx:ListEditItem Text="Processos aguardando deferimento do coordenador" Value="1" />
                                        <dx:ListEditItem Text="Processos enviados para fiscais" Value="2" />
                                        <dx:ListEditItem Text="Processos indeferidos pelo setor administrativo" Value="3" />
                                    </Items>
                                </dx:ASPxRadioButtonList>
                            </td>
                        </tr>
                        <%--<tr>
                            <td colspan="2">
                                <dx:ASPxCheckBox ID="cbFinalizados" runat="server" CheckState="Unchecked" ClientInstanceName="cbFinalizados"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Somente fiscalizações concluidas">
                                    <ClientSideEvents CheckedChanged="function(s, e) {
    lbDe.SetEnabled(cbFinalizados.GetChecked());
	dtInicio.SetEnabled(cbFinalizados.GetChecked());
	lbAte.SetEnabled(cbFinalizados.GetChecked());
	dtFim.SetEnabled(cbFinalizados.GetChecked());
	dtInicio.SetValue(null);
	dtFim.SetValue(null);
}" />
                                </dx:ASPxCheckBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style1">
                                <dx:ASPxLabel ID="lbDe" runat="server" ClientEnabled="False" ClientInstanceName="lbDe"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    Text="De:">
                                </dx:ASPxLabel>
                            </td>
                            <td class="style1">
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxDateEdit ID="dtInicio" runat="server" ClientEnabled="False" ClientInstanceName="dtInicio"
                                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                                Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="200px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </dx:ASPxDateEdit>
                                        </td>
                            </td>
                            <td class="style1">
                                <dx:ASPxLabel ID="lbAte" runat="server" ClientEnabled="False" ClientInstanceName="lbAte"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    Text="Até:">
                                </dx:ASPxLabel>
                            </td>
                            <td class="style1">
                                <dx:ASPxDateEdit ID="dtFim" runat="server" ClientEnabled="False" ClientInstanceName="dtFim"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="200px">
                                    <CalendarProperties>
                                        <HeaderStyle Spacing="1px" />
                                    </CalendarProperties>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </dx:ASPxDateEdit>
                            </td>
                        </tr>
                    </table>
                    </tr>--%>
                        <tr>
                            <td>
                                <cc1:FLabel ID="FLabel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Bairro:">
                                </cc1:FLabel>
                            </td>
                            <td>

                                <cc1:FComboBox ID="cbxBairros" runat="server" ClientInstanceName="cbxBairros" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" DataSourceID="odsBairros" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    TextField="Descricao" ValueField="Id" ValueType="System.Int32" Width="200px">
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </cc1:FComboBox>
                            </td>
                            <td>
                                <cc1:FButton ID="FButton1" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Limpar" UseSubmitBehavior="False">
                                    <ClientSideEvents Click="function(s,e){cbxBairros.SetSelectedIndex(-1);}" />
                                </cc1:FButton>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <cc1:FLabel ID="FLabel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Filtrar por setor: ">
                                </cc1:FLabel>
                            </td>
                            <td>
                                <cc1:FComboBox ID="cbxSetores" runat="server" ClientInstanceName="cbxSetores" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" DataSourceID="odsSetoresUsuario" SelectedIndex="0"
                                    Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" TextField="Descricao"
                                    ValueField="Id" ValueType="System.Int32" Width="200px">
                                    <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbxFiscal.PerformCallback();
	cbxFiscalEnc.PerformCallback();
	tkAtos.PerformCallback();
}" />
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </cc1:FComboBox>
                            </td>
                            <td align="right">

                                <dx:ASPxLabel ID="ASPxLabel16" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Fiscal:">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="cbxFiscal" runat="server" ClientInstanceName="cbxFiscal" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" DataSourceID="odsFiscal" OnCallback="cbxFiscal_Callback"
                                    Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" TextField="Fiscal"
                                    ValueField="Fiscal.Id" ValueType="System.Int32" Width="200px">
                                    <ClientSideEvents EndCallback="function(s, e) {
	cbxFiscal.SetSelectedIndex(-1);
}" />
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </dx:ASPxComboBox>
                            </td>
                            <td>
                                <dx:ASPxButton ID="btnFiscLimp" runat="server" AutoPostBack="False" ClientInstanceName="btnFiscLimp"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Limpar">
                                    <ClientSideEvents Click="function(s, e) {
	cbxFiscal.SetSelectedIndex(-1);
}" />
                                </dx:ASPxButton>
                            </td>


                        </tr>
                        <%--                    <tr>
                        <td colspan="2">
                            <dx:ASPxCheckBox ID="cbExistFiscal" runat="server" CheckState="Unchecked" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                ClientInstanceName="cbExistFiscal" Text="Somente não enviados para nenhum fiscal">
                                <ClientSideEvents CheckedChanged="function(s, e) {
	cbxFiscal.SetSelectedIndex(-1);
	cbxFiscal.SetEnabled(!cbExistFiscal.GetChecked());
	btnFiscLimp.SetEnabled(!cbExistFiscal.GetChecked());
}" Init="function(s, e) {
	cbxFiscal.SetEnabled(!cbExistFiscal.GetChecked());
	btnFiscLimp.SetEnabled(!cbExistFiscal.GetChecked());
}" />
                            </dx:ASPxCheckBox>
                        </td>
                    </tr>--%>
                        <tr>
                            <td align="left">
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Atos:"></dx:ASPxLabel>
                            </td>
                            <td colspan="5">
                                <dx:ASPxTokenBox ID="tkAtos" runat="server" ItemValueType="System.String" Width="100%" AllowCustomTokens="False" ClientInstanceName="tkAtos" DataSourceID="odsAtos" IncrementalFilteringMode="Contains" OnCallback="tkAtos_Callback" TextField="CodigoDesc" ValueField="Id" ValueSeparator=";"></dx:ASPxTokenBox>
                            </td>
                        </tr>
                        <tr>
                            <td>

                                <dx:ASPxLabel ID="ASPxLabel20" runat="server" Text="Data de encaminhamento: " Theme="Office2010Blue">
                                </dx:ASPxLabel>

                            </td>
                            <td>

                                <dx:ASPxDateEdit ID="dtInicioEnc" runat="server" Theme="Office2010Blue" Width="200px">
                                </dx:ASPxDateEdit>
                            </td>
                            <td align="right">
                                <dx:ASPxLabel ID="ASPxLabel21" runat="server" Text=" Até:" Theme="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxDateEdit ID="dtFimEnc" runat="server" Theme="Office2010Blue" Width="200px">
                                </dx:ASPxDateEdit>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Pesquisar" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	gridPrincipal.PerformCallback();
    gridPrincipal.CollapseDetailRow(hfId.Get('visibleIndex'));
	gridPrincipal.CollapseAllDetailRows();
}" />
                                </cc1:FButton>
                            </td>
                        </tr>
                    </table>
                    <asp:ObjectDataSource ID="odsSetoresUsuario" runat="server" OnSelecting="odsSetoresUsuario_Selecting"
                        SelectMethod="RetornaSetoresUsuarioVisa" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idUsuario" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsBairros" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.BairroBLL">
                        <SelectParameters>
                            <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsFiscal" runat="server" OnSelecting="odsFiscal_Selecting"
                        SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idSetor" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAtos_Selecting" SelectMethod="SelectAtosPorSetorVisaAlvara" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update">
                        <SelectParameters>
                            <asp:Parameter Name="idSetor" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxGridView ID="gridPrincipal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="FSqlDataSource1"
        KeyFieldName="ID" ClientInstanceName="gridPrincipal" OnDetailRowExpandedChanged="gridPrincipal_DetailRowExpandedChanged"
        OnCustomUnboundColumnData="gridPrincipal_CustomUnboundColumnData"
        OnCustomCallback="gridPrincipal_CustomCallback">
        <Templates>
            <DetailRow>
                <dx:ASPxLabel ID="lbSetores" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Text="Este alvará sanitário está sendo fiscalizado pelos seguintes setores: "
                    Font-Bold="True">
                </dx:ASPxLabel>
                <br />
                <div style="margin-bottom: 10px; margin-top: 10px;">
                    <dx:ASPxLabel ID="lbUserObs" runat="server" ClientVisible="False"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Usuário: ">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lbDataDef" runat="server" ClientVisible="False"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Data do deferimento: ">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lbObsDef" runat="server" ClientVisible="False"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Text="Observação:">
                    </dx:ASPxLabel>
                    <dx:ASPxMemo ID="memoObsDef" runat="server" ClientEnabled="False"
                        ClientVisible="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Height="71px"
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%">
                    </dx:ASPxMemo>
                </div>
                <div>
                    <dx:ASPxGridView ID="gvSubPrincipal" runat="server" AutoGenerateColumns="False" Caption="Ocorrências"
                        ClientInstanceName="gvSubPrincipal" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" DataSourceID="odsSubPrincipal" Width="100%">
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <AlternatingRow Wrap="False">
                            </AlternatingRow>
                            <Cell Wrap="False">
                            </Cell>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                            <CommandColumnItem Wrap="False">
                            </CommandColumnItem>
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
                        <ClientSideEvents CustomButtonClick="function(s, e) {
	if (e.buttonID == 'maisInformacao')
	{
		hfAutoInfra.Set('idInfracao',null);
		hfOcorren.Set('IdOcorrencia',null);
		hfAvisoVerb.Set('idAvisoVerb',null);
		hfAutoIntima.Set('idIntimacao',null);
		memoObsInfra.SetValue('');
		memoEnquadramento.SetValue('');
		memoAvisoVerbal.SetValue('');
		memoObs.SetValue('');
		dtInfra.SetValue(null);
		dtRetorno.SetValue(null);
		tbNumInfra.SetValue('');
		memoIntEnquadra.SetValue('');
		dtIntRetorno.SetValue(null);
		dtIntimacao.SetValue(null);
		tbNumInt.SetValue('');
		hfId.Set('vbIndex', e.visibleIndex);
		cbpOcorrencia.PerformCallback();
		popupAddOcorren.Show();
		hlAddAvisoVerbal.SetClientVisible(true);
		hlAddAutoInfra.SetClientVisible(true);
		hlAddAutoIntima.SetClientVisible(true);
	   	}
}" />
                        <Columns>
                            <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Observações" FieldName="Observacao" VisibleIndex="4"
                                Width="500px">
                                <EditCellStyle Wrap="False">
                                </EditCellStyle>
                                <CellStyle Wrap="False">
                                </CellStyle>
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Data de criação" FieldName="DataCriacao" VisibleIndex="1"
                                Width="140px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" VisibleIndex="0">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn ShowClearFilterButton="true" VisibleIndex="5" Width="120px">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="maisInformacao" Text="Mais Informações">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                        </Columns>
                        <StylesPager>
                            <PageNumber ForeColor="#3E4846">
                            </PageNumber>
                            <Summary ForeColor="#1E395B">
                            </Summary>
                        </StylesPager>
                        <Settings UseFixedTableLayout="True" />
                        <StylesEditors ButtonEditCellSpacing="0">
                            <ProgressBar Height="21px">
                            </ProgressBar>
                        </StylesEditors>
                    </dx:ASPxGridView>
                    <asp:ObjectDataSource ID="odsSubPrincipal" runat="server" OnSelecting="odsSubPrincipal_Selecting"
                        SelectMethod="RetornaListaOcorrenPorFiscalizacao" TypeName="FEESC.Model.BLL.Visa.FiscalizacaoOcorrenciaBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idFisc" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </div>
                <br />
                <div>
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Ações disponíveis para esta fiscalização"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Font-Bold="True">
                    </dx:ASPxLabel>
                </div>
                <div>
                    <dx:ASPxHyperLink ID="hlAnalisar" runat="server" ClientInstanceName="hlAnalisar"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Cursor="hand" ForeColor="#3390E1" Text="Analisar parecer do  fiscal"
                        ClientVisible="False" Font-Bold="True">
                        <ClientSideEvents Click="function(s, e) {
                    popupAnalisar.Show();
cbpParecer.PerformCallback();
gvFiscaisSetorParecer.PerformCallback();
}" />
                    </dx:ASPxHyperLink>
                </div>
                <div>
                    <dx:ASPxHyperLink ID="hlEncFisc" runat="server"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1"
                        Text="Encaminhar para fiscal/setor" ClientVisible="False" Font-Bold="True">
                        <ClientSideEvents Click="function(s, e) {
	gvListaFiscal.PerformCallback();
	popupEncFisc.Show();
}" />
                    </dx:ASPxHyperLink>
                </div>
                <div>
                    <dx:ASPxHyperLink ID="hlDevFisc" runat="server" ClientInstanceName="hlDevFisc" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Devolver fiscalização para o fiscal"
                        ClientVisible="False" Font-Bold="True">
                        <ClientSideEvents Click="function(s, e) {
	gvFiscaisSetor.PerformCallback();
	popupDevFisc.Show();
}" />
                    </dx:ASPxHyperLink>
                </div>
                <div>
                    <dx:ASPxHyperLink ID="hlVisFisc" runat="server" ClientVisible="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Visualizar fiscais da fiscalização" ClientInstanceName="hlVisFisc">
                        <ClientSideEvents Click="function(s, e) {
	gvListaFiscalFisc.PerformCallback();
	popupVisFisc.Show();
}" />
                    </dx:ASPxHyperLink>
                </div>

                <dx:ASPxHyperLink ID="hlAddOc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Adicionar ocorrência ">
                    <ClientSideEvents Click="function(s, e) {
	popupAddOcorren.Show();
	memoObsInfra.SetValue('');
	memoEnquadramento.SetValue('');
	memoAvisoVerbal.SetValue('');
	memoObs.SetValue('');
	dtInfra.SetValue(null);
	dtRetorno.SetValue(null);
	tbNumInfra.SetValue('');
	hfAutoInfra.Set('idInfracao',null);
	hfOcorren.Set('IdOcorrencia',null);
	hfAvisoVerb.Set('idAvisoVerb',null);
	hfAutoIntima.Set('idIntimacao',null);
	lbOcorrencia.SetClientVisible(false);
	hlAddAvisoVerbal.SetClientVisible(false);
	hlAddAutoInfra.SetClientVisible(false);
	hlAddAutoIntima.SetClientVisible(false);
	gvIrregularidades.PerformCallback();
	gvExigencia.PerformCallback();
	memoIntEnquadra.SetValue('');
	dtIntRetorno.SetValue(null);
	dtIntimacao.SetValue(null);
	tbNumInt.SetValue('');
}" />
                </dx:ASPxHyperLink>
                <br />
                <dx:ASPxHyperLink ID="hlVisAtos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Visualizar atos do alvará">
                    <ClientSideEvents Click="function(s, e) {
		gvAtosAlvara.PerformCallback();
		hfGridList.PerformCallback();
		popupAtosAlvara.Show();
}" />
                </dx:ASPxHyperLink>
                <br />
                <dx:ASPxHyperLink ID="hlVisualizaDoc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Visualizar documentos" ClientInstanceName="hlVisualizaDoc">
                    <ClientSideEvents Click="function(s, e) {
    gvDocumentos.PerformCallback();
	popupDocs.Show();
}" />
                </dx:ASPxHyperLink>
                <br />
                <dx:ASPxHyperLink ID="hlVisDados" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Visualizar dados do requerente e contador">
                    <ClientSideEvents Click="function(s, e) {
    gvDocumentos.PerformCallback();
	popupDocs.Show();
}" />
                </dx:ASPxHyperLink>

                <div>
                    <cc1:FHyperLink ID="FHyperLink9" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" OnInit="FHyperLink9_Init" Text="Visualizar atos da inclusão de atividade">
                        <ClientSideEvents Click="function(s,e){gvAtosInclusao.PerformCallback(); popupAtosInclusao.Show();}" />
                    </cc1:FHyperLink>
                </div>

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
        <SettingsBehavior AllowSelectByRowClick="True" ColumnResizeMode="NextColumn" FilterRowMode="OnClick" />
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
        <ClientSideEvents
            DetailRowExpanding="function(s,e){
hfId.Set('visibleIndex', e.visibleIndex);
hfId.Set('idFisc', s.GetRowKey(e.visibleIndex));
gridPrincipal.GetRowValues(e.visibleIndex, 'ID_BAIXA;ID_INCLUSAO', OnGetRowValues);}"
            SelectionChanged="function(s, e) {
	if(gridPrincipal.GetSelectedRowCount() &gt; 1 &amp;&amp; rbpFiltros.GetValue() == 1)
	{
		btnDefSelctItens.SetEnabled(true);
	}
	else
	{
		btnDefSelctItens.SetEnabled(false);	
	}
}"
            EndCallback="function(s, e) {

}" />
        <Columns>
            <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="26px">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="ID" VisibleIndex="10" Caption="Id" Visible="False">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn Caption="Data Criação" FieldName="DATA_CRIACAO" VisibleIndex="1"
                Width="136px">
                <PropertiesDateEdit DisplayFormatString="" Spacing="0">
                </PropertiesDateEdit>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn FieldName="PROCESSO" VisibleIndex="2" Caption="Processo"
                Width="78px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Alvará" FieldName="NUMERO_ALVARA" VisibleIndex="7"
                Width="78px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" VisibleIndex="4"
                Name="CpfCnpj" UnboundType="String" Width="130px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CMC" FieldName="CMC" VisibleIndex="6" Width="45px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataComboBoxColumn Caption="Tipo do processo" FieldName="ID_TIPO_PROCESSO" VisibleIndex="3" Width="202px">
                <PropertiesComboBox ValueType="System.Int32">
                    <Items>
                        <dx:ListEditItem Text="Inicial" Value="2" />
                        <dx:ListEditItem Text="Revalidação" Value="3" />
                        <dx:ListEditItem Text="Inclusão de Responsável Técnico" Value="10" />
                        <dx:ListEditItem Text="Baixa de Responsável Técnico" Value="42" />
                        <dx:ListEditItem Text="Inclusão de atividade" Value="61" />
                        <dx:ListEditItem Text="Baixa de Alvará Sanitário" Value="7" />
                    </Items>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>
            <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="RAZAO_SOCIAL" VisibleIndex="5" Width="250px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn Caption="Data de Petição" FieldName="DATA_PETICAO" VisibleIndex="9"
                Width="140px" Visible="False">
                <PropertiesDateEdit DisplayFormatString="" Spacing="0">
                </PropertiesDateEdit>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn FieldName="ID_ALVARA_SANITARIO" Visible="False" VisibleIndex="13"
                Name="ID_ALVARA_SANITARIO">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_BAIXA" Visible="False"
                VisibleIndex="11">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_INCLUSAO" Visible="False"
                VisibleIndex="12">
            </dx:GridViewDataTextColumn>
            <dx:GridViewCommandColumn ShowApplyFilterButton="True" VisibleIndex="15" Width="40px">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn Caption="Data de Encaminhamento" VisibleIndex="14" FieldName="Fiscais" Name="Fiscais" UnboundType="String">
                <DataItemTemplate>
                    <asp:Table ID="tbFiscalData" runat="server">
                    </asp:Table>
                </DataItemTemplate>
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
    <br />
    <dx:ASPxButton ID="btnDefSelctItens" runat="server" Text="Deferir fiscalizações selecionadas" Theme="Office2010Blue" AutoPostBack="False" ClientEnabled="False" ClientInstanceName="btnDefSelctItens">
        <ClientSideEvents Init="function(s, e) {
	if(gridPrincipal.GetSelectedRowCount() &gt; 1 &amp;&amp; rbpFiltros.GetValue() == 1)
	{
		btnDefSelctItens.SetEnabled(true);
	}
	else
	{
		btnDefSelctItens.SetEnabled(false);
	}
}"
            Click="function(s, e) {
	cbDefSelctItens.PerformCallback();
}" />
    </dx:ASPxButton>
    <br />
    <dx:ASPxCallback ID="cbDefSelctItens" runat="server" ClientInstanceName="cbDefSelctItens" OnCallback="cbDefSelctItens_Callback">
        <ClientSideEvents BeginCallback="function(s, e) {
	lpDefSectItens.Show();
}"
            CallbackComplete="function(s, e) {
	gridPrincipal.PerformCallback();
	btnDefSelctItens.SetEnabled(false);
	lpDefSectItens.Hide();
}" />
    </dx:ASPxCallback>
    <dx:ASPxLoadingPanel ID="lpDefSectItens" runat="server" ClientInstanceName="lpDefSectItens" HorizontalAlign="Center" Modal="True" Theme="Office2010Blue" VerticalAlign="Middle">
    </dx:ASPxLoadingPanel>
    <asp:ObjectDataSource ID="odsPrincipal" runat="server" SelectMethod="RetornaListaPorFiscal"
        TypeName="FEESC.Model.BLL.Visa.VsFiscalizacaoSetorBLL" OnSelecting="odsPrincipal_Selecting"></asp:ObjectDataSource>
    <dx:ASPxHiddenField ID="hfId" runat="server" ClientInstanceName="hfId">
    </dx:ASPxHiddenField>
    <cc1:FSqlDataSource ID="FSqlDataSource1" runat="server" ProviderName="System.Data.OracleClient">
    </cc1:FSqlDataSource>
    <dx:ASPxPopupControl ID="popupAtosInclusao" runat="server" ClientInstanceName="popupAtosInclusao"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" HeaderText="Atos da inclusão de atividade" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl6" runat="server">
                <dx:ASPxHyperLink ID="hlAddAtoEdit" runat="server" ClientInstanceName="hlAddAtoEdit" Text="Adicionar ato">
                    <ClientSideEvents Click="function(s, e) {
	hfIdAto.Clear();
    cbpAtosEdit.PerformCallback();
	popupAtosEdit.Show();
}" />
                </dx:ASPxHyperLink>
                <dx:ASPxGridView ID="gvAtosInclusao" runat="server" ClientInstanceName="gvAtosInclusao"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    Width="100%" AutoGenerateColumns="False" DataSourceID="odsAtosInclusao" OnCustomCallback="gvAtosInclusao_CustomCallback" OnCustomUnboundColumnData="gvAtosInclusao_CustomUnboundColumnData" KeyFieldName="Id">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
	if(e.buttonID == 'btnEditarEdit')
	{
		gvAtosInclusao.GetRowValues(e.visibleIndex, 'Id', GetAtoEdit);
	}
}" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="1"
                            Width="65px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Quantidade" ShowInCustomizationForm="True" VisibleIndex="5" Width="75px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="10" Width="150px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="btnInativarEdit" Text="Inativar">
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="btnAtivarEdit" Text="Ativar">
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="btnEditarEdit" Text="Editar">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Estado" FieldName="EstadoAto" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="9">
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
                <asp:ObjectDataSource ID="odsAtosInclusao" runat="server" OnSelecting="odsAtosInclusao_Selecting"
                    SelectMethod="RetornaItensPorInclusaoAtividade" TypeName="FEESC.Model.BLL.Visa.VsAlvaraInclusaoAtoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvaraInclusaoAtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="idInclusao" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <dx:ASPxPopupControl ID="popupAtosEdit" runat="server" Theme="Office2010Blue" HeaderText="Ato" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="popupAtosEdit" Modal="True">
                    <ContentCollection>
                        <dx:PopupControlContentControl runat="server">
                            <dx:ASPxCallbackPanel ID="cbpAtosEdit" runat="server" Width="100%" ClientInstanceName="cbpAtosEdit" OnCallback="cbpAtosEdit_Callback">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <table>
                                            <tr>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel22" runat="server" Text="Ato:" Theme="Office2010Blue">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td>
                                                    <dx:ASPxGridLookup ID="glAtosEdit" runat="server" AutoGenerateColumns="False" ClientInstanceName="glAtosEdit" DataSourceID="odsAtosEdit" EnableTheming="True" IncrementalFilteringMode="Contains" MultiTextSeparator="" TextFormatString="{0} - {1}" Theme="Office2010Blue" Width="250px" KeyFieldName="Id" OnLoad="glAtosEdit_Load">
                                                        <GridViewProperties>
                                                            <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                                            <SettingsPopup>
                                                                <CustomizationWindow Width="500px" />
                                                            </SettingsPopup>
                                                        </GridViewProperties>
                                                        <Columns>
                                                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="7">
                                                            </dx:GridViewDataTextColumn>
                                                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="8">
                                                            </dx:GridViewDataTextColumn>
                                                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="17">
                                                            </dx:GridViewDataTextColumn>
                                                        </Columns>
                                                    </dx:ASPxGridLookup>
                                                </td>
                                                <td>
                                                    <dx:ASPxLabel ID="ASPxLabel23" runat="server" Text="Quantidade:" Theme="Office2010Blue">
                                                    </dx:ASPxLabel>
                                                </td>
                                                <td>
                                                    <dx:ASPxSpinEdit ID="seQtdAto" runat="server" Number="0" Theme="Office2010Blue" Width="55px" ClientInstanceName="seQtdAto">
                                                    </dx:ASPxSpinEdit>
                                                </td>
                                            </tr>
                                        </table>
                                        <div align="center">

                                            <dx:ASPxButton ID="btnGravaAto" runat="server" AutoPostBack="False" ClientInstanceName="btnGravaAto" EnableTheming="True" Text="Gravar" Theme="Office2010Blue">
                                                <ClientSideEvents Click="function(s, e) {
	cbGravarAtoEdit.PerformCallback();
}" />
                                            </dx:ASPxButton>
                                            <dx:ASPxCallback ID="cbGravarAtoEdit" runat="server" ClientInstanceName="cbGravarAtoEdit" OnCallback="cbGravarAtoEdit_Callback">
                                                <ClientSideEvents CallbackComplete="function(s, e) {
	gvAtosInclusao.PerformCallback();
	popupAtosEdit.Hide();
}" />
                                            </dx:ASPxCallback>
                                            <dx:ASPxHiddenField ID="hfIdAto" runat="server" ClientInstanceName="hfIdAto">
                                            </dx:ASPxHiddenField>
                                            <asp:ObjectDataSource ID="odsAtosEdit" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="GetAtoAtivo" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update"></asp:ObjectDataSource>

                                        </div>
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxCallbackPanel>
                        </dx:PopupControlContentControl>
                    </ContentCollection>
                </dx:ASPxPopupControl>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupDocs" runat="server" ClientInstanceName="popupDocs" HeaderText="Documentos do processo" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="Office2010Blue" Width="800px">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gvDocumentos" runat="server" AutoGenerateColumns="False" EnableTheming="True" KeyFieldName="Id" OnCustomUnboundColumnData="gvDocumentos_CustomUnboundColumnData" OnLoad="gvDocumentos_Load" Theme="Office2010Blue" Width="100%" ClientInstanceName="gvDocumentos" OnCustomCallback="gvDocumentos_CustomCallback">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
	cbDownloadArq.PerformCallback(e.visibleIndex);
}" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="DescDoc" ShowInCustomizationForm="True" VisibleIndex="2" UnboundType="String">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Situação" FieldName="StatusDoc" ShowInCustomizationForm="True" VisibleIndex="3" UnboundType="String" Width="140px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Data de envio" FieldName="DataEnv" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn Caption="Ações" Name="acoes" ShowInCustomizationForm="True" VisibleIndex="4" Width="100px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="btnDownload" Text="Download">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                    </Columns>
                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                </dx:ASPxGridView>
                <dx:ASPxCallback ID="cbDownloadArq" runat="server" ClientInstanceName="cbDownloadArq" OnCallback="cbDownloadArq_Callback">
                </dx:ASPxCallback>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupVisFisc" runat="server" ClientInstanceName="popupVisFisc" HeaderText="Visualizar fiscais" Theme="Office2010Blue" Width="600px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gvListaFiscalFisc" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvListaFiscalFisc" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DataSourceID="odsListaFiscaisFisc" KeyFieldName="Id" OnCustomCallback="gvListaFiscalFisc_CustomCallback" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Fiscal.Id" FieldName="Fiscal.Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Fiscal.Usuario.Nome" ShowInCustomizationForm="True" VisibleIndex="3">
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
                <asp:ObjectDataSource ID="odsListaFiscaisFisc" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalizacaoFiscalCDL" DeleteMethod="Delete" OnSelecting="odsListaFiscaisFisc_Selecting" SelectMethod="SelectFiscaisPorFiscSetor" TypeName="FEESC.Model.BLL.Visa.FiscalizacaoFiscalBLL">
                    <SelectParameters>
                        <asp:Parameter Name="idFiscSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupDevFisc" runat="server" ClientInstanceName="popupDevFisc"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" HeaderText="Devolver fiscalização  para o  fiscal" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gvFiscaisSetor" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvFiscaisSetor"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    DataSourceID="odsFiscais" KeyFieldName="Id" OnCustomCallback="gvFiscaisSetor_CustomCallback"
                    Width="100%">
                    <Columns>
                        <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="20px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Fiscal.Id" Visible="False" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsPager PageSize="5">
                    </SettingsPager>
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
                <asp:ObjectDataSource ID="odsFiscais" runat="server" OnSelecting="odsFiscais_Selecting"
                    SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                    <SelectParameters>
                        <asp:Parameter Name="idSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <br />
                <dx:ASPxButton ID="btnDevFisc" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Devolver Fiscalização" Width="180px">
                    <ClientSideEvents Click="function(s, e) {
	cbDevolverFisc.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbDevolverFisc" runat="server" ClientInstanceName="cbDevolverFisc"
                    OnCallback="cbDevolverFisc_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupDevFisc.Hide();
	gridPrincipal.PerformCallback();
}" />
                </dx:ASPxCallback>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupObs" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" ClientInstanceName="popupObs" HeaderText="Observações" Modal="True"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxLabel ID="ASPxLabel19" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Text="Observações:">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="memoObservacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Height="71px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Width="100%" ClientInstanceName="memoObservacao">
                    <ValidationSettings Display="Dynamic" ValidationGroup="valObsGroup">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </dx:ASPxMemo>
                <br />
                <dx:ASPxButton ID="btnGravarObs" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Gravar" ClientInstanceName="btnGravarObs" ValidationGroup="valObsGroup">
                    <ClientSideEvents Click="function(s, e) {
	cbGravarIndeferido.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbGravarIndeferido" runat="server" ClientInstanceName="cbGravarIndeferido"
                    OnCallback="cbGravarIndeferido_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupObs.Hide();
	popupAnalisar.Hide();
	gridPrincipal.PerformCallback();
}" />
                </dx:ASPxCallback>
                &nbsp;
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupAnalisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" ClientInstanceName="popupAnalisar" HeaderText="Análisar parecer do fiscal"
        Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="lbEstdoFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Estado:">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxComboBox ID="cbEstadoFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                SelectedIndex="0" ClientInstanceName="cbEstadoFisc">
                                <Items>
                                    <dx:ListEditItem Selected="True" Text="Deferido" Value="0" />
                                    <dx:ListEditItem Text="Indeferido" Value="1" />
                                </Items>
                                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                </LoadingPanelImage>
                                <LoadingPanelStyle ImageSpacing="5px">
                                </LoadingPanelStyle>
                            </dx:ASPxComboBox>
                        </td>
                    </tr>
                </table>
                <br />
                <dx:ASPxCallbackPanel ID="cbpParecer" runat="server" ClientInstanceName="cbpParecer"
                    OnCallback="cbpParecer_Callback" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent ID="PanelContent4" runat="server">
                            <div>
                                <dx:ASPxLabel ID="lbEstParecer" runat="server" Text="Deferimento do fiscal: " CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </div>
                            <br />
                            <dx:ASPxLabel ID="lbParecerFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Parecer:">
                            </dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoParecerFisc" runat="server" ClientEnabled="False" ClientInstanceName="memoParecerFisc"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                Height="71px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="100%">
                                <ValidationSettings Display="Dynamic" ValidationGroup="valAnaliseGroup">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
                <br />
                <dx:ASPxGridView ID="gvFiscaisSetorParecer" runat="server" AutoGenerateColumns="False"
                    ClientInstanceName="gvFiscaisSetorParecer" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" DataSourceID="odsFiscaisParecer" KeyFieldName="Id"
                    OnCustomCallback="gvFiscaisSetorParecer_CustomCallback" Width="100%">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Fiscal.Id" Visible="False" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsPager PageSize="5">
                    </SettingsPager>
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
                <asp:ObjectDataSource ID="odsFiscaisParecer" runat="server" OnSelecting="odsFiscaisParecer_Selecting"
                    SelectMethod="RetornaListaPorFiscalizacaoSetor"
                    TypeName="FEESC.Model.BLL.Visa.VsFiscalizacaoParecerFiscalBLL">
                    <SelectParameters>
                        <asp:Parameter Name="idFiscSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <br />
                <dx:ASPxButton ID="btnConcFisc" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Concluir" ClientInstanceName="btnConcFisc" ValidationGroup="valAnaliseGroup">
                    <ClientSideEvents Click="function(s, e) {
	if(cbEstadoFisc.GetValue() == 0)
	{
		cbGravarDeferido.PerformCallback();
	}
	else if(cbEstadoFisc.GetValue() == 1)
	{
		popupObs.Show();
	}
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbGravarDeferido" runat="server" ClientInstanceName="cbGravarDeferido"
                    OnCallback="cbGravarDeferido_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupAnalisar.Hide();
	gridPrincipal.PerformCallback();
}" />
                </dx:ASPxCallback>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupEncFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="600px" HeaderText="Encaminhar para fiscal" ClientInstanceName="popupEncFisc"
        Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" CloseAction="None">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel17" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Fiscal">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxComboBox ID="cbxFiscalEnc" runat="server" ClientInstanceName="cbxFiscalEnc"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                DataSourceID="odsFiscalEnc" OnCallback="cbxFiscalEnc_Callback" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                TextField="Fiscal" ValueField="Fiscal.Id" ValueType="System.Int32">
                                <ClientSideEvents EndCallback="function(s, e) {
	cbxFiscalEnc.SetSelectedIndex(-1);
}" />
                                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                </LoadingPanelImage>
                                <LoadingPanelStyle ImageSpacing="5px">
                                </LoadingPanelStyle>
                                <ButtonStyle Width="13px">
                                </ButtonStyle>
                            </dx:ASPxComboBox>
                        </td>
                        <td>
                            <dx:ASPxButton ID="addFiscalBnt" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Adicionar" ValidationGroup="groupEnc" AutoPostBack="False">
                                <ClientSideEvents Click="function(s, e) {
	cbFiscFiscal.PerformCallback();
}" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
                <asp:ObjectDataSource ID="odsFiscalEnc" runat="server" OnSelecting="odsFiscal_Selecting"
                    SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                    <SelectParameters>
                        <asp:Parameter Name="idSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <dx:ASPxCallback ID="cbFiscFiscal" runat="server" ClientInstanceName="cbFiscFiscal"
                    OnCallback="cbFiscFiscal_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != &quot;error&quot;)
		gvListaFiscal.PerformCallback();
	else
		MostrarAvisoPopup('Este fiscal já foi adicionado a esta fiscalização.');
}" />
                </dx:ASPxCallback>
                <br />
                <dx:ASPxGridView ID="gvListaFiscal" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvListaFiscal"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    OnCustomCallback="gvListaFiscal_CustomCallback" Width="100%" DataSourceID="odsListaFiscais"
                    KeyFieldName="Id">
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Fiscal.Id" FieldName="Fiscal.Id" Visible="False"
                            VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn ShowDeleteButton="true" VisibleIndex="1" Width="60px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Fiscal.Usuario.Nome" VisibleIndex="3">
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
                <asp:ObjectDataSource ID="odsListaFiscais" runat="server" TypeName="FEESC.Model.BLL.Visa.FiscalizacaoFiscalBLL"
                    DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalizacaoFiscalCDL" SelectMethod="SelectFiscaisPorFiscSetor"
                    DeleteMethod="Delete" OnSelecting="odsListaFiscais_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="idFiscSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <div style="padding-top: 10px;">
                    <dx:ASPxButton ID="btFecharPopupIncluirFiscais" runat="server" AutoPostBack="False" EnableTheming="True" Text="Fechar" Theme="Office2010Blue">
                        <ClientSideEvents Click="function(s, e) {
	cbFecharPopupIncluirFiscais.PerformCallback();
}" />
                    </dx:ASPxButton>
                </div>
                <dx:ASPxCallback ID="cbFecharPopupIncluirFiscais" runat="server" ClientInstanceName="cbFecharPopupIncluirFiscais" OnCallback="cbFecharPopupIncluirFiscais_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupEncFisc.Hide();
	gridPrincipal.PerformCallback();
}" />
                </dx:ASPxCallback>
                <br />
            </dx:PopupControlContentControl>
        </ContentCollection>
        <ClientSideEvents CloseUp="function(s, e) {
	if(rbpFiltros.GetValue() == 0 || rbpFiltros.GetValue() == 1)
	{
		gridPrincipal.CollapseAllDetailRows();
		gridPrincipal.PerformCallback();
	}
}" />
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
    <dx:ASPxPopupControl ID="popupAtosAlvara" runat="server" ClientInstanceName="popupAtosAlvara"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" HeaderText="Atos do Alvará" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" ShowCloseButton="False" CloseAction="None">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
                <div>
                    <cc1:FHyperLink ID="hlAddAtos" runat="server" ClientInstanceName="hlAddAtos" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Adicionar Ato">
                        <ClientSideEvents Click="function(s, e) {
		gvAtosAlvara.AddNewRow();
}" />
                    </cc1:FHyperLink>
                </div>
                <dx:ASPxGridView ID="gvAtosAlvara" runat="server" ClientInstanceName="gvAtosAlvara"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    Width="100%" AutoGenerateColumns="False" OnCustomCallback="gvAtosAlvara_CustomCallback"
                    KeyFieldName="Id" Style="margin-bottom: 0px">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
	var str1 = e.visibleIndex.toString();
	var str2 = e.buttonID.toString();
	var res = str1.concat(',',str2);
	cbAcao.PerformCallback(res);
}" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="0"
                            Width="60px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Status" FieldName="Status" VisibleIndex="2"
                            Width="180px">
                            <PropertiesComboBox Spacing="0">
                                <Items>
                                    <dx:ListEditItem Text="Inativo - Retirado pelo fiscal" Value="3" />
                                    <dx:ListEditItem Text="Ativo" Value="1" />
                                    <dx:ListEditItem Text="Ativo - Adicionado pelo fiscal" Value="2" />
                                </Items>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                        <dx:GridViewDataTextColumn Caption="Qtde" FieldName="Qtde" VisibleIndex="3" Width="40px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn ShowClearFilterButton="true" VisibleIndex="4" Width="130px" Name="#">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="btnInativar" Text="Inativar">
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="btnAtivar" Text="Ativar">
                                </dx:GridViewCommandColumnCustomButton>
                                <dx:GridViewCommandColumnCustomButton ID="btnEdit" Text="Editar ">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="Ato.Id" Visible="False" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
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
                        <EditForm>
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel18" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Ato">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxGridLookup ID="glAtos" runat="server" AutoGenerateColumns="False" ClientInstanceName="glAtos"
                                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                            DataSourceID="odsAtos" IncrementalFilteringMode="Contains" KeyFieldName="Id"
                                            MultiTextSeparator="" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            TextFormatString="{0} - {1}" Width="300px">
                                            <GridViewProperties>
                                                <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                            </GridViewProperties>
                                            <Columns>
                                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="7">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="8">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="16">
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <GridViewImages SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                                </LoadingPanelOnStatusBar>
                                                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                                </LoadingPanel>
                                            </GridViewImages>
                                            <GridViewImagesFilterControl>
                                                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                                </LoadingPanel>
                                            </GridViewImagesFilterControl>
                                            <GridViewStyles>
                                                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                                </Header>
                                                <LoadingPanel ImageSpacing="5px">
                                                </LoadingPanel>
                                            </GridViewStyles>
                                            <GridViewStylesPager>
                                                <PageNumber ForeColor="#3E4846">
                                                </PageNumber>
                                                <Summary ForeColor="#1E395B">
                                                </Summary>
                                            </GridViewStylesPager>
                                            <GridViewStylesEditors ButtonEditCellSpacing="0">
                                                <ProgressBar Height="21px">
                                                </ProgressBar>
                                            </GridViewStylesEditors>
                                            <ClientSideEvents ValueChanged="function(s, e) {
	cbSetVis.PerformCallback();
}" />
                                            <ButtonStyle Width="13px">
                                            </ButtonStyle>
                                            <ValidationSettings Display="Dynamic" ValidationGroup="EditGroup">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxGridLookup>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="lbQtde" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Quantidade">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="txQtde" runat="server" ClientEnabled="False" ClientInstanceName="txQtde"
                                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="50px">
                                            <ValidationSettings Display="Dynamic" ValidationGroup="EditGroup">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxButton ID="btnGravarAto" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Text="Gravar" Width="80px">
                                            <ClientSideEvents Click="function(s, e) {
    if (ASPxClientEdit.ValidateGroup('EditGroup'))
	{                                            
	    cbGravarAto.PerformCallback();
	}
}" />
                                        </dx:ASPxButton>
                                    </td>
                                    <td>
                                        <dx:ASPxButton ID="btnCancelAto" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Text="Cancelar" Width="80px">
                                            <ClientSideEvents Click="function(s, e) {
	gvAtosAlvara.CancelEdit();
}" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                            <dx:ASPxCallback ID="cbSetVis" runat="server" ClientInstanceName="cbSetVis" OnCallback="cbSetVis_Callback">
                                <ClientSideEvents BeginCallback="function(s, e) {
	ldAto.Show();
}"
                                    CallbackComplete="function(s, e) {
	if(e.result == 'true')
    {
		txQtde.SetEnabled(true);
		txQtde.SetText('');
	}
	else if(e.result == 'false')
	{
		txQtde.SetEnabled(false);
		txQtde.SetText('0');
	}

	ldAto.Hide();
}" />
                            </dx:ASPxCallback>
                            <asp:ObjectDataSource ID="odsAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL"
                                SelectMethod="GetAtoAtivo" TypeName="FEESC.Model.BLL.Visa.AtoBLL"></asp:ObjectDataSource>
                            <dx:ASPxCallback ID="cbGravarAto" runat="server" ClientInstanceName="cbGravarAto"
                                OnCallback="cbGravarAto_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != 'error 1' &amp;&amp; e.result != 'error 2')
	{
		hfGridList.Set('list',e.result);
		gvAtosAlvara.PerformCallback();
	}
	else if(e.result == 'error 1')
	{
		MostrarAvisoPopup('Ato selecionado não está relacionado a atividade econômica da empresa.');
	}
	else if(e.result == 'error 2')
	{
		MostrarAvisoPopup('Ato seleciodado já foi adicionado.');
	}
}
" />
                            </dx:ASPxCallback>
                            <dx:ASPxCallback ID="cbEdit" runat="server" ClientInstanceName="cbEdit" OnCallback="cbEdit_Callback">
                                <ClientSideEvents Init="function(s, e) {
	cbEdit.PerformCallback();
}"
                                    CallbackComplete="function(s, e) {
	if(e.result != &quot;false&quot;)
	{
		var res = e.result.split(&quot;;&quot;);
		glAtos.SetValue(parseInt(res[0]));
		txQtde.SetValue(res[1]);
		txQtde.SetEnabled(true);
		glAtos.SetEnabled(false);
	}
}" />
                            </dx:ASPxCallback>
                            <dx:ASPxLoadingPanel ID="ldAto" runat="server" ClientInstanceName="ldAto" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" HorizontalAlign="Center" ImageSpacing="5px" Modal="True"
                                VerticalAlign="Middle">
                                <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                                </Image>
                            </dx:ASPxLoadingPanel>
                        </EditForm>
                    </Templates>
                </dx:ASPxGridView>
                <table>
                    <tr>
                        <td>
                            <dx:ASPxButton ID="btnGravarAtos" runat="server" AutoPostBack="False" ClientInstanceName="btnGravarAtos"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Gravar">
                                <ClientSideEvents Click="function(s, e) {
	cbAtos.PerformCallback();
}" />
                            </dx:ASPxButton>
                        </td>
                        <td>
                            <dx:ASPxButton ID="btnCancelarAto" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Cancelar" Height="22px">
                                <ClientSideEvents Click="function(s, e) {
	popupAtosAlvara.Hide();
}" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
                <dx:ASPxHiddenField ID="hfGridList" runat="server" ClientInstanceName="hfGridList"
                    OnCustomCallback="hfGridList_CustomCallback">
                    <ClientSideEvents EndCallback="function(s, e) {
	gvAtosAlvara.PerformCallback();
}" />
                </dx:ASPxHiddenField>
                <dx:ASPxCallback ID="cbAtos" runat="server" ClientInstanceName="cbAtos" OnCallback="cbAtos_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	gvAtosAlvara.PerformCallback();
	popupAtosAlvara.Hide();
}" />
                </dx:ASPxCallback>
                <dx:ASPxCallback ID="cbAcao" runat="server" ClientInstanceName="cbAcao" OnCallback="cbAcao_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	var res = e.result.split(&quot;/&quot;)

	if(res[0] == &quot;1&quot;)
	{
		hfGridList.Set('list',res[1]);
		gvAtosAlvara.PerformCallback();
	}
	else if(res[0] == &quot;2&quot;)
	{
		gvAtosAlvara.StartEditRow(parseInt(res[1]));
	}
}" />
                </dx:ASPxCallback>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupAddAutoInfra" runat="server" ClientInstanceName="popupAddAutoInfra"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" HeaderText="Auto de infração" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpAutoInfra" runat="server" Width="100%" ClientInstanceName="cbpAutoInfra"
                    OnCallback="cbpAutoInfra_Callback">
                    <PanelCollection>
                        <dx:PanelContent ID="PanelContent2" runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Número da infração:" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="tbNumInfra" runat="server" Width="171px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            ClientInstanceName="tbNumInfra" OnInit="tbNumInfra_Init">
                                            <ClientSideEvents KeyPress="function(s, e) {
	var theEvent = e.htmlEvent || window.event;
var key = theEvent.keyCode || theEvent.which;
key = String.fromCharCode(key);
var regex = /[0-9]|\./;

if(!regex.test(key))
{
    theEvent.returnValue = false;
    if(theEvent.preventDefault) 
        theEvent.preventDefault();
}
}" />
                                            <ValidationSettings Display="Dynamic" ValidateOnLeave="False">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Data&nbsp;da&nbsp;infração:" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="dtInfra" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            ClientInstanceName="dtInfra" OnInit="dtInfra_Init">
                                            <CalendarProperties>
                                                <HeaderStyle Spacing="1px" />
                                            </CalendarProperties>
                                            <ValidationSettings ValidationGroup="AutoInfracao">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxDateEdit>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Observações&nbsp;do&nbsp;auto&nbsp;de&nbsp;infração:"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            </dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoObsInfra" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Height="150px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="100%" ClientInstanceName="memoObsInfra" OnInit="memoObsInfra_Init">
                                <ValidationSettings Display="Dynamic" ValidationGroup="AutoInfracao">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Enquadramento&nbsp;legal:" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue">
                            </dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoEnquadramento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Height="150px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="100%" ClientInstanceName="memoEnquadramento" OnInit="memoEnquadramento_Init">
                                <ValidationSettings Display="Dynamic" ValidationGroup="AutoInfracao">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                            <dx:ASPxHiddenField ID="hfAutoInfra" runat="server" ClientInstanceName="hfAutoInfra">
                            </dx:ASPxHiddenField>
                            <br />
                            <dx:ASPxButton ID="btnGravarInfra" runat="server" Text="Gravar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                ClientInstanceName="btnGravarInfra" ValidationGroup="AutoInfracao" AutoPostBack="False" OnInit="btnGravarInfra_Init">
                                <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('AutoInfracao'))
	{
		loadAutoInfra.Show();
		cbAutoInfra.PerformCallback();
		loadAutoInfra.Hide();
	}
}" />
                            </dx:ASPxButton>
                            <dx:ASPxCallback ID="cbAutoInfra" runat="server" ClientInstanceName="cbAutoInfra"
                                OnCallback="cbAutoInfra_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != 'error 01' &amp;&amp; e.result != 'error 02' &amp;&amp; e.result != 'error 03')
	{
		hfAutoInfra.Set('idInfracao', e.result);
		popupAddAutoInfra.Hide();
	}
	else if(e.result == 'error 01')
	{
		MostrarAvisoPopup('O campo enquadramento legal tem mais de 1000 caracteres.');
	}
	else if(e.result == 'error 02')
	{
		MostrarAvisoPopup('O campo observação tem mais de 1000 caracteres.');
	}
	else if(e.result == 'error 03')
	{
		MostrarAvisoPopup('O campo numero da infração contém caracteres inválidos.');
	}
}" />
                            </dx:ASPxCallback>
                            <dx:ASPxLoadingPanel ID="loadAutoInfra" runat="server" ClientInstanceName="loadAutoInfra"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                ImageSpacing="5px">
                                <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                                </Image>
                            </dx:ASPxLoadingPanel>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupAutoIntima" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" ClientInstanceName="popupAutoIntima" HeaderText="Auto de Intimação"
        Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        AllowDragging="True">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpAutoInti" runat="server" Width="100%" ClientInstanceName="cbpAutoInti"
                    OnCallback="cbpAutoInti_Callback">
                    <PanelCollection>
                        <dx:PanelContent ID="PanelContent3" runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel12" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Número&nbsp;de&nbsp;intimação:">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="tbNumInt" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Width="170px" ClientInstanceName="tbNumInt" OnInit="tbNumInt_Init">
                                            <ClientSideEvents KeyPress="function(s, e) {
		var theEvent = e.htmlEvent || window.event;
var key = theEvent.keyCode || theEvent.which;
key = String.fromCharCode(key);
var regex = /[0-9]|\./;

if(!regex.test(key))
{
    theEvent.returnValue = false;
    if(theEvent.preventDefault) 
        theEvent.preventDefault();
}
}" />
                                            <ValidationSettings Display="Dynamic" ValidationGroup="valIntimacaoGroup">
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Data&nbsp;da&nbsp;intimação:">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="dtIntimacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            ClientInstanceName="dtIntimacao" OnInit="dtIntimacao_Init">
                                            <CalendarProperties>
                                                <HeaderStyle Spacing="1px" />
                                            </CalendarProperties>
                                            <ValidationSettings Display="Dynamic" ValidationGroup="valIntimacaoGroup">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxDateEdit>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Data&nbsp;de&nbsp;retorno:">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="dtIntRetorno" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            ClientInstanceName="dtIntRetorno" OnInit="dtIntRetorno_Init">
                                            <CalendarProperties>
                                                <HeaderStyle Spacing="1px" />
                                            </CalendarProperties>
                                            <ValidationSettings Display="Dynamic" ValidationGroup="valIntimacaoGroup">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxDateEdit>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel14" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Enquadramento:">
                            </dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoIntEnquadra" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Height="150px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="100%" ClientInstanceName="memoIntEnquadra" OnInit="memoIntEnquadra_Init">
                                <ValidationSettings Display="Dynamic" ValidationGroup="valIntimacaoGroup">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                            <br />
                            <cc1:FHyperLink ID="hlAddIrregularidade" runat="server" ClientInstanceName="hlAddIrregularidade"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                Cursor="hand" ForeColor="#3390E1" Text="Adicionar irregularidade" ClientVisible="False">
                                <ClientSideEvents Click="function(s, e) {
		gvIrregularidades.AddNewRow();
}" />
                            </cc1:FHyperLink>
                            <br />
                            <dx:ASPxGridView ID="gvIrregularidades" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Width="100%" ClientInstanceName="gvIrregularidades"
                                AutoGenerateColumns="False" DataSourceID="odsIrregularidade" KeyFieldName="Id"
                                OnRowInserting="gvIrregularidades_RowInserting" OnRowUpdating="gvIrregularidades_RowUpdating"
                                ClientVisible="False" OnCustomCallback="gvIrregularidades_CustomCallback">
                                <Columns>
                                    <dx:GridViewCommandColumn ShowEditButton="true" ShowDeleteButton="true" VisibleIndex="0" Width="100px">
                                    </dx:GridViewCommandColumn>
                                    <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="1">
                                        <PropertiesTextEdit>
                                            <ValidationSettings Display="Dynamic">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </PropertiesTextEdit>
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <SettingsEditing Mode="PopupEditForm">
                                </SettingsEditing>
                                <SettingsPopup>
                                    <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                </SettingsPopup>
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
                            <asp:ObjectDataSource ID="odsIrregularidade" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AutoIntimacaoIrregularidadeCDL"
                                InsertMethod="Insert" UpdateMethod="Update" DeleteMethod="Delete" SelectMethod="SelectIrregularidadeByIdIntimacao"
                                TypeName="FEESC.Model.BLL.Visa.AutoIntimacaoIrregularidadeBLL" OnSelecting="odsIrregularidade_Selecting">
                                <SelectParameters>
                                    <asp:Parameter Name="idIntimacao" Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                            <dx:ASPxHiddenField ID="hfAutoIntima" runat="server" ClientInstanceName="hfAutoIntima">
                            </dx:ASPxHiddenField>
                            <dx:ASPxCallback ID="cbAutoIntim" runat="server" ClientInstanceName="cbAutoIntima"
                                OnCallback="cbAutoIntima_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != 'error' &amp;&amp; e.result != 'fail')
	{
	    var results = e.result.split(',');
		hfAutoIntima.Set('idIntimacao', results[0]);
		tbNumInt.SetText(results[1]);
		if (results[1].indexOf('/') != -1) {
		    tbNumInt.SetEnabled(false);
		}
        gvIrregularidades.SetClientVisible(true);
	    gvExigencia.SetClientVisible(true);
	    hlAddExigencia.SetClientVisible(true);
	    hlAddIrregularidade.SetClientVisible(true);
		popupAutoIntima.AdjustControl();
	    popupAutoIntima.UpdatePosition();
	}
	else
		MostrarAvisoPopup('O campo enquadramento comtem mais de 1000 caracteres.');
}" />
                            </dx:ASPxCallback>
                            <br />
                            <cc1:FHyperLink ID="hlAddExigencia" runat="server" ClientInstanceName="hlAddExigencia"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                Cursor="hand" ForeColor="#3390E1" Text="Adicionar exigência" ClientVisible="False">
                                <ClientSideEvents Click="function(s, e) {
		gvExigencia.AddNewRow();
}" />
                            </cc1:FHyperLink>
                            <dx:ASPxGridView ID="gvExigencia" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvExigencia"
                                DataSourceID="odsExigencia" KeyFieldName="Id" OnRowInserting="gvExigencia_RowInserting"
                                OnRowUpdating="gvExigencia_RowUpdating" ClientVisible="False" OnCustomCallback="gvExigencia_CustomCallback">
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <Columns>
                                    <dx:GridViewCommandColumn ShowEditButton="true" ShowDeleteButton="true" VisibleIndex="0" Width="100px">
                                    </dx:GridViewCommandColumn>
                                    <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                                        <PropertiesTextEdit>
                                            <ValidationSettings Display="Dynamic">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </PropertiesTextEdit>
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn Caption="Prazo imediato" FieldName="PrazoImediato" VisibleIndex="3"
                                        Width="100px">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataTextColumn Caption="Prazo de dias" FieldName="PrazoDias" VisibleIndex="4"
                                        Width="100px">
                                        <PropertiesTextEdit>
                                            <MaskSettings Mask="&lt;0..1000&gt;" />
                                            <ValidationSettings Display="Dynamic">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </PropertiesTextEdit>
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <SettingsEditing Mode="PopupEditForm">
                                </SettingsEditing>
                                <SettingsPopup>
                                    <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                </SettingsPopup>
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
                            <asp:ObjectDataSource ID="odsExigencia" runat="server" UpdateMethod="Update" DeleteMethod="Delete"
                                InsertMethod="Insert" SelectMethod="SelectByIdIntimacao" TypeName="FEESC.Model.BLL.Visa.AutoIntimacaoExigenciaBLL"
                                OnSelecting="odsExigencia_Selecting" DataObjectTypeName="FEESC.Model.CDL.Visa.AutoIntimacaoExigenciaCDL">
                                <SelectParameters>
                                    <asp:Parameter Name="idIntimacao" Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                            <br />
                            <dx:ASPxButton ID="btnGravarInt" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Gravar" ClientInstanceName="btnGravarInt" ValidationGroup="valIntimacaoGroup"
                                AutoPostBack="False" OnInit="btnGravarInt_Init">
                                <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('valIntimacaoGroup'))
    {
	    loadGravarIntima.Show();
		cbAutoIntima.PerformCallback();
		loadGravarIntima.Hide();
    }
}" />
                            </dx:ASPxButton>
                            <br />
                            <dx:ASPxLoadingPanel ID="loadGravarIntima" runat="server" ClientInstanceName="loadGravarIntima"
                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                ImageSpacing="5px">
                                <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                                </Image>
                            </dx:ASPxLoadingPanel>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <ClientSideEvents PopUp="function(s, e) {
	popupAutoIntima.AdjustControl();
}"
            Shown="function(s, e) {
	popupAutoIntima.AdjustControl();
}" />
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupAvisoVerbal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Aviso verbal"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="800px"
        ClientInstanceName="popupAvisoVerbal" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpAvisoVerbal" runat="server" Width="100%" ClientInstanceName="cbpAvisoVerbal"
                    OnCallback="cbpAvisoVerbal_Callback">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel6" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Data de retorno:">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="dtRetorno" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            ClientInstanceName="dtRetorno" OnInit="dtRetorno_Init">
                                            <CalendarProperties>
                                                <HeaderStyle Spacing="1px" />
                                            </CalendarProperties>
                                            <ValidationSettings ValidationGroup="AvisoVerbalGroup">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxDateEdit>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Observação:">
                            </dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoAvisoVerbal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Height="150px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="100%" ClientInstanceName="memoAvisoVerbal" OnInit="memoAvisoVerbal_Init">
                                <ValidationSettings Display="Dynamic" ValidationGroup="AvisoVerbalGroup">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                            <dx:ASPxHiddenField ID="hfAvisoVerb" runat="server" ClientInstanceName="hfAvisoVerb">
                            </dx:ASPxHiddenField>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
                <br />
                <dx:ASPxButton ID="gravarAvisoVerbal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Gravar" ValidationGroup="AvisoVerbalGroup" AutoPostBack="False" OnInit="gravarAvisoVerbal_Init">
                    <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('AvisoVerbalGroup'))
	{
		loadAvisoVerbal.Show();
		cbAvisoVerb.PerformCallback();
		hfAvisoVerb.PerformCallback();
		loadAvisoVerbal.Hide();
	}
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbAvisoVerb" runat="server" ClientInstanceName="cbAvisoVerb"
                    OnCallback="cbAvisoVerb_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != 'error' &amp;&amp; e.result != 'fail')
	{
		hfAvisoVerb.Set('idAvisoVerb', e.result);
		popupAvisoVerbal.Hide();
	}
	else
	{
		MostrarAvisoPopup('O campo observação contém mais de 1000 caracteres.')
	}
}" />
                </dx:ASPxCallback>
                <br />
                <dx:ASPxLoadingPanel ID="loadAvisoVerbal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" ImageSpacing="5px" ClientInstanceName="loadAvisoVerbal">
                    <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                    </Image>
                </dx:ASPxLoadingPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupAddOcorren" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Ocorrência" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" ClientInstanceName="popupAddOcorren" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter" CloseAction="CloseButton" Cursor="auto">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpOcorrencia" runat="server" Width="100%" ClientInstanceName="cbpOcorrencia"
                    OnCallback="cbpOcorrencia_Callback">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxLabel ID="ASPxLabel15" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Observação:">
                            </dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoObs" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Height="150px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="100%" ClientInstanceName="memoObs" OnInit="memoObs_Init">
                                <ValidationSettings Display="Dynamic" ValidationGroup="AddOcorrenciaGroup">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                            <dx:ASPxHiddenField ID="hfOcorren" runat="server" ClientInstanceName="hfOcorren">
                            </dx:ASPxHiddenField>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
                <br />
                <dx:ASPxButton ID="btnGravarOcorrencia" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Gravar" ValidationGroup="AddOcorrenciaGroup" OnInit="btnGravarOcorrencia_Init">
                    <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('AddOcorrenciaGroup'))
	{
		loadGravarBtn.Show();
		cbGravar.PerformCallback();
		gvSubPrincipal.PerformCallback();
		loadGravarBtn.Hide();
	}


}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbGravar" runat="server" ClientInstanceName="cbGravar" OnCallback="cbGravar_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
		if(e.result != 'error' &amp;&amp; e.result != 'fail')
	{
	    hfOcorren.Set('IdOcorrencia', e.result);
	    lbOcorrencia.SetClientVisible(true);
	    hlAddAvisoVerbal.SetClientVisible(true);
	    hlAddAutoInfra.SetClientVisible(true);
	    hlAddAutoIntima.SetClientVisible(true);
	}
	else
	{
	    MostrarAvisoPopup('O campo observação contém mais de 1000 caracteres.');
	}
}" />
                </dx:ASPxCallback>
                <dx:ASPxLoadingPanel ID="loadGravarBtn" runat="server" ClientInstanceName="loadGravarBtn"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    ImageSpacing="5px">
                    <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                    </Image>
                </dx:ASPxLoadingPanel>
                <br />
                <dx:ASPxLabel ID="lbOcorrencia" runat="server" Text="Ações disponíveis para esta fiscalização"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    Font-Bold="True" ClientInstanceName="lbOcorrencia">
                </dx:ASPxLabel>
                <br />
                <cc1:FHyperLink ID="hlAddAvisoVerbal" runat="server" ClientInstanceName="hlAddAvisoVerbal"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    Cursor="hand" ForeColor="#3390E1" Text="Aviso verbal">
                    <ClientSideEvents Click="function(s, e) {
	popupAvisoVerbal.Show();
	cbpAvisoVerbal.PerformCallback();
}" />
                </cc1:FHyperLink>
                <br />
                <cc1:FHyperLink ID="hlAddAutoInfra" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Auto de infração"
                    ClientInstanceName="hlAddAutoInfra">
                    <ClientSideEvents Click="function(s, e) {
	popupAddAutoInfra.Show();
	cbpAutoInfra.PerformCallback();
}" />
                </cc1:FHyperLink>
                <br />
                <cc1:FHyperLink ID="hlAddAutoIntima" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Auto de intimação"
                    ClientInstanceName="hlAddAutoIntima">
                    <ClientSideEvents Click="function(s, e) {
	/*gvIrregularidades.SetClientVisible(false);
	gvExigencia.SetClientVisible(false);
	hlAddExigencia.SetClientVisible(false);
	hlAddIrregularidade.SetClientVisible(false);*/
	popupAutoIntima.Show();
	popupAutoIntima.AdjustControl();
	cbpAutoInti.PerformCallback();
}" />
                </cc1:FHyperLink>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <br />
    <div>
    </div>
</asp:Content>
