<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcDocumentosProcesso.ascx.cs" Inherits="Visa.Pages.Analise.UserControls.UcDocumentosProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcEnvioAnalise.ascx" TagName="UcEnvioAnalise" TagPrefix="uc2" %>
<%@ Register Src="~/Pages/Analise/UserControls/UcImprimirCapaProcesso.ascx" TagPrefix="uc1" TagName="UcImprimirCapaProcesso" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<dx:ASPxRoundPanel ID="rdpDocumentos" runat="server" HeaderText="Documentos" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%" AllowCollapsingByHeaderClick="True">
    <PanelCollection>
        <dx:PanelContent>
            <div>
                <dx:ASPxCheckBox ID="ckbSetorAtual" runat="server" Checked="True" CheckState="Checked" EnableTheming="True" Text="Somente documentos do setor de " Theme="MetropolisBlue" ClientInstanceName="ckbSetorAtual" OnLoad="ckbSetorAtual_Load">
                    <ClientSideEvents CheckedChanged="function(s, e) {
	gvDocumentos.PerformCallback();
}" />
                </dx:ASPxCheckBox>
            </div>
            <dx:ASPxGridView ID="gvDocumentos" runat="server" AutoGenerateColumns="False" Theme="MetropolisBlue" Width="100%" ClientInstanceName="gvDocumentos" KeyFieldName="ID_DOCP" DataSourceID="fsqlDocumentos" EnablePagingGestures="False" OnCustomCallback="gvDocumentos_CustomCallback" OnCustomUnboundColumnData="gvDocumentos_CustomUnboundColumnData">
                <ClientSideEvents Init="function(s, e) {
	gvDocumentos.PerformCallback();
}" />
                <SettingsPager Mode="ShowAllRecords" Visible="False">
                </SettingsPager>
                <SettingsDataSecurity AllowDelete="False" AllowEdit="False" AllowInsert="False" />
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="ID_DOCUMENTO_DOCP" VisibleIndex="1" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_PROCESSO_DOCP" VisibleIndex="2" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_DOCP" VisibleIndex="0" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ID_ST" VisibleIndex="15" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Documento" FieldName="DESCRICAO_DOCU" VisibleIndex="4">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="situacao" UnboundType="String" VisibleIndex="3" Width="130px">
                        <DataItemTemplate>
                            <dx:ASPxRadioButtonList ID="rblSituacao" runat="server" ClientInstanceName="rblSituacao" EnableTheming="True" RepeatDirection="Horizontal" Theme="MetropolisBlue" ValueType="System.Int32" OnInit="rblSituacao_Init">
                                <ClientSideEvents ValueChanged="function(s, e) {
	cbpComandosGrid.SetVisible(true);
}" />
                                <Items>
                                    <dx:ListEditItem Text="Deferido" Value="1" />
                                    <dx:ListEditItem Text="Indeferido" Value="2" />
                                    <dx:ListEditItem Text="Aguardando análise" Value="0" />
                                    <dx:ListEditItem Text="Não enviado" Value="4" />
                                </Items>
                                <Border BorderStyle="None" />
                            </dx:ASPxRadioButtonList>
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="SITUACAO_DOCS" ShowInCustomizationForm="True" Visible="False" VisibleIndex="8">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataColumn Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="9" Width="50px">
                        <DataItemTemplate>
                            <dx:ASPxButton runat="server" OnInit="btnDownloadArq_Init" AutoPostBack="false" Theme="MetropolisBlue" RenderMode="Link" ID="btnDownloadArq">
                                <Image IconID="actions_download_16x16office2013" ToolTip="Download do documento">
                                </Image>
                            </dx:ASPxButton>
                            <dx:ASPxButton runat="server" AutoPostBack="false" OnInit="btnAddObs_Init" Theme="MetropolisBlue" RenderMode="Link" ID="btnAddObs">
                                <Image IconID="miscellaneous_comment_16x16office2013" ToolTip="Adicionar observação">
                                </Image>
                            </dx:ASPxButton>
                        </DataItemTemplate>
                    </dx:GridViewDataColumn>
                    <dx:GridViewDataTextColumn FieldName="DATA_ENVIO_DOCS" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="PARECER_DOCS" VisibleIndex="11" Visible="False">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataCheckColumn Caption="Observação" FieldName="obsDoc" ShowInCustomizationForm="True" UnboundType="Boolean" VisibleIndex="6" Width="35px">
                    </dx:GridViewDataCheckColumn>
                </Columns>
            </dx:ASPxGridView>
            <dx:ASPxCallbackPanel ID="ASPxCallbackPanel1" runat="server" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <div>
                            <dx:ASPxCallbackPanel ID="cbpComandosGrid" runat="server" Width="100%" ClientInstanceName="cbpComandosGrid" ClientVisible="False" ForeColor="#f9edbe">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <div align="Center" style="background-color: #f9edbe; padding: 5px">
                                            <dx:ASPxButton ID="btnSalvar" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue" ClientInstanceName="btnSalvar" Font-Bold="True" ForeColor="Black" RenderMode="Link">
                                                <ClientSideEvents Click="function(s, e) {
