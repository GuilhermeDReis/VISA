<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcGerarLancamentos.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcGerarLancamentos" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<script type="text/javascript">
    function OnGetSelectedFieldValues(selectedValues) {
        if (selectedValues.length == 0) return;
        hfDadosGridGerarLanc.Set("selectedValues", selectedValues);
    }

</script>

<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<div>
    <dx:ASPxHyperLink runat="server" Text="Gerar lançamentos" Cursor="pointer" Theme="MetropolisBlue" ID="hlGerarLancamento" ClientInstanceName="hlGerarLancamento" OnLoad="hlGerarLancamento_Load">
        <ClientSideEvents Click="function(s, e) {
	popupGerarLancamento.Show();
}" />
    </dx:ASPxHyperLink>
</div>
<dx:ASPxPopupControl ID="popupGerarLancamento" runat="server" HeaderText="Gerar lançamento" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="800px" ClientInstanceName="popupGerarLancamento">
    <ClientSideEvents PopUp="function(s, e) {
btnGerarLanc.SetVisible(false);
seExercicioLancamentoGerar.SetValue(0);
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxPanel ID="ASPxPanel1" runat="server" Width="100%" DefaultButton="btnGerarLanc">
                <PanelCollection>
                    <dx:PanelContent>
                        <dx:ASPxSpinEdit ID="seExercicioLancamentoGerar" runat="server" Style="margin-bottom: 8px" Caption="Exercicio do lançamento" Number="0" Theme="MetropolisBlue" Width="75px" ClientInstanceName="seExercicioLancamentoGerar" LargeIncrement="5">
                            <ClientSideEvents ValueChanged="function(s, e) {
	var newDate = new Date();
btnGerarLanc.SetVisible((seExercicioLancamentoGerar.GetValue() + 5) &gt;= newDate.getFullYear() &amp;&amp; gvGeraLancAto.GetSelectedRowCount() &gt; 0);
}" />
                            <CaptionSettings VerticalAlign="Middle" />
                        </dx:ASPxSpinEdit>
                        <dx:ASPxCallbackPanel ID="cbGerarLancamento" runat="server" ClientInstanceName="cbGerarLancamento" OnCallback="cbGerarLancamento_Callback1">
                            <ClientSideEvents EndCallback="function(s, e) {
		popupGerarLancamento.Hide();
    cbConteudoPag.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');
	
	s.cpMensagem = null;
	s.cpMensagemErro = null;

    EsconderFLoadingPanel();
}" />
                            <PanelCollection>
                                <dx:PanelContent>
                                    <dx:ASPxGridView ID="gvGeraLancAto" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvGeraLancAto" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" DataSourceID="odsAtosGeraLanc" EnableRowsCache="False" KeyFieldName="Id" OnCustomCallback="gvGeraLancAto_CustomCallback">
                                        <ClientSideEvents SelectionChanged="function(s, e) {
	var newDate = new Date();
btnGerarLanc.SetVisible((seExercicioLancamentoGerar.GetValue() + 5) &gt;= newDate.getFullYear() &amp;&amp; gvGeraLancAto.GetSelectedRowCount() &gt; 0);
}"
                                            Init="function(s, e) {s.SelectAllRowsOnPage();}" />
                                        <Settings ShowTitlePanel="True" />
                                        <SettingsText Title="Atos" />
                                        <StylesEditors ButtonEditCellSpacing="0">
                                            <ProgressBar Height="21px">
                                            </ProgressBar>
                                        </StylesEditors>
                                        <StylesPager>
                                            <PageNumber ForeColor="#3E4846">
                                            </PageNumber>
                                            <Summary ForeColor="#1E395B">
                                            </Summary>
                                        </StylesPager>
                                        <Columns>
                                            <dx:GridViewCommandColumn Caption=" " SelectAllCheckboxMode="Page" ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0" Width="35px">
                                            </dx:GridViewCommandColumn>
                                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" ShowInCustomizationForm="True" VisibleIndex="1" Width="80px">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="2">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Quantidade" FieldName="Quantidade" ShowInCustomizationForm="True" VisibleIndex="3" Width="80px">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Valor" Visible="false" FieldName="Valor" ShowInCustomizationForm="True" VisibleIndex="4">
                                            </dx:GridViewDataTextColumn>
                                        </Columns>
                                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                                            </Header>
                                            <LoadingPanel ImageSpacing="5px">
                                            </LoadingPanel>
                                        </Styles>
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
                                    </dx:ASPxGridView>
                                    <asp:ObjectDataSource ID="odsAtosGeraLanc" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsAtosGeraLanc_Selecting" SelectMethod="RetornaAtosPorProcessoETipoProcessoAtivos" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update">
                                        <SelectParameters>
                                            <asp:Parameter Name="tipoProcesso" Type="Object" />
                                            <asp:Parameter Name="processo" Type="Object" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                    <div align="center" style="margin-top: 8px">
                                        <dx:ASPxButton ID="btnGerarLanc" runat="server" Text="Gerar" AutoPostBack="False" Theme="MetropolisBlue" ClientInstanceName="btnGerarLanc" Style="margin-top: 8px">
                                            <ClientSideEvents Click="function(s, e) {
    if (confirm('Deseja realmente gerar o lançamento?')) {
        MostrarFLoadingPanel('Gerando lançamento, por favor aguarde...');
	    cbGerarLancamento.PerformCallback();
    }
}" />
                                        </dx:ASPxButton>
                                    </div>
                                </dx:PanelContent>
                            </PanelCollection>
                        </dx:ASPxCallbackPanel>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

