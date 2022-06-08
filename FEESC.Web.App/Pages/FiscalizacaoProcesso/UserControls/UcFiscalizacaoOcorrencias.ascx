<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcFiscalizacaoOcorrencias.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcFiscalizacaoOcorrencias" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="UcFiscaisFiscalizacao.ascx" TagName="UcFiscaisFiscalizacao" TagPrefix="uc1" %>
<%@ Register src="UcAlterarSetorFisc.ascx" tagname="UcAlterarSetorFisc" tagprefix="uc2" %>
<%@ Register src="../../Analise/UserControls/UcImprimirCapaProcesso.ascx" tagname="UcImprimirCapaProcesso" tagprefix="uc3" %>
<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxRoundPanel ID="rdpOcorrenciasFisc" runat="server" HeaderText="Ocorrências" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%" AllowCollapsingByHeaderClick="True">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvFiscOcorrencias" runat="server" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvFiscOcorrencias" OnCustomCallback="gvFiscOcorrencias_CustomCallback" DataSourceID="odsOcorrenciaFisc" OnHtmlRowPrepared="gvFiscOcorrencias_HtmlRowPrepared">
                <SettingsText Title="Fiscalizações por setor" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Observações" FieldName="Observacao" VisibleIndex="3"
                        Width="500px">
                        <EditCellStyle Wrap="False">
                        </EditCellStyle>
                        <CellStyle Wrap="False">
                        </CellStyle>
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataDateColumn Caption="Data de criação" FieldName="DataCriacao" ShowInCustomizationForm="True" VisibleIndex="1" Width="140px">
                        <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                        </PropertiesDateEdit>
                    </dx:GridViewDataDateColumn>
                    <dx:GridViewDataTextColumn Caption="Ação" FieldName="Ação" ShowInCustomizationForm="True" VisibleIndex="4" Width="100px">
                        <DataItemTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxButton RenderMode="Link" AutoPostBack="false" ID="btnAvisoVerbal" runat="server" Text="Aviso verbal" Theme="MetropolisBlue" />
                                    </td>
                                    <td>
                                        <dx:ASPxButton RenderMode="Link" AutoPostBack="false" ID="btnAutoInfracao" runat="server" Text="Auto de infração" Theme="MetropolisBlue" />
                                    </td>
                                    <td>
                                        <dx:ASPxButton RenderMode="Link" AutoPostBack="False" ID="btnAutoIntimacao" runat="server" Text="Auto de intimação" Theme="MetropolisBlue">
                                            <ClientSideEvents Click="function(s, e) {
}" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <div>
                <dx:ASPxHyperLink ID="hlAddOcorrencia" runat="server" Cursor="pointer" Font-Bold="True" Text="Adicionar uma ocorrência" Theme="MetropolisBlue" OnLoad="hlAddOcorrencia_Load">
                    <ClientSideEvents Click="function(s, e) {
	popupNovaOc.Show();
}" />
                </dx:ASPxHyperLink>
            </div>
            <div>
                <dx:ASPxHyperLink ID="hlProntoParaCampo" OnLoad="hlProntoParaCampo_Load" ClientInstanceName="hlProntoParaCampo" runat="server" Cursor="pointer" Font-Bold="True" Text="Marcar como pronta para ir a campo" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
	                cbProntoParaCampo.PerformCallback();
                }" />
                </dx:ASPxHyperLink>
            </div>
            <div>
                <dx:ASPxHyperLink ID="hlEnvCoordenador" runat="server" Cursor="pointer" Font-Bold="True" Text="Enviar para o coordenador analisar" Theme="MetropolisBlue" ClientInstanceName="hlEnvCoordenador" OnLoad="hlEnvCoordenador_Load">
                    <ClientSideEvents Click="function(s, e) {
	popupEnviarCoordenador.Show();
}" />
                </dx:ASPxHyperLink>
            </div>
            <div>
                <dx:ASPxHyperLink ID="hlAnaliseDefFisc" runat="server" Cursor="pointer" Font-Bold="True" Text="Analisar deferimento do fiscal" Theme="MetropolisBlue" ClientInstanceName="hlAnaliseDefFisc" OnLoad="hlAnaliseDefFisc_Load">
                    <ClientSideEvents Click="function(s, e) {
	popupAnaliseParecer.Show();
}" />
                </dx:ASPxHyperLink>
            </div>
            <div>
                <dx:ASPxHyperLink ID="hlDevolverParaFiscais" runat="server" Cursor="pointer" Font-Bold="True" Text="Devolver fiscalização para os fiscais" Theme="MetropolisBlue" ClientInstanceName="hlDevolverParaFiscais" OnLoad="hlDevolverParaFiscais_Load">
                    <ClientSideEvents Click="function(s, e) {
	popupDevolucaoFiscal.Show();
}" />
                </dx:ASPxHyperLink>
            </div>
            <%--Comentado de acordo com o chamado 819--%>
          <%--  <div>
                <dx:ASPxHyperLink ID="hlVoltarAnalise" runat="server" Text="Voltar para análise de documentos" Cursor="pointer" Font-Bold="True" Theme="MetropolisBlue" ClientInstanceName="hlVoltarAnalise" OnInit="hlVoltarAnalise_Init">
                    <ClientSideEvents Click="function(s, e) {
	popupVoltarProc.Show();
}" />
                </dx:ASPxHyperLink>
            </div>--%>
            <uc3:UcImprimirCapaProcesso ID="UcImprimirCapaProcesso1" runat="server" />
            <div>
                <uc2:UcAlterarSetorFisc ID="UcAlterarSetorFisc1" runat="server" />
                <uc1:UcFiscaisFiscalizacao ID="UcFiscaisFiscalizacao" runat="server" />
                <asp:ObjectDataSource ID="odsOcorrenciaFisc" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalizacaoOcorrenciaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsOcorrenciaFisc_Selecting" SelectMethod="RetornaListaOcorrenPorFiscalizacao" TypeName="FEESC.Model.BLL.Visa.FiscalizacaoOcorrenciaBLL" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter Name="idFisc" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                <dx:ASPxCallback ID="cbAutoIntima" runat="server" ClientInstanceName="cbAutoIntima">
                </dx:ASPxCallback>
                <dx:ASPxCallback ID="cbDevolverParaAnalise" runat="server" ClientInstanceName="cbDevolverParaAnalise" OnCallback="cbDevolverParaAnalise_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) { 
                        EsconderFLoadingPanel();
                            	if(s.cpMensagemErro != null)
       		                             ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	                            else if(s.cpMensagem != null)
       		                             ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	                            s.cpMensagem = null;
	                            s.cpMensagemErro = null;
                        }" />
                </dx:ASPxCallback>
                <dx:ASPxCallback ID="cbProntoParaCampo" runat="server" ClientInstanceName="cbProntoParaCampo" OnCallback="cbProntoParaCampo_Callback">
                    <ClientSideEvents CallbackComplete="function(s,e){ 	cbConteudoPag.PerformCallback(); }" />
                </dx:ASPxCallback>
            </div>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>