cbAcaoGrid.PerformCallback('Salvar');
}" />
                                            </dx:ASPxButton>
                                            <dx:ASPxHyperLink Cursor="pointer" ID="hlCancela" runat="server" Style="margin-left: 5px" Text="Cancelar" ClientInstanceName="hlCancela" Font-Bold="False" ForeColor="#0066CC" Theme="MetropolisBlue">
                                                <ClientSideEvents Click="function(s, e) {
	cbAcaoGrid.PerformCallback('Cancelar');
}" />
                                            </dx:ASPxHyperLink>
                                        </div>
                                    </dx:PanelContent>
                                </PanelCollection>
                                <Border BorderColor="#F0C36D" BorderWidth="1px" />
                            </dx:ASPxCallbackPanel>
                            <dx:ASPxHyperLink ID="hlConcAnalise" runat="server" Cursor="pointer" Text="Concluir análise de documentação" Theme="MetropolisBlue" Font-Bold="True" OnLoad="hlConcAnalise_Load">
                                <ClientSideEvents Click="function(s, e) {
	cbpConcAnalise.PerformCallback();
	popupConcluir.Show();
}" />
                            </dx:ASPxHyperLink>
                        </div>
                        <div>
                            <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" Text="Fazer o download de todos os documentos" Theme="MetropolisBlue" Font-Bold="True" Cursor="pointer">
                                <ClientSideEvents Click="function(s, e) {
MostrarFLoadingPanel('Carregando...'); 
	cbDownloadTodos.PerformCallback();
}" />
                            </dx:ASPxHyperLink>
                        </div>
                        <div>
                            <dx:ASPxHyperLink ID="hlSolicitarDoc" runat="server" Text="Solicitar um novo documento" Theme="MetropolisBlue" Cursor="pointer" ClientInstanceName="hlSolicitarDoc" OnLoad="hlSolicitarDoc_Load">
                                <ClientSideEvents Click="function(s, e) {
	popupAddDoc.Show();
}" />
                            </dx:ASPxHyperLink>
                        </div>
                        <uc2:UcEnvioAnalise ID="UcEnvioAnalise" runat="server" />
                        <uc1:UcImprimirCapaProcesso runat="server" ID="UcImprimirCapaProcesso" />
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>


<cc1:FSqlDataSource ID="fsqlDocumentos" runat="server" CodigoSql="0">
</cc1:FSqlDataSource>


<dx:ASPxCallback ID="cbDownloadTodos" runat="server" ClientInstanceName="cbDownloadTodos" OnCallback="cbDownloadTodos_Callback">
    <ClientSideEvents EndCallback="function(s, e) {
		EsconderFLoadingPanel(); 
        window.open('../../Pages/Analise/Impressoes/ImprimeTodosDocumentosDoProcesso.aspx');
}" />
</dx:ASPxCallback>


<dx:ASPxCallback ID="cbAcaoGrid" runat="server" ClientInstanceName="cbAcaoGrid" OnCallback="cbAcaoGrid_Callback">
    <ClientSideEvents CallbackComplete="function(s, e) {
	cbpComandosGrid.SetVisible(false);
    gvDocumentos.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');
	
	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
</dx:ASPxCallback>


