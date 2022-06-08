<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcAtosFiscalizacao.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcAtosFiscalizacao" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxRoundPanel ID="rdpAtosPrinc" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Atos" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvAtos" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvAtos" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DataSourceID="odsAtosUniversal" EnableRowsCache="False" KeyFieldName="Id" OnCustomCallback="gvAtos_CustomCallback" Theme="MetropolisBlue" Width="100%">
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="0" Width="80px"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="1"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Quantidade" FieldName="Quantidade" VisibleIndex="3" Width="80px"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="2" Width="135px">
                        <PropertiesComboBox>
                            <Items>
                                <dx:ListEditItem Text="Inativado pelo fiscal" Value="3" />
                                <dx:ListEditItem Text="Ativo adicionado pelo fiscal" Value="2" />
                                <dx:ListEditItem Text="Ativo" Value="1" />
                            </Items>
                        </PropertiesComboBox>
                    </dx:GridViewDataComboBoxColumn>
                    <dx:GridViewCommandColumn ButtonType="Image" Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="4" Width="60px">
                        <CustomButtons>
                            <dx:GridViewCommandColumnCustomButton ID="btnAtivar">
                                <Image IconID="actions_apply_16x16office2013" ToolTip="Ativar">
                                </Image>
                            </dx:GridViewCommandColumnCustomButton>
                            <dx:GridViewCommandColumnCustomButton ID="btnInativar">
                                <Image IconID="actions_cancel_16x16office2013" ToolTip="Inativar">
                                </Image>
                            </dx:GridViewCommandColumnCustomButton>
                        </CustomButtons>
                    </dx:GridViewCommandColumn>
                </Columns>

                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanelOnStatusBar>

                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                </Images>

                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                </ImagesFilterControl>

                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px"></Header>

                    <LoadingPanel ImageSpacing="5px"></LoadingPanel>
                </Styles>

                <StylesPager>
                    <PageNumber ForeColor="#3E4846"></PageNumber>

                    <Summary ForeColor="#1E395B"></Summary>
                </StylesPager>

                <ClientSideEvents CustomButtonClick="function(s, e) {
	cbFuncaoAtos.PerformCallback(gvAtos.GetRowKey(e.visibleIndex) + ';' + e.buttonID);
}" />

                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px"></ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
            <dx:ASPxHyperLink ID="hlAddAtoProcesso" runat="server" Cursor="pointer" Font-Bold="True" Text="Adicionar um ato" Theme="MetropolisBlue" OnLoad="hlAddAtoProcesso_Load">
                <ClientSideEvents Click="function(s, e) {
	popupAddAtoFisc.Show();
}" />
            </dx:ASPxHyperLink>
            <asp:ObjectDataSource ID="odsAtosUniversal" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAtosUniversal_Selecting" SelectMethod="RetornaAtorPorProcessoETipoProcesso" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update">
                <SelectParameters>
                     <asp:Parameter Name="alvaraSanitario" Type="Object" />
                    <asp:Parameter Name="licencaTransporte" Type="Object" />
                    <asp:Parameter Name="tipoProcesso" Type="Object" />
                    <asp:Parameter Name="processo" Type="Object" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <dx:ASPxCallback ID="cbFuncaoAtos" runat="server" ClientInstanceName="cbFuncaoAtos" OnCallback="cbFuncaoAtos_Callback">
                <ClientSideEvents CallbackComplete="function(s, e) {
    gvAtos.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',300,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',300,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
            </dx:ASPxCallback>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>
<br />
<dx:ASPxPanel ID="pAtosInseridos" runat="server" ClientInstanceName="pAtosInseridos" OnInit="pAtosInseridos_Init" Width="100%">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="rdpAtosInc" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Atos inseridos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxGridView ID="gvAtosInseridos" runat="server" KeyFieldName="Id" AutoGenerateColumns="False" ClientInstanceName="gvAtosInseridos" DataSourceID="odsAtosInseridos" EnableTheming="True" OnCustomCallback="gvAtosInseridos_CustomCallback" Theme="MetropolisBlue" Width="100%">
                            <ClientSideEvents CustomButtonClick="function(s, e) {
		cbFuncaoAtosInc.PerformCallback(gvAtosInseridos.GetRowKey(e.visibleIndex) + ';' + e.buttonID);
}" />
                            <Columns>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="6">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Código" FieldName="Ato.Codigo" VisibleIndex="1" Width="65px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Ato.Descricao" VisibleIndex="2">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="3" Width="135px">
                                    <PropertiesComboBox>
                                        <Items>
                                            <dx:ListEditItem Text="Inativado pelo fiscal" Value="3" />
                                            <dx:ListEditItem Text="Ativo adicionado pelo fiscal" Value="2" />
                                            <dx:ListEditItem Text="Ativo" Value="1" />
                                        </Items>
                                    </PropertiesComboBox>
                                </dx:GridViewDataComboBoxColumn>
                                <dx:GridViewDataTextColumn FieldName="Quantidade" ShowInCustomizationForm="True" VisibleIndex="4" Width="75px">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewCommandColumn ButtonType="Image" Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="5" Width="60px">
                                    <CustomButtons>
                                        <dx:GridViewCommandColumnCustomButton ID="btnAtivarInc">
                                            <Image IconID="actions_apply_16x16office2013" ToolTip="Ativar">
                                            </Image>
                                        </dx:GridViewCommandColumnCustomButton>
                                        <dx:GridViewCommandColumnCustomButton ID="btnInativarInc">
                                            <Image IconID="actions_cancel_16x16office2013" ToolTip="Inativar">
                                            </Image>
                                        </dx:GridViewCommandColumnCustomButton>
                                    </CustomButtons>
                                </dx:GridViewCommandColumn>
                            </Columns>
                        </dx:ASPxGridView>
                        <dx:ASPxHyperLink ID="ASPxHyperLink3" runat="server" Cursor="pointer" Font-Bold="True" Text="Adicionar um ato" Theme="MetropolisBlue">
                            <ClientSideEvents Click="function(s, e) {
	popupAddAtoFisc.Show();
}" />
                        </dx:ASPxHyperLink>
                        <asp:ObjectDataSource ID="odsAtosInseridos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvaraInclusaoAtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAtosInseridos_Selecting" SelectMethod="RetornaItensPorInclusaoAtividade" TypeName="FEESC.Model.BLL.Visa.VsAlvaraInclusaoAtoBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter Name="idInclusao" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <dx:ASPxCallback ID="cbFuncaoAtosInc" runat="server" ClientInstanceName="cbFuncaoAtosInc" OnCallback="cbFuncaoAtosInc_Callback">
                                            <ClientSideEvents CallbackComplete="function(s, e) {
    gvAtosInseridos.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',300,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',300,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                        </dx:ASPxCallback>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxPanel>