<dx:ASPxPopupControl ID="popupNovaOc" runat="server" ClientInstanceName="popupNovaOc" HeaderText="Nova ocorrência" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="450px">
    <ClientSideEvents PopUp="function(s, e) {
	memoOc.SetText('');
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxMemo ID="memoOc" runat="server" ClientInstanceName="memoOc" Height="71px" Theme="MetropolisBlue" Width="100%" MaxLength="4000">
                <ClientSideEvents KeyPress="function(s, e) {
	btnSalvaOc.SetVisible(true);
}" />
            </dx:ASPxMemo>
            <br />
            <div align="center">
                <dx:ASPxButton ID="btnSalvaOc" runat="server" Text="Salvar" AutoPostBack="False" ClientInstanceName="btnSalvaOc" ClientVisible="False" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
	cbCriarOc.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbCriarOc" runat="server" ClientInstanceName="cbCriarOc" OnCallback="cbCriarOc_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupNovaOc.Hide();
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
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>



<dx:ASPxPopupControl ID="popupEnviarCoordenador" runat="server" ClientInstanceName="popupEnviarCoordenador" HeaderText="Enviar para coordenador" Theme="MetropolisBlue" Width="800px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ClientSideEvents PopUp="function(s, e) {
	memoDescEnvCoord.SetText('');
cbSituacaoEnvCoord.SetSelectedIndex(0);
        cbpCblFiscEnv.PerformCallback();
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxComboBox ID="cbSituacaoEnvCoord" runat="server" Caption="Situação" EnableTheming="True" SelectedIndex="0" Theme="MetropolisBlue" ValueType="System.Int32" ClientInstanceName="cbSituacaoEnvCoord">
                <ClientSideEvents ValueChanged="function(s, e) {
}" />
                <Items>
                    <dx:ListEditItem Selected="True" Text="Aprovado" Value="0" />
                    <dx:ListEditItem Text="Reprovado" Value="1" />
                </Items>
                <ClearButton DisplayMode="Never">
                </ClearButton>
                <CaptionSettings VerticalAlign="Middle" />
            </dx:ASPxComboBox>
            <div>
                <dx:ASPxMemo Style="margin-top: 5px" ID="memoDescEnvCoord" runat="server" Caption="Descrição" ClientInstanceName="memoDescEnvCoord" Height="71px" Theme="MetropolisBlue" Width="100%" MaxLength="4000">
                    <CaptionSettings Position="Top" VerticalAlign="Top" />
                </dx:ASPxMemo>
            </div>
            <dx:ASPxCallbackPanel ID="cbpCblFiscEnv" runat="server" Width="100%" ClientInstanceName="cbpCblFiscEnv" OnCallback="cbpCblFiscEnv_Callback" ShowLoadingPanel="False" Theme="MetropolisBlue">
                <SettingsLoadingPanel Enabled="False" />
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxCheckBoxList Style="border: none; margin-top: 5px" ID="cblListaFiscEnvCoord" runat="server" Width="100%" ClientInstanceName="cblListaFiscEnvCoord" DataSourceID="odsFiscaisEnvCoord" EnableTheming="True" RepeatDirection="Horizontal" Theme="MetropolisBlue" Caption="Fiscais que compareceram na fiscalização" RepeatColumns="5" TextField="Usuario.Nome" ValueField="Id" ValueType="System.Int32">
                            <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbpCblFiscEnv.PerformCallback();
}" />
                            <CaptionSettings Position="Top" VerticalAlign="Top" />
                        </dx:ASPxCheckBoxList>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
            <div align="center">
                <br />
                <dx:ASPxButton ID="btnGravarEnvCoord" ClientInstanceName="btnGravarEnvCoord" runat="server" AutoPostBack="False" Text="Enviar" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
	cbEnvCoord.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbEnvCoord" runat="server" ClientInstanceName="cbEnvCoord" OnCallback="cbEnvCoord_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupEnviarCoordenador.Hide();
	cbConteudoPag.PerformCallback();

    	if(s.cpMensagemErro != null)
       		 ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
       		 ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                </dx:ASPxCallback>
                <asp:ObjectDataSource ID="odsFiscaisEnvCoord" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaFiscaisAtivosVisa" TypeName="FEESC.Model.BLL.Visa.FiscalBLL" UpdateMethod="Update"></asp:ObjectDataSource>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>