<dx:ASPxPopupControl ID="popupConcluir" runat="server" HeaderText="Concluir análise" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="650px" ClientInstanceName="popupConcluir" Modal="True">
    <ClientSideEvents Closing="function(s, e) {
	gvAnaliseSetor.PerformCallback();
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpConcAnalise" runat="server" Width="100%" ClientInstanceName="cbpConcAnalise" OnCallback="cbpConcAnalise_Callback" Theme="MetropolisBlue">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <table>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Estado: " Theme="MetropolisBlue">
                                    </dx:ASPxLabel>
                                </td>
                                <td>
                                    <dx:ASPxComboBox ID="cbxAnaliseStats" runat="server" ClientInstanceName="cbxAnaliseStats" SelectedIndex="0" Theme="MetropolisBlue" ValueType="System.Int32">
                                        <ClientSideEvents ValueChanged="function(s, e) {
	if(cbxAnaliseStats.GetValue() == 0)
		memoObsConcAnalise.SetVisible(false);
	else
		memoObsConcAnalise.SetVisible(true);
}" />
                                        <Items>
                                            <dx:ListEditItem Selected="True" Text="Aprovado" Value="0" />
                                            <dx:ListEditItem Text="Reprovado" Value="1" />
                                        </Items>
                                    </dx:ASPxComboBox>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <dx:ASPxPanel ID="pObs" runat="server" ClientInstanceName="pObs" Width="100%">
                            <PanelCollection>
                                <dx:PanelContent runat="server">
                                    <dx:ASPxMemo ID="memoObsConcAnalise" runat="server" ClientInstanceName="memoObsConcAnalise" Height="71px" Theme="MetropolisBlue" Width="100%" Caption="Observação" ClientVisible="False">
                                        <CaptionSettings Position="Top" />
                                        <ValidationSettings Display="Dynamic" ValidationGroup="groupAnalise">
                                            <RequiredField IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxMemo>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxPanel>
                        <div align="center">
                            <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" Text="Concluir" HorizontalAlign="Center" EnableTheming="True" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {
    MostrarFLoadingPanel('Carregando, por favor aguarde...');
	cbConcluir.PerformCallback();
}" />
                            </dx:ASPxButton>
                            <dx:ASPxCallback ID="cbConcluir" runat="server" ClientInstanceName="cbConcluir" OnCallback="cbConcluir_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
                                    	popupConcluir.Hide();
                                    EsconderFLoadingPanel();
                                    	cbConteudoPag.PerformCallback();
	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;

}" />
                            </dx:ASPxCallback>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>

        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>



<dx:ASPxPopupControl ID="popupAddDoc" runat="server" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
    CssPostfix="MetropolisBlue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css"
    Width="400px" HeaderText="Adicionar Documento" ClientInstanceName="popupAddDoc"
    Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue">
    <LoadingPanelImage Url="~/App_Themes/MetropolisBlue/Web/Loading.gif">
    </LoadingPanelImage>
    <ContentCollection>
        <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
            <table>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Documento:" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
                            CssPostfix="MetropolisBlue" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="cbxDocumento" runat="server" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
                            CssPostfix="MetropolisBlue" DataSourceID="odsDocumento" Spacing="0" SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css"
                            Width="300px" DropDownRows="15" DropDownWidth="300px" IncrementalFilteringMode="Contains"
                            TextField="Descricao" ValueField="Id" ValueType="System.Int32" Theme="MetropolisBlue">
                            <LoadingPanelImage Url="~/App_Themes/MetropolisBlue/Editors/Loading.gif">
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
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Observação:" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <dx:ASPxMemo ID="memoObsDocumento" runat="server" Height="71px" Width="100%" ClientInstanceName="memoObsDocumento" Theme="MetropolisBlue">
                        </dx:ASPxMemo>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <dx:ASPxButton ID="btAddDoc" runat="server" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
                            CssPostfix="MetropolisBlue" SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css"
                            Text="Adicionar documento" ValidationGroup="validarcombodoc" AutoPostBack="False" Theme="MetropolisBlue">
                            <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('validarcombodoc'))
		cbAddDoc.PerformCallback();
}" />
                        </dx:ASPxButton>
                        <dx:ASPxCallback ID="cbAddDoc" runat="server" ClientInstanceName="cbAddDoc" OnCallback="cbAddDoc_Callback">
                            <ClientSideEvents CallbackComplete="function(s, e) {
	popupAddDoc.Hide();
    cbConteudoPag.PerformCallback();

	memoObsDocumento.SetText('');
	if(s.cpMensagemErro != null)
        		ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        		ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                        </dx:ASPxCallback>
                    </td>
                </tr>
            </table>
            <asp:ObjectDataSource ID="odsDocumento" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" UpdateMethod="Update"></asp:ObjectDataSource>
        </dx:PopupControlContentControl>
    </ContentCollection>
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
</dx:ASPxPopupControl>
<dx:ASPxPopupControl ID="popupObsDoc" runat="server" HeaderText="Observação" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="450px" ClientInstanceName="popupObsDoc" Modal="True">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpObsDocSetor" runat="server" Width="100%" ClientInstanceName="cbpObsDocSetor" OnCallback="cbpObsDocSetor_Callback" Theme="MetropolisBlue">
                <PanelCollection>
                    <dx:PanelContent>
                        <dx:ASPxMemo ID="memoObservacaoDoc" runat="server" Height="71px" Width="100%" ClientInstanceName="memoObservacaoDoc">
                            <ClientSideEvents KeyPress="function(s, e) {
	btnSalvarObsDoc.SetVisible(true);
}" />
                        </dx:ASPxMemo>
                        <div align="center">
                            <br />
                            <dx:ASPxButton ID="btnSalvarObsDoc" runat="server" Text="Salvar" AutoPostBack="False" Theme="MetropolisBlue" ClientInstanceName="btnSalvarObsDoc" ClientVisible="False"></dx:ASPxButton>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>

        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>