<dx:ASPxPopupControl ID="popupAddAtoFisc" runat="server" ClientInstanceName="popupAddAtoFisc" HeaderText="Adicionar um novo ato" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="550px">
    <ClientSideEvents PopUp="function(s, e) {
	        btnCriarAto.SetEnabled(false);
       	        spQtdAto.SetEnabled(false);
	        glAtos.SetValue(null);
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpAddAtos" runat="server" Width="100%" ClientInstanceName="cbpAddAtos" OnCallback="cbpAddAtos_Callback" Theme="MetropolisBlue">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table width="100%">
                            <tr>
                                <td>
                                    <dx:ASPxGridLookup ID="glAtos" runat="server" Caption="Ato" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="glAtos" DataSourceID="odsAtosFiscalizacao" KeyFieldName="Id" OnLoad="glAtos_Load" TextFormatString="{1} - {2}">
                                        <GridViewProperties>
                                            <SettingsBehavior AllowFocusedRow="True" AllowSelectSingleRowOnly="True" />
                                            <SettingsPager PageSize="5">
                                            </SettingsPager>
                                            <SettingsText ContextMenuShowSearchPanel="Pesquisar nos atos..." SearchPanelEditorNullText="Pesquisar nos atos..." />
                                            <SettingsSearchPanel Visible="True" />
                                        </GridViewProperties>
                                        <Columns>
                                            <dx:GridViewDataCheckColumn FieldName="RequerQtdade" ShowInCustomizationForm="True" VisibleIndex="3" Caption="Requer Qtd">
                                            </dx:GridViewDataCheckColumn>
                                            <dx:GridViewDataTextColumn FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="1" Caption="Código">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="2" Caption="Descrição">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="0" Visible="False">
                                            </dx:GridViewDataTextColumn>
                                        </Columns>
                                        <ClientSideEvents ValueChanged="function(s, e) {
        cbpAddAtos.PerformCallback();
        btnCriarAto.SetEnabled(s.GetText());
}" />
                                        <ClearButton DisplayMode="OnHover">
                                        </ClearButton>
                                        <CaptionSettings VerticalAlign="Middle" />
                                        <ValidationSettings Display="Dynamic" ValidationGroup="gpAdicionarAto">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxGridLookup>
                                </td>
                                <td width="75px">
                                    <dx:ASPxSpinEdit ID="spQtdAto" runat="server" Caption="Quantidade" Number="0" Theme="MetropolisBlue" Width="50px" ClientInstanceName="spQtdAto" MaxValue="9999">
                                        <CaptionSettings VerticalAlign="Middle" />
                                        <ValidationSettings Display="Dynamic" ValidationGroup="gpAdicionarAto">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxSpinEdit>
                                </td>
                            </tr>
                        </table>
                        <div align="center">
                            <br />
                            <dx:ASPxButton ID="btnCriarAto" ClientInstanceName="btnCriarAto" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {
if(ASPxClientEdit.ValidateGroup('gpAdicionarAto'))
    MostrarFLoadingPanel();
	cbAdicionarNovoAto.PerformCallback();
}" />
                            </dx:ASPxButton>
                            <dx:ASPxCallback ID="cbAdicionarNovoAto" runat="server" ClientInstanceName="cbAdicionarNovoAto" OnCallback="cbAdicionarNovoAto_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
    EsconderFLoadingPanel();
    popupAddAtoFisc.Hide();
    cbConteudoPag.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',300,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',300,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                            </dx:ASPxCallback>
                            <asp:ObjectDataSource ID="odsAtosFiscalizacao" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="GetAtoAtivo" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>