<dx:ASPxPopupControl ID="popupAnaliseParecer" runat="server" ClientInstanceName="popupAnaliseParecer" HeaderText="Analisar o parecer do fiscal" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="800px">
    <ClientSideEvents PopUp="function(s, e) {
	cbpPainelDadosEnvFiscal.PerformCallback();
   memoObsAnaliseCoord.SetText('');
cbStatusFiscCoord.SetSelectedIndex(0);
gvFiscaisNaFiscalizacao.PerformCallback();
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">

            <dx:ASPxCallbackPanel ID="cbpPainelDadosEnvFiscal" runat="server" Width="100%" ClientInstanceName="cbpPainelDadosEnvFiscal" OnCallback="cbpPainelDadosEnvFiscal_Callback">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <div>
                            <dx:ASPxLabel ID="lbDefFisc" runat="server" Text="" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                        <div>
                            <dx:ASPxLabel ID="lbTextoDefFisc" runat="server" Text="" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
            <br />
            <asp:ObjectDataSource ID="odsFiscalCompareceu" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsFiscalizacaoParecerFiscalCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsFiscalCompareceu_Selecting" SelectMethod="RetornaListaPorFiscalizacaoSetor" TypeName="FEESC.Model.BLL.Visa.VsFiscalizacaoParecerFiscalBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idFiscSetor" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <dx:ASPxComboBox ID="cbStatusFiscCoord" runat="server" ValueType="System.String" Caption="Situação" EnableTheming="True" SelectedIndex="0" Theme="MetropolisBlue">
                <ClientSideEvents ValueChanged="function(s, e) {
}" />
                <Items>
                    <dx:ListEditItem Selected="True" Text="Aprovado" Value="1" />
                    <dx:ListEditItem Text="Reprovado" Value="2" />
                </Items>
                <CaptionSettings VerticalAlign="Middle" />
            </dx:ASPxComboBox>
            <dx:ASPxMemo Style="margin-top: 5px" ID="memoObsAnaliseCoord" runat="server" Height="60px" Width="100%" Caption="Observação" MaxLength="4000" Theme="MetropolisBlue" ClientInstanceName="memoObsAnaliseCoord">
                <CaptionSettings Position="Top" />
            </dx:ASPxMemo>
            <br />
            <dx:ASPxGridView Style="margin-top: 5px" ID="gvFiscaisNaFiscalizacao" runat="server" Theme="MetropolisBlue" Width="100%" ClientInstanceName="gvFiscaisNaFiscalizacao" KeyFieldName="Id" AutoGenerateColumns="False" DataSourceID="odsFiscalCompareceu">
                <Settings ShowTitlePanel="True" />
                <SettingsText Title="Fiscais que compareceram a fiscalização" />
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" ShowInCustomizationForm="True" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <br />
            <div align="center">
                <dx:ASPxButton Style="margin-top: 5px" ID="ASPxButton1" runat="server" Text="Gravar" AutoPostBack="False" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e){ cbGravarAnalise.PerformCallback(); }" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbGravarAnalise" ClientInstanceName="cbGravarAnalise" runat="server" OnCallback="cbGravarAnalise_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
    popupAnaliseParecer.Hide();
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
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>





