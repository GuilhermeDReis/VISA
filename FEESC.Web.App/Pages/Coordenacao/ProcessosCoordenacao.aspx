<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ProcessosCoordenacao.aspx.cs" Inherits="Visa.Pages.Coordenacao.ProcessosCoordenacao" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        a {
            cursor: pointer;
        }

        .auto-style1 {
            height: 31px;
        }
    </style>

    <script type="text/javascript">
        var update = false;
        var customCallbackAprovarDoc = false;

        function atualizarGridUltArquivo(value) {
            gvUltArquivo.SetVisible(true);
            gvUltArquivo.PerformCallback(value);
            gvArquivosHist.PerformCallback('analise;' + value);
            popupArquivo.Show();
        }
        function atualizarGridArquivoAguardEnvio(value) {
            gvUltArquivo.SetVisible(false);
            gvArquivosHist.PerformCallback('aguardEnvio;' + value);
            popupArquivo.Show();
        }
        function atualizarGridArquivoAprovado(value) {
            gvUltArquivo.SetVisible(false);
            gvArquivosHist.PerformCallback('aprovado;' + value);
            popupArquivo.Show();
        }
        function gvUltArquivoCustomButtonClick(s, e) {
            if (e.buttonID == 'reprovarArquivo') {
                hfMotIndef.Set('index', e.visibleIndex);
                popupIndef.Show();
            } else if (e.buttonID == 'aprovarArquivo') {
                customCallbackAprovarDoc = true;
                e.processOnServer = true;
            } else {
                e.processOnServer = true;
            }
        }
        function gvUltArquivoEndCallback(s, e) {
            if (customCallbackAprovarDoc) {
                customCallbackAprovarDoc = false;
                popupArquivo.Hide();
                gvDocProcAnalise.PerformCallback();
                gvDocProcessoAguardEnvio.PerformCallback();
                gvDocProcessoAprovado.PerformCallback();
                gvAlvaras.PerformCallback();
            }
        }

        function addFiscInList(value) {
            var listFisc = hfFiscais.Get("listaId").toString().split(';');
            var listRec = hfFiscais.Get("listaId").toString();
            if (listRec == "") {
                listRec = value;
                hfFiscais.Set("listaId", listRec);
            }
            else {
                var exist = false;
                for (var i = 0; i < listFisc.lenght; i++) {
                    if (listFisc[i] == value)
                        exist = true;
                }
                if (!exist) {
                    if (listFisc.length == 0)
                        listRec = value;
                    else
                        listRec += ";" + value;
                }
                hfFiscais.Set("listaId", listRec);
            }
        }

        function removeFisc(value) {
            var listFisc = hfFiscais.Get("listaId").toString().split(';');
            var listRec = "";
            for (var i = 0; i < listFisc.lenght; i++) {
                if (listFisc[i] != value) {
                    if (listRec == "")
                        listRec = value;
                    else
                        listRec += ";" + value
                }
            }
            hfFiscais.Set("listaId", listRec);
        }
    </script>

    <br />
    <div>
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
            GroupBoxCaptionOffsetY="-5px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            View="GroupBox" Width="100%" HeaderText="Filtros" Height="100px">
            <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
            <HeaderStyle>
                <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
            </HeaderStyle>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <table>
                        <tr>
                            <td colspan="5">
                                <dx:ASPxRadioButtonList ID="rblAnalisesFisc" runat="server" RepeatDirection="Horizontal" Theme="Office2010Blue" ValueType="System.Int32" Width="100%" SelectedIndex="0" ClientInstanceName="rblAnalisesFisc">
                                    <Items>
                                        <dx:ListEditItem Text="Análises não enviada para fiscais" Value="1" Selected="True" />
                                        <dx:ListEditItem Text="Análises já enviada para fiscais" Value="2" />
                                    </Items>
                                </dx:ASPxRadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <dx:ASPxCheckBox ID="cbxSomenteDocPend" runat="server" CheckState="Unchecked" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Checked="true" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Apresentar somente análises de documentação pendente" ClientInstanceName="cbxSomenteDocPend">
                                </dx:ASPxCheckBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <dx:ASPxCheckBox ID="cbxSomenteAguardAnalise" runat="server" CheckState="Unchecked"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Apresentar somente análises com documentação aguardando análise" ClientInstanceName="cbxSomenteAguardAnalise">
                                </dx:ASPxCheckBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <cc1:FLabel ID="FLabel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Bairro:">
                                </cc1:FLabel>
                            </td>
                            <td>

                                <cc1:FComboBox ID="cbxBairros" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    DataSourceID="odsBairros" ClientInstanceName="cbxBairros" TextField="Descricao"
                                    ValueField="Id" ValueType="System.Int32" Width="200px">
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                </cc1:FComboBox>
                            </td>
                            <td>
                                <cc1:FButton ID="FButton1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Limpar" AutoPostBack="False" UseSubmitBehavior="False">
                                    <ClientSideEvents Click="function(s,e){cbxBairros.SetSelectedIndex(-1);}" />
                                </cc1:FButton>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <cc1:FLabel ID="FLabel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Filtrar por setor:">
                                </cc1:FLabel>
                            </td>

                            <td>
                                <cc1:FComboBox ClientInstanceName="cbxSetores" ID="cbxSetores" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    DataSourceID="odsSetoresUsuario" TextField="Descricao" ValueField="Id" ValueType="System.Int32"
                                    SelectedIndex="0" Width="200px">
                                    <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbxFiscal.PerformCallback();
	tkAtos.PerformCallback();
}"
                                        BeginCallback="function(s, e) {

}" />
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </cc1:FComboBox>
                            </td>
                            <td align="right" dir="ltr">

                                <dx:ASPxLabel ID="ASPxLabel5" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Fiscal">
                                </dx:ASPxLabel>
                                :</td>
                            <td>
                                <dx:ASPxComboBox ID="cbxFiscal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    DataSourceID="odsFiscal" TextField="Fiscal" ValueField="Fiscal.Id" ClientInstanceName="cbxFiscal"
                                    OnCallback="cbxFiscal_Callback" ValueType="System.Int32" Width="200px">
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
                                <dx:ASPxButton ID="FButton3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Limpar" AutoPostBack="False" ClientInstanceName="FButton3">
                                    <ClientSideEvents Click="function(s, e) {
	cbxFiscal.SetSelectedIndex(-1);
}" />
                                </dx:ASPxButton>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <dx:ASPxCheckBox ID="cbFinalizados" runat="server" CheckState="Unchecked" ClientInstanceName="cbFinalizados"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Somente análises concluidas">
                                    <ClientSideEvents CheckedChanged="function(s, e) {
	cbxSomenteAguardAnalise.SetChecked(!cbFinalizados.GetChecked());
	cbxSomenteDocPend.SetChecked(!cbFinalizados.GetChecked());
	cbxSomenteAguardAnalise.SetEnabled(!cbFinalizados.GetChecked());
	cbxSomenteDocPend.SetEnabled(!cbFinalizados.GetChecked());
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
                            <td align="right">
                                <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Atos:"></dx:ASPxLabel>
                            </td>
                            <td colspan="5">
                                <dx:ASPxTokenBox ID="tkAtos" runat="server" ItemValueType="System.String" Width="100%" AllowCustomTokens="False" ClientInstanceName="tkAtos" DataSourceID="odsAtos" IncrementalFilteringMode="Contains" OnCallback="tkAtos_Callback" TextField="CodigoDesc" ValueField="Id" ValueSeparator=";"></dx:ASPxTokenBox>
                            </td>
                        </tr>
                        <tr>

                            <td class="auto-style1" align="right">
                                <dx:ASPxLabel ID="lbDe" runat="server" ClientEnabled="False" ClientInstanceName="lbDe"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    Text="De:">
                                </dx:ASPxLabel>
                            </td>

                            <td>
                                <dx:ASPxDateEdit ID="dtInicio" runat="server" ClientEnabled="False" ClientInstanceName="dtInicio" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="200px">
                                    <CalendarProperties>
                                        <HeaderStyle Spacing="1px" />
                                    </CalendarProperties>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </dx:ASPxDateEdit>
                            </td>
                            <td align="right">
                                <dx:ASPxLabel ID="lbAte" runat="server" ClientEnabled="False" ClientInstanceName="lbAte" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Text="Até: ">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxDateEdit ID="dtFim" runat="server" ClientEnabled="False" ClientInstanceName="dtFim" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="200px">
                                    <CalendarProperties>
                                        <HeaderStyle Spacing="1px" />
                                    </CalendarProperties>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </dx:ASPxDateEdit>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Pesquisar" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	gvAlvaras.PerformCallback();
	gvAlvaras.CollapseDetailRow(hfAlvara.Get('visibleIndex'));
}" />
                                </cc1:FButton>
                            </td>
                        </tr>
                    </table>
                    <asp:ObjectDataSource ID="odsBairros" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.BairroBLL">
                        <SelectParameters>
                            <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsSetoresUsuario" runat="server" OnSelecting="odsSetoresUsuario_Selecting"
                        SelectMethod="RetornaSetoresUsuarioVisa" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idUsuario" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsFiscal" runat="server" SelectMethod="RetornaFiscalSetor"
                        TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL" OnSelecting="odsFiscal_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="idSetor" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAtos_Selecting" SelectMethod="SelectAtosPorSetorVisaAlvara" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update">
                        <SelectParameters>
                            <asp:Parameter Name="idSetor" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
    </div>
    <br />
    <br />
    <div align="right" style="width: 100%">
        <table>
            <tr>
                <td>
                    <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="30px" BackColor="#B2E6FF">
                        <Border BorderColor="Black" BorderStyle="Solid" BorderWidth="1px" />
                    </dx:ASPxPanel>
                </td>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Processos com documentos revisados" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                </td>
            </tr>
        </table>
    </div>
    <div>
        <dx:ASPxGridView ID="gvAlvaras" runat="server" KeyFieldName="ID_ANALISE_DOC_SETOR"
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
            Width="100%" AutoGenerateColumns="False" DataSourceID="FSqlDataSource1" ClientInstanceName="gvAlvaras"
            OnCustomCallback="gvAlvaras_CustomCallback"
            OnCustomUnboundColumnData="gvAlvaras_CustomUnboundColumnData" OnInit="gvAlvaras_Init" OnHtmlRowPrepared="gvAlvaras_HtmlRowPrepared">
            <Templates>
                <DetailRow>
                    <dx:ASPxLabel ID="lbSetores" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Font-Bold="True" OnLoad="lbSetores_Load" Text="Este alvará sanitário está sendo análisado pelos seguintes setores: ">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxPageControl ID="pcAlvaras" runat="server" ActiveTabIndex="0" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        TabSpacing="0px" Width="100%" ClientInstanceName="pcAlvaras">
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <ContentStyle>
                            <Paddings Padding="12px" />
                            <Border BorderColor="#859EBF" BorderStyle="Solid" BorderWidth="1px" />
                        </ContentStyle>
                        <TabPages>
                            <dx:TabPage Text="Aguardando análise">
                                <ContentCollection>
                                    <dx:ContentControl runat="server">
                                        <br />
                                        <dx:ASPxGridView ID="gvDocProcAnalise" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" KeyFieldName="Id"
                                            OnCustomUnboundColumnData="gvDocProcAnalise_CustomUnboundColumnData" ClientInstanceName="gvDocProcAnalise"
                                            OnCustomCallback="gvDocProcAnalise_CustomCallback" DataSourceID="odsAguardando">
                                            <Columns>
                                                <dx:GridViewDataTextColumn Caption="Documento" UnboundType="String" Name="DescricaoDocumento"
                                                    FieldName="DescricaoDocumento" VisibleIndex="0">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewCommandColumn Caption="" Visible="true" Width="120px">
                                                    <CustomButtons>
                                                        <dx:GridViewCommandColumnCustomButton Text="Visualizar arquivo(s)">
                                                        </dx:GridViewCommandColumnCustomButton>
                                                    </CustomButtons>
                                                </dx:GridViewCommandColumn>
                                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <ClientSideEvents CustomButtonClick="function(s,e){gvDocProcAnalise.GetRowValues(e.visibleIndex, 'Id', atualizarGridUltArquivo);}" />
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
                                        <asp:ObjectDataSource ID="odsAguardando" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsDocProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAguardando_Selecting" SelectMethod="RetornaListaDocumentosProcessoAnalise" TypeName="FEESC.Model.BLL.Visa.VsDocProcessoBLL" UpdateMethod="Update">
                                            <SelectParameters>
                                                <asp:Parameter Name="idProcesso" Type="Int32" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
                                        <br />
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>
                            <dx:TabPage Text="Aguardando envio">
                                <ContentCollection>
                                    <dx:ContentControl runat="server">
                                        <dx:ASPxButton ID="ASPxButton1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Text="Solicitar novo documento" Width="212px" AutoPostBack="False" UseSubmitBehavior="False">
                                            <ClientSideEvents Click="function(s,e){popupAddDoc.Show();}" />
                                        </dx:ASPxButton>
                                        <br />
                                        <dx:ASPxGridView KeyFieldName="Id" ID="gvDocProcessoAguardEnvio" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Width="100%" EnableRowsCache="false" OnCustomUnboundColumnData="gvDocProcessoAguardEnvio_CustomUnboundColumnData"
                                            ClientInstanceName="gvDocProcessoAguardEnvio" OnCustomCallback="gvDocProcessoAguardEnvio_CustomCallback" DataSourceID="odsAguardEnvio">
                                            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                                </LoadingPanelOnStatusBar>
                                                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                                </LoadingPanel>
                                            </Images>
                                            <Columns>
                                                <dx:GridViewDataTextColumn Caption="Documento" UnboundType="String" Name="DescricaoDocumento"
                                                    FieldName="DescricaoDocumento" VisibleIndex="0">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewCommandColumn Caption="" Visible="true" VisibleIndex="1" Width="120px">
                                                    <CustomButtons>
                                                        <dx:GridViewCommandColumnCustomButton Text="Visualizar arquivo(s)">
                                                        </dx:GridViewCommandColumnCustomButton>
                                                    </CustomButtons>
                                                </dx:GridViewCommandColumn>
                                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <ClientSideEvents CustomButtonClick="function(s,e){gvDocProcessoAguardEnvio.GetRowValues(e.visibleIndex, 'Id', atualizarGridArquivoAguardEnvio);}" />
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
                                        <asp:ObjectDataSource ID="odsAguardEnvio" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsDocProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAguardEnvio_Selecting" SelectMethod="RetornaListaDocumentosProcessoAguardEnvio" TypeName="FEESC.Model.BLL.Visa.VsDocProcessoBLL" UpdateMethod="Update">
                                            <SelectParameters>
                                                <asp:Parameter Name="idProcesso" Type="Int32" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
                                        <br />
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>
                            <dx:TabPage Text="Aprovados">
                                <ContentCollection>
                                    <dx:ContentControl runat="server">
                                        <dx:ASPxGridView KeyFieldName="Id" ID="gvDocProcessoAprovado" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Width="100%" OnCustomUnboundColumnData="gvDocProcessoAprovado_CustomUnboundColumnData"
                                            ClientInstanceName="gvDocProcessoAprovado" OnCustomCallback="gvDocProcessoAprovado_CustomCallback" DataSourceID="odsAprovados">
                                            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                                </LoadingPanelOnStatusBar>
                                                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                                                </LoadingPanel>
                                            </Images>
                                            <Columns>
                                                <dx:GridViewDataTextColumn Caption="Documento" UnboundType="String" Name="DescricaoDocumento"
                                                    FieldName="DescricaoDocumento" VisibleIndex="0">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewCommandColumn Caption="#" Visible="true" VisibleIndex="1" Width="120px">
                                                    <CustomButtons>
                                                        <dx:GridViewCommandColumnCustomButton Text="Visualizar arquivo(s)">
                                                        </dx:GridViewCommandColumnCustomButton>
                                                    </CustomButtons>
                                                </dx:GridViewCommandColumn>
                                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <ClientSideEvents CustomButtonClick="function(s,e){gvDocProcessoAprovado.GetRowValues(e.visibleIndex, 'Id', atualizarGridArquivoAprovado);}" />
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
                                        <asp:ObjectDataSource ID="odsAprovados" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsDocProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAprovados_Selecting" SelectMethod="RetornaListaDocumentosProcessoAprovados" TypeName="FEESC.Model.BLL.Visa.VsDocProcessoBLL" UpdateMethod="Update">
                                            <SelectParameters>
                                                <asp:Parameter Name="idProcesso" Type="Int32" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
                                        <br />
                                    </dx:ContentControl>
                                </ContentCollection>
                            </dx:TabPage>
                        </TabPages>
                        <ClientSideEvents Init="function(s, e) {
	pcAlvaras.SetActiveTab(pcAlvaras.GetTab(0));
}" />
                        <Paddings Padding="2px" PaddingLeft="5px" PaddingRight="5px" />
                        <LoadingPanelStyle ImageSpacing="5px">
                        </LoadingPanelStyle>
                    </dx:ASPxPageControl>
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Ações disponíveis para este alvará"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Font-Bold="True">
                    </dx:ASPxLabel>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Concluir análise" Font-Bold="True" OnInit="FHyperLink1_Init">
                        <ClientSideEvents Click="function(s,e){
	popupConcAnalise.Show();
	memoObsConcAnalise.SetEnabled(false);
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Encaminha/Retirar fiscal do processo" OnInit="FHyperLink2_Init">
                        <ClientSideEvents Click="function(s, e) {
 if(rblAnalisesFisc.GetValue() == 2)
{
	EncFiscSetorPopup.Show();
	cbxListaFisc.PerformCallback();
	gvListaFiscalSet.PerformCallback();
}
else
{
    cbxListaFiscal.PerformCallback();
	hfFiscais.Set(&quot;listaId&quot;,&quot;&quot;);
	gvListaFiscal.PerformCallback();
	popupEncFisc.Show();
}
}" />
                    </cc1:FHyperLink>
                    <%--<br />
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink5" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Retirar fiscal do processo">
                        <ClientSideEvents Click="function(s,e){gvFiscaisProcessoRemover.PerformCallback();popupFiscaisProcessoRetirar.Show();}" />
                    </cc1:FHyperLink>--%>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Visualizar atos do alvará">
                        <ClientSideEvents Click="function(s,e){gvAtosAlvara.PerformCallback(); popupAtosAlvara.Show();}" />
                    </cc1:FHyperLink>
                    <div>
                        <cc1:FHyperLink ID="FHyperLink9" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" OnInit="FHyperLink9_Init" Text="Visualizar atos da inclusão de atividade">
                            <ClientSideEvents Click="function(s,e){gvAtosInclusao.PerformCallback(); popupAtosInclusao.Show();}" />
                        </cc1:FHyperLink>
                    </div>
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Visualizar dados do requerente e contador">
                        <ClientSideEvents Click="function(s,e){gvDadosContato.PerformCallback(); popupDadosContato.Show();}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink ID="hlTecnicos" runat="server"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1"
                        Text="Visualizar técnicos do alvará">
                        <ClientSideEvents Click="function(s, e) {
	gvTecnicos.PerformCallback();
	popupTecnicos.Show();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="FHyperLink6" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Gravar histórico de contato com o requerente"
                        ClientInstanceName="FHyperLink6" OnInit="FHyperLink6_Init">
                        <ClientSideEvents Click="function(s,e)
		{
			cbpGravarHistPopup.PerformCallback();
			popupGravarHist.Show();
		}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink ID="FHyperLink7" runat="server" ClientInstanceName="FHyperLink6"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Cursor="hand" ForeColor="#3390E1" Text="Visualizar histórico de contatos">
                        <ClientSideEvents Click="function(s,e)
		{
			gvListHistProc.PerformCallback();
			popupViewHistProc.Show();
		}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink ID="FHyperLink8" runat="server" ClientInstanceName="FHyperLink6" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" Text="Alterar setor da análise">
                        <ClientSideEvents Click="function(s,e)
		{
			cbxSetoresAnalise.PerformCallback();
			popupAlteraSetor.Show();
		}" />
                    </cc1:FHyperLink>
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
                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Análises de Documentação">
                    </dx:ASPxLabel>
                </TitlePanel>
            </Templates>
            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" ColumnResizeMode="NextColumn" FilterRowMode="OnClick" />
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
            <SettingsText Title="Análises de Documentação" />
            <ClientSideEvents DetailRowExpanding="function(s,e)
{
	hfAlvara.Set('visibleIndex', e.visibleIndex);
	hfAlvara.Set('idAnalise', s.GetRowKey(e.visibleIndex));
	hfFiscais.Clear();	
}" />
            <Columns>
                <dx:GridViewDataTextColumn FieldName="NUMERO_ALVARA" VisibleIndex="6" Caption="Alvará"
                    Width="90px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataDateColumn FieldName="DATA_PETICAO" VisibleIndex="9" Caption="Data Petição"
                    Width="80px">
                    <PropertiesDateEdit Spacing="0">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataComboBoxColumn Caption="Tipo do processo" FieldName="ID_TIPO_PROCESSO" VisibleIndex="1" Width="220px">
                    <PropertiesComboBox ValueType="System.Int32">
                        <Items>
                            <dx:ListEditItem Text="Inicial" Value="2" />
                            <dx:ListEditItem Text="Revalidação" Value="3" />
                            <dx:ListEditItem Text="Inclusão de Responsável Técnico" Value="10" />
                            <dx:ListEditItem Text="Baixa de Responsável Técnico" Value="42" />
                            <dx:ListEditItem Text="Inclusão de atividade" Value="61" />
                            <dx:ListEditItem Text="Baixa de alvará sanitário" Value="7" />
                        </Items>
                    </PropertiesComboBox>
                </dx:GridViewDataComboBoxColumn>
                <dx:GridViewDataTextColumn Caption="Nome" FieldName="NOME" VisibleIndex="4" Width="250px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_PESSOA" VisibleIndex="12" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_ANALISE_DOC_SETOR" VisibleIndex="17"
                    Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Processo" FieldName="PROCESSO" VisibleIndex="0"
                    Width="90px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="CPF/CNPJ" Name="CpfCnpj" FieldName="CpfCnpj"
                    VisibleIndex="3" UnboundType="String" Width="130px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="CMC" FieldName="CMC" VisibleIndex="5" Width="50px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_SETOR" Visible="false" VisibleIndex="11">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="false"
                    VisibleIndex="18">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_ALVARA_SANITARIO" Visible="false"
                    VisibleIndex="19">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Qtd. Docs. Análise" FieldName="QtdDocsAnalise"
                    Name="QtdDocsAnalise" UnboundType="String" VisibleIndex="2" Width="115px">
                    <CellStyle HorizontalAlign="Right">
                    </CellStyle>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataCheckColumn Caption="Aprovado" FieldName="APROVADO" VisibleIndex="10"
                    Width="70px">
                    <PropertiesCheckEdit ValueChecked="1" ValueType="System.Int32" ValueUnchecked="0">
                    </PropertiesCheckEdit>
                </dx:GridViewDataCheckColumn>
                <dx:GridViewDataTextColumn FieldName="ID_INCLUSAO" Visible="False"
                    VisibleIndex="15">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ID_BAIXA" Visible="False"
                    VisibleIndex="16">
                </dx:GridViewDataTextColumn>
                <dx:GridViewCommandColumn ShowApplyFilterButton="True" VisibleIndex="20" Width="60px">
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
        <dx:ASPxHiddenField ID="hfAlvara" runat="server" ClientInstanceName="hfAlvara">
        </dx:ASPxHiddenField>
        <cc1:FSqlDataSource ID="FSqlDataSource1" runat="server">
        </cc1:FSqlDataSource>
        <dx:ASPxPopupControl ID="popupAlteraSetor" runat="server" Theme="Office2010Blue" Width="400px" ClientInstanceName="popupAlteraSetor" HeaderText="Alterar setor" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Setor: " Theme="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="cbxSetoresAnalise" runat="server" Theme="Office2010Blue" Width="300px" ClientInstanceName="cbxSetoresAnalise" DataSourceID="odsSetores" OnCallback="cbxSetoresAnalise_Callback" SelectedIndex="0" TextField="Descricao" ValueField="Id">
                                </dx:ASPxComboBox>
                                <asp:ObjectDataSource ID="odsSetores" runat="server" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaSetoresVisa" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                            </td>
                        </tr>
                    </table>
                    <div align="center">
                        <dx:ASPxButton ID="ASPxButton2" runat="server" AutoPostBack="False" Text="Alterar" Theme="Office2010Blue">
                            <ClientSideEvents Click="function(s, e) {
	cbAlteraSetor.PerformCallback();
}" />
                        </dx:ASPxButton>
                        <dx:ASPxCallback ID="cbAlteraSetor" runat="server" ClientInstanceName="cbAlteraSetor" OnCallback="cbAlteraSetor_Callback">
                            <ClientSideEvents CallbackComplete="function(s, e) {
	popupAlteraSetor.Hide();
	hfAlvara.Clear();
	gvAlvaras.PerformCallback();
}" />
                        </dx:ASPxCallback>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupAvisoConc" runat="server" Theme="Office2010Blue" Width="650px" HeaderText="Atenção" ClientInstanceName="popupAvisoConc" OnWindowCallback="popupAvisoConc_WindowCallback" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" CloseAction="CloseButton">
            <ClientSideEvents EndCallback="function(s, e) {
	popupAvisoConc.UpdatePosition();
}" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxLabel ID="lbTextMensagem" runat="server">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <dx:ASPxLabel ID="lbDadosContatClient" runat="server" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lbDadosContatCont" runat="server" Theme="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Motivo da análise" Font-Bold="True">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="lbAnaliseMot" runat="server" Theme="Office2010Blue" Width="100%" Wrap="True">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <dx:ASPxLabel ID="lbTextTableAviso" runat="server">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <asp:Table ID="tbListaDocsAnalise" runat="server" Width="100%">
                    </asp:Table>

                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupConcAnalise" runat="server" Theme="Office2010Blue" Width="800px" ClientInstanceName="popupConcAnalise" HeaderText="Concluir análise" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <ClientSideEvents Shown="function(s, e) {
	cbpDefAnalise.PerformCallback();
}" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxCallbackPanel ID="cbpDefAnalise" runat="server" Width="100%" ClientInstanceName="cbpDefAnalise" OnCallback="cbpDefAnalise_Callback">
                        <PanelCollection>
                            <dx:PanelContent runat="server">

                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Estado: " Theme="Office2010Blue">
                                            </dx:ASPxLabel>
                                        </td>
                                        <td>

                                            <dx:ASPxComboBox ID="cbxAnaliseStats" runat="server" Theme="Office2010Blue" SelectedIndex="0" ValueType="System.Int32" ClientInstanceName="cbxAnaliseStats">
                                                <ClientSideEvents ValueChanged="function(s, e) {
	if(cbxAnaliseStats.GetValue() == 0)
		memoObsConcAnalise.SetEnabled(false);
	else
		memoObsConcAnalise.SetEnabled(true);
}" />
                                                <Items>
                                                    <dx:ListEditItem Selected="True" Text="Deferido" Value="0" />
                                                    <dx:ListEditItem Text="Indeferido" Value="1" />
                                                </Items>
                                            </dx:ASPxComboBox>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Observações:" Theme="Office2010Blue">
                                </dx:ASPxLabel>
                                <br />
                                <dx:ASPxMemo ID="memoObsConcAnalise" runat="server" Height="71px" Theme="Office2010Blue" Width="100%" ClientInstanceName="memoObsConcAnalise">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="groupAnalise">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxMemo>

                                <br />
                                <dx:ASPxButton ID="btnConcAnalise" runat="server" Text="Concluir" Theme="Office2010Blue" ValidationGroup="groupAnalise" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	if(cbxAnaliseStats.GetValue() == 0)
		cbConcAnalise.PerformCallback();
	else if(ASPxClientEdit.ValidateGroup(&quot;groupAnalise&quot;))
		cbConcAnalise.PerformCallback();
}"
                                        Init="function(s, e) {
	if(cbxAnaliseStats.GetValue() == 0)
		memoObsConcAnalise.SetText('');
}" />
                                </dx:ASPxButton>
                                <dx:ASPxCallback ID="cbConcAnalise" runat="server" ClientInstanceName="cbConcAnalise" OnCallback="cbConcAnalise_Callback">
                                    <ClientSideEvents EndCallback="function(s, e) {

}"
                                        CallbackComplete="function(s, e) {
	if(e.result == &quot;close&quot;)
	{
		popupConcAnalise.Hide();
		gvAlvaras.PerformCallback();
	}
    else
   {
		popupConcAnalise.Hide();
		gvAlvaras.PerformCallback();
		popupAvisoConc.Show();
        popupAvisoConc.PerformCallback(e.result);
   }
}" />
                                </dx:ASPxCallback>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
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
                            <dx:GridViewDataTextColumn Caption="Nome" FieldName="Pessoa.Nome"
                                VisibleIndex="1">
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
                        OnSelecting="odsTecnicos_Selecting"
                        TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL">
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
        <dx:ASPxPopupControl ID="EncFiscSetorPopup" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            ClientInstanceName="EncFiscSetorPopup" HeaderText="Encaminha/Retirar fiscal do processo"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="700px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <table>
                        <tr>
                            <%-- <td>
                                <dx:ASPxLabel ID="lbSetores0" runat="server" ClientInstanceName="lbSetores" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="Setores">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="cbxSetoresComum" runat="server" ClientInstanceName="cbxSetoresComum"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    DataSourceID="odsSetoresComumUser" OnCallback="cbxSetoresComum_Callback" Spacing="0"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" TextField="Descricao"
                                    ValueField="Id" ValueType="System.Int32">
                                    <ClientSideEvents EndCallback="function(s, e) {
	cbxListaFisc.PerformCallback();
}"
                                        SelectedIndexChanged="function(s, e) {
	cbxListaFisc.PerformCallback();
}" />
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </dx:ASPxComboBox>
                            </td>--%>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Fiscal">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="cbxListaFisc" runat="server" ClientInstanceName="cbxListaFisc"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                    DataSourceID="odsFiscalSetor" OnCallback="cbxListaFisc_Callback" Spacing="0"
                                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" TextField="Fiscal"
                                    ValueField="Id" ValueType="System.Int32" Width="300px">
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                    <ValidationSettings Display="Dynamic" ValidationGroup="groupEnc">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </td>
                            <td>
                                <dx:ASPxButton ID="btnAddFiscal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Adicionar" ValidationGroup="groupEnc" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	cbEncFiscSet.PerformCallback();
}" />
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                    <asp:ObjectDataSource ID="odsFiscalSetor" runat="server" OnSelecting="odsFiscalSetor_Selecting"
                        SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idSetor" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <asp:ObjectDataSource ID="odsSetoresComumUser" runat="server" OnSelecting="odsSetoresComumUser_Selecting"
                        SelectMethod="RetornaSetoresEmComum" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idAlvara" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <dx:ASPxCallback ID="cbEncFiscSet" runat="server" ClientInstanceName="cbEncFiscSet"
                        OnCallback="cbEncFiscSet_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != &quot;error&quot;)
		gvListaFiscalSet.PerformCallback();
	else
		MostrarAvisoPopup('Este fiscal já foi adicionado a esta ocorrência.');

}" />
                    </dx:ASPxCallback>
                    <br />
                    <dx:ASPxGridView ID="gvListaFiscalSet" runat="server" AutoGenerateColumns="False"
                        ClientInstanceName="gvListaFiscalSet" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" OnCustomCallback="gvListaFiscalSet_CustomCallback"
                        Width="100%" DataSourceID="odsFiscProc" KeyFieldName="Id">
                        <Columns>
                            <dx:GridViewDataTextColumn Caption="Fiscal.Id" FieldName="Fiscal.Id" Name="Fiscal.Id"
                                Visible="False" VisibleIndex="0">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn ShowDeleteButton="true" VisibleIndex="1" Width="60px">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Nome" FieldName="Fiscal.Usuario.Nome" VisibleIndex="2">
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
                    <asp:ObjectDataSource ID="odsFiscProc" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAnaliseDocFiscalCDL"
                        OnSelecting="odsFiscProc_Selecting" SelectMethod="RetornaFiscaisSetorAnalise"
                        DeleteMethod="Delete" TypeName="FEESC.Model.BLL.Visa.VsAnaliseDocFiscalBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idSetor" Type="Int32" />
                            <asp:Parameter Name="idProcesso" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <ClientSideEvents Closing="function(s, e) {

}" />
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupViewHistProc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Visualizar histórico de contatos"
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="800px"
            ClientInstanceName="popupViewHistProc" Modal="True" PopupHorizontalAlign="WindowCenter"
            PopupVerticalAlign="WindowCenter" AllowDragging="True">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxGridView ID="gvListHistProc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" ClientInstanceName="gvListHistProc"
                        DataSourceID="odsHistProc" OnCustomCallback="gvListHistProc_CustomCallback" AutoGenerateColumns="False"
                        KeyFieldName="Id" OnDetailRowExpandedChanged="gvListHistProc_DetailRowExpandedChanged">
                        <Templates>
                            <DetailRow>
                                <dx:ASPxLabel ID="lbDesc" runat="server" Text="Descrição:">
                                </dx:ASPxLabel>
                                <dx:ASPxMemo ID="lbDescHist" runat="server" ClientInstanceName="lbDescHist" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Height="150px" ReadOnly="True" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="100%">
                                </dx:ASPxMemo>
                            </DetailRow>
                        </Templates>
                        <Columns>
                            <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="0">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Usuário" FieldName="Usuario.Nome" VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Data" FieldName="Data" VisibleIndex="2" SortIndex="0"
                                SortOrder="Descending">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Processo" FieldName="Processo" Visible="False"
                                VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="4"
                                Width="250px" UnboundType="String">
                                <PropertiesTextEdit MaxLength="40">
                                    <Style Wrap="True">
                                        </Style>
                                </PropertiesTextEdit>
                                <EditCellStyle Wrap="False">
                                </EditCellStyle>
                                <CellStyle Wrap="False">
                                </CellStyle>
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfHistProc.Set('visibleIndex', e.visibleIndex);
}" />
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
                        <Settings UseFixedTableLayout="True" />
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
                            <Table Wrap="False">
                            </Table>
                            <Row Wrap="False">
                            </Row>
                            <AlternatingRow Wrap="False">
                            </AlternatingRow>
                            <Cell Wrap="False">
                            </Cell>
                            <%--<CustomizationWindow Wrap="False">
                            </CustomizationWindow>--%>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                            <CommandColumn Wrap="False">
                            </CommandColumn>
                            <CommandColumnItem Wrap="False">
                            </CommandColumnItem>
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
                    <asp:ObjectDataSource ID="odsHistProc" runat="server" SelectMethod="RetornaHistProc"
                        TypeName="FEESC.Model.BLL.Visa.VsProcessoHistoricoBLL" OnSelecting="odsHistProc_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="idProc" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <dx:ASPxHiddenField ID="hfHistProc" runat="server" ClientInstanceName="hfHistProc">
                    </dx:ASPxHiddenField>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupGravarHist" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            ClientInstanceName="popupGravarHist" HeaderText="Gravar histórico de contato com o requerente"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
            Width="800px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <dx:ASPxCallbackPanel ID="cbpGravarHistPopup" runat="server" ClientInstanceName="cbpGravarHistPopup"
                        OnCallback="cbpGravarHistPopup_Callback" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue">
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <LoadingPanelStyle ImageSpacing="5px">
                        </LoadingPanelStyle>
                        <PanelCollection>
                            <dx:PanelContent ID="PanelContent1" runat="server">
                                <table>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="lbUser" runat="server" ClientInstanceName="lbUser" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Usuário (a):">
                                            </dx:ASPxLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <br />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <dx:ASPxLabel ID="lbData" runat="server" ClientInstanceName="lbData" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Data do histórico:">
                                            </dx:ASPxLabel>
                                        </td>
                                    </tr>
                                </table>
                            </dx:PanelContent>
                        </PanelCollection>
                    </dx:ASPxCallbackPanel>
                    <br />
                    <dx:ASPxMemo ID="memTextHist" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Height="71px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="100%" ClientInstanceName="memTextHist">
                        <ValidationSettings Display="Dynamic" ValidationGroup="valGroupGravarHist">
                            <RequiredField IsRequired="True" />
                        </ValidationSettings>
                    </dx:ASPxMemo>
                    <br />
                    <dx:ASPxButton ID="btnGravarHist" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Gravar" ClientInstanceName="btnGravarHist" OnClick="btnGravarHist_Click"
                        ValidationGroup="valGroupGravarHist">
                        <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('AddOcorrenciaGroup'))
		loadGravarHist.Show();
}" />
                    </dx:ASPxButton>
                    <dx:ASPxLoadingPanel ID="loadGravarHist" runat="server" ClientInstanceName="loadGravarHist"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        ImageSpacing="5px">
                        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </Image>
                    </dx:ASPxLoadingPanel>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
    </div>
    <dx:ASPxPopupControl ID="popupEncFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="600px" HeaderText="Encaminhar para fiscal" ClientInstanceName="popupEncFisc"
        Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <%--                        <td>
                            <dx:ASPxLabel ID="lbSetores" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Text="Setores" ClientInstanceName="lbSetores">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxComboBox ID="cbxSetoresPopup" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                TextField="Descricao" ValueField="Id" ClientInstanceName="cbxSetoresPopup" DataSourceID="odsSetoresComum"
                                OnCallback="cbxSetoresPopup_Callback" ValueType="System.Int32">
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbxListaFiscal.PerformCallback();
}"
                                    EndCallback="function(s, e) {

}" />
                                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                </LoadingPanelImage>
                                <LoadingPanelStyle ImageSpacing="5px">
                                </LoadingPanelStyle>
                                <ButtonStyle Width="13px">
                                </ButtonStyle>
                            </dx:ASPxComboBox>
                        </td>--%>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Fiscal">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxComboBox ID="cbxListaFiscal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="300px" DataSourceID="odsFiscalSetores" TextField="Fiscal" ValueField="Id"
                                ValueType="System.Int32" ClientInstanceName="cbxListaFiscal" OnCallback="cbxListaFiscal_Callback">
                                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                </LoadingPanelImage>
                                <LoadingPanelStyle ImageSpacing="5px">
                                </LoadingPanelStyle>
                                <ButtonStyle Width="13px">
                                </ButtonStyle>
                                <ValidationSettings Display="Dynamic" ValidationGroup="groupEnc">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxComboBox>
                        </td>
                        <td>
                            <dx:ASPxButton ID="addFiscalBnt" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Adicionar" ValidationGroup="groupEnc" AutoPostBack="False">
                                <ClientSideEvents Click="function(s, e) {
	addFiscInList(cbxListaFiscal.GetValue());
	gvListaFiscal.PerformCallback();
}" />
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
                <br />
                <dx:ASPxHiddenField ID="hfFiscais" runat="server" ClientInstanceName="hfFiscais">
                </dx:ASPxHiddenField>
                <asp:ObjectDataSource ID="odsFiscalSetores" runat="server" SelectMethod="RetornaFiscalSetor"
                    TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL" OnSelecting="odsFiscalSetores_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="idSetor" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <asp:ObjectDataSource ID="odsSetoresComum" runat="server" SelectMethod="RetornaSetoresEmComum"
                    TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL" OnSelecting="odsSetoresComum_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="idAlvara" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <dx:ASPxGridView ID="gvListaFiscal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvListaFiscal"
                    OnCustomCallback="gvListaFiscal_CustomCallback">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
	gvListaFiscal.GetRowValues(e.visibleIndex, 'Id', removeFisc);
	gvListaFiscal.PerformCallback();
}" />
                    <Columns>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Fiscal.Usuario.Nome" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewCommandColumn Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="2" Width="45px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="btnExc" Text="Deletar">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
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
                <br />
                <dx:ASPxButton ID="gravarFiscBtn" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Gravar" ValidationGroup="groupEnc" AutoPostBack="False">
                    <ClientSideEvents Click="function(s, e) {
	cbGravaFiscs.PerformCallback();
	popupEncFisc.Hide();
	gvAlvaras.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbGravaFiscs" runat="server" ClientInstanceName="cbGravaFiscs" OnCallback="cbGravaFiscs_Callback">
                </dx:ASPxCallback>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <br />
    <div>
        <dx:ASPxPopupControl ID="popupIndef" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Motivo do Indeferimento"
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="600px"
            Modal="True" PopupVerticalAlign="WindowCenter" ClientInstanceName="popupIndef"
            PopupHorizontalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <table width="100%">
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Informe o motivo do indeferimento"
                                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxMemo ID="memoIndeferimento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Height="71px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="100%" ClientInstanceName="memoIndeferimento">
                                    <ValidationSettings ValidationGroup="validarmemo" Display="Dynamic">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxMemo>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxButton ID="btGravarMotIndef" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Gravar motivo" Width="169px" ValidationGroup="validarmemo" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	cbGravarMot.PerformCallback();
}" />
                                </dx:ASPxButton>
                                <dx:ASPxHiddenField ID="hfMotIndef" runat="server" ClientInstanceName="hfMotIndef">
                                </dx:ASPxHiddenField>
                                <dx:ASPxCallback ID="cbGravarMot" runat="server" ClientInstanceName="cbGravarMot" OnCallback="cbGravarMot_Callback">
                                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupIndef.Hide();
	popupArquivo.Hide();
	gvAlvaras.PerformCallback();
	gvDocProcessoAguardEnvio.PerformCallback();
	gvDocProcessoAprovado.PerformCallback();
	gvDocProcAnalise.PerformCallback();
}" />
                                </dx:ASPxCallback>
                            </td>
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupAddDoc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="400px" HeaderText="Adicionar Documento" ClientInstanceName="popupAddDoc"
            Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Documento" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="cbxDocumento" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" DataSourceID="odsDocumento" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="300px" DropDownRows="15" DropDownWidth="300px" IncrementalFilteringMode="Contains"
                                    TextField="Descricao" ValueField="Id" ValueType="System.Int32">
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                    <ValidationSettings Display="Dynamic" ValidationGroup="validarcombodoc">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <dx:ASPxButton ID="btAddDoc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Adicionar documento" ValidationGroup="validarcombodoc" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('validarcombodoc'))
		cbAddDoc.PerformCallback();
}" />
                                </dx:ASPxButton>
                                <dx:ASPxCallback ID="cbAddDoc" runat="server" ClientInstanceName="cbAddDoc" OnCallback="cbAddDoc_Callback">
                                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupAddDoc.Hide();
	gvDocProcessoAguardEnvio.PerformCallback();
}" />
                                </dx:ASPxCallback>
                            </td>
                        </tr>
                    </table>
                    <asp:ObjectDataSource ID="odsDocumento" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL">
                        <SelectParameters>
                            <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupArquivo" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Arquivos" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px" ClientInstanceName="popupArquivo" Modal="True" PopupHorizontalAlign="WindowCenter"
            PopupVerticalAlign="WindowCenter">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server">
                    <dx:ASPxGridView ID="gvUltArquivo" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" OnCustomCallback="gvUltArquivo_CustomCallback"
                        ClientInstanceName="gvUltArquivo" OnCustomUnboundColumnData="gvUltArquivo_CustomUnboundColumnData"
                        OnCustomButtonCallback="gvUltArquivo_CustomButtonCallback">
                        <Settings ShowTitlePanel="true" />
                        <SettingsText Title="Último arquivo enviado" />
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
                        <SettingsPager Mode="ShowAllRecords" PageSize="1">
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
                        <ClientSideEvents CustomButtonClick="function(s,e){gvUltArquivoCustomButtonClick(s,e);}"
                            EndCallback="function(s,e){gvUltArquivoEndCallback(s,e);}" />
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Id_doc_processo" VisibleIndex="2" Visible="False">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn FieldName="Data_recebimento" VisibleIndex="7" Caption="Dt. Envio"
                                Width="80px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataCheckColumn FieldName="Deferido" VisibleIndex="4" Width="60px">
                            </dx:GridViewDataCheckColumn>
                            <dx:GridViewDataTextColumn FieldName="Descricao_deferido" VisibleIndex="5" Caption="Descrição Indeferimento">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn FieldName="Data_deferimento" VisibleIndex="6" Caption="Dt. Deferimento"
                                Width="110px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Visible="False" Width="50px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Pessoa" FieldName="Pessoa" UnboundType="String"
                                VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn VisibleIndex="0" Width="120px" Caption="#">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="baixarArquivoUlt" Text="Visualizar arquivo">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                            <dx:GridViewCommandColumn VisibleIndex="0" Width="120px" Caption="#">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="aprovarArquivo" Text="Aprovar">
                                    </dx:GridViewCommandColumnCustomButton>
                                    <dx:GridViewCommandColumnCustomButton ID="reprovarArquivo" Text="Reprovar">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                        </Columns>
                    </dx:ASPxGridView>
                    <br />
                    <dx:ASPxGridView ID="gvArquivosHist" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" ClientInstanceName="gvArquivosHist"
                        OnCustomCallback="gvArquivosHist_CustomCallback" OnCustomUnboundColumnData="gvArquivosHist_CustomUnboundColumnData"
                        OnCustomButtonCallback="gvArquivosHist_CustomButtonCallback">
                        <Settings ShowTitlePanel="true" />
                        <SettingsText Title="Arquivos enviados anteriormente" />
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
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Id_doc_processo" VisibleIndex="2" Visible="False">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn FieldName="Data_recebimento" VisibleIndex="7" Caption="Dt. Envio"
                                Width="80px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataCheckColumn FieldName="Deferido" VisibleIndex="4" Width="60px">
                            </dx:GridViewDataCheckColumn>
                            <dx:GridViewDataTextColumn FieldName="Descricao_deferido" VisibleIndex="5" Caption="Descrição Indeferimento">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataDateColumn FieldName="Data_deferimento" VisibleIndex="6" Caption="Dt. Deferimento"
                                Width="110px">
                                <PropertiesDateEdit Spacing="0">
                                </PropertiesDateEdit>
                            </dx:GridViewDataDateColumn>
                            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Visible="False" Width="50px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Pessoa" FieldName="Pessoa" UnboundType="String"
                                VisibleIndex="3">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewCommandColumn ShowClearFilterButton="true" VisibleIndex="0" Width="120px" Caption="#">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton ID="GridViewCommandColumnCustomButton4" Text="Visualizar arquivo">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                        </Columns>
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
            Width="800px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
                    <dx:ASPxGridView ID="gvAtosAlvara" runat="server" ClientInstanceName="gvAtosAlvara"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Width="100%" AutoGenerateColumns="False" DataSourceID="odsAtosAlvara" OnCustomCallback="gvAtosAlvara_CustomCallback">
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="0"
                                Width="100px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="1">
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
                    <asp:ObjectDataSource ID="odsAtosAlvara" runat="server" OnSelecting="odsAtosAlvara_Selecting"
                        SelectMethod="RetornaAtosDoAlvara" TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioAtoBLL">
                        <SelectParameters>
                            <asp:Parameter Name="idAlvara" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupAtosInclusao" runat="server" ClientInstanceName="popupAtosInclusao"
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
            EnableHotTrack="False" HeaderText="Atos da inclusão de atividade" Modal="True" PopupHorizontalAlign="WindowCenter"
            PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl6" runat="server">
                    <dx:ASPxGridView ID="gvAtosInclusao" runat="server" ClientInstanceName="gvAtosInclusao"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Width="100%" AutoGenerateColumns="False" DataSourceID="odsAtosInclusao" OnCustomCallback="gvAtosInclusao_CustomCallback">
                        <Columns>
                            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="6">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="1"
                                Width="65px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn FieldName="Quantidade" ShowInCustomizationForm="True" VisibleIndex="5" Width="75px">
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
        <dx:ASPxPopupControl ID="popupFiscaisProcessoRetirar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Retirar Fiscais do Processo"
            PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
            Width="800px" ClientInstanceName="popupFiscaisProcessoRetirar" Modal="True">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl5" runat="server">
                    <dx:ASPxGridView ID="gvFiscaisProcessoRemover" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" DataSourceID="odsFiscaisProcesso" Width="100%" AutoGenerateColumns="False"
                        ClientInstanceName="gvFiscaisProcessoRemover" OnCustomCallback="gvFiscaisProcessoRemover_CustomCallback"
                        KeyFieldName="Id">
                        <Columns>
                            <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0" Width="50px">
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                        </Columns>
                        <Settings ShowTitlePanel="True" />
                        <SettingsText Title="Fiscais" />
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
                    <asp:ObjectDataSource ID="odsFiscaisProcesso" runat="server" SelectMethod="RetornaFiscaisSetorAnalise"
                        TypeName="FEESC.Model.BLL.Visa.VsAnaliseDocFiscalBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAnaliseDocFiscalCDL"
                        OnSelecting="odsFiscaisProcesso_Selecting">
                        <SelectParameters>
                            <asp:Parameter Name="idSetor" Type="Int32" />
                            <asp:Parameter Name="idProcesso" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                    <br />
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxButton ID="btRemoverFiscais" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Remover fiscais selecionados" OnClick="btRemoverFiscais_Click">
                                </dx:ASPxButton>
                            </td>
                            <td>
                                <dx:ASPxButton ID="btCancelarRemoverFiscais" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Cancelar" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) {
	popupFiscaisProcessoRetirar.Hide();
}" />
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
    </div>
</asp:Content>