<dx:ASPxPopupControl ID="popupDevolucaoFiscal" runat="server" HeaderText="Devolução para os fiscais" Modal="True" Theme="MetropolisBlue" Width="550px" ClientInstanceName="popupDevolucaoFiscal" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">

            <dx:ASPxCheckBoxList ID="cblFiscaisParaDevolucao" runat="server" ClientInstanceName="cblFiscaisParaDevolucao" DataSourceID="odsFiscaisPorSetorDevolucao" EnableTheming="True" RepeatColumns="3" RepeatDirection="Horizontal" Theme="MetropolisBlue" ValueType="System.Int32" Width="100%" TextField="Fiscal.Usuario.Nome" ValueField="Fiscal.Id" OnDataBound="cblFiscaisParaDevolucao_DataBound">
            </dx:ASPxCheckBoxList>
            <asp:ObjectDataSource ID="odsFiscaisPorSetorDevolucao" runat="server" OnSelecting="odsFiscaisPorSetorDevolucao_Selecting" SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                <SelectParameters>
                    <asp:Parameter Name="idSetor" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>


            <div align="center">
                <br />
                <dx:ASPxButton ID="ASPxButton2" runat="server" AutoPostBack="False" Text="Devolver" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
	cbDevolver.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbDevolver" runat="server" ClientInstanceName="cbDevolver" OnCallback="cbDevolver_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupDevolucaoFiscal.Hide();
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
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>






<dx:ASPxPopupControl ID="popupVoltarProc" runat="server" HeaderText="Voltar processo para análise de documentos" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="450px" ClientInstanceName="popupVoltarProc">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxMemo ID="memoMotivoVoltarProc" runat="server" Height="71px" Width="100%" Caption="Motivo:" Theme="MetropolisBlue" ClientInstanceName="memoMotivoVoltarProc">
                <CaptionSettings Position="Top" />
                <ValidationSettings Display="Dynamic" ValidationGroup="grupoVoltaProc">
                    <RequiredField IsRequired="True" />
                </ValidationSettings>
            </dx:ASPxMemo>
            <div align="center">
                <table style="margin: 5px">
                    <tr>
                        <td>
                            <dx:ASPxButton ID="ASPxButton3" runat="server" AutoPostBack="False" Text="Concluir" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {
                                    if (ASPxClientEdit.ValidateGroup('grupoVoltaProc'))
                                    {
                                        popupVoltarProc.Hide();
                                        MostrarFLoadingPanel('Carregando...'); 
	                                    cbDevolverParaAnalise.PerformCallback();
                                    }
}" />
                            </dx:ASPxButton>
                        </td>
                        <td>
                            <div style="margin-left: 10px">
                                <dx:ASPxButton ID="ASPxButton4" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue">
                                </dx:ASPxButton>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>







