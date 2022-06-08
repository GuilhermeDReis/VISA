<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcLancamentosProcesso.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcLancamentosProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="UcGerarLancamentos.ascx" TagName="UcGerarLancamentos" TagPrefix="uc1" %>

<%@ Register Src="UcAlteraDataValidade.ascx" TagName="UcAlteraDataValidade" TagPrefix="uc2" %>
<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxRoundPanel ID="rpLancamentos" runat="server" ClientInstanceName="rpLancamentos" HeaderText="Lançamentos" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxHiddenField ID="hdfHiddenField" ClientInstanceName="hdfHiddenField" runat="server"></dx:ASPxHiddenField>
            <dx:ASPxGridView ID="gvLancamentos" runat="server" AutoGenerateColumns="False" ClientInstanceName="gvLancamentos" DataSourceID="odsLancamentos" EnableTheming="True" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%">
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="LancSituacao" ShowInCustomizationForm="True" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Exercicio" ShowInCustomizationForm="True" VisibleIndex="3" Width="65px">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Valor do lançamento" FieldName="ValorLancamento" ShowInCustomizationForm="True" VisibleIndex="5">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Valor atualizado" FieldName="ValorAtualizado" ShowInCustomizationForm="True" VisibleIndex="6">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="16">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" Caption=" " VisibleIndex="17" Width="36px">
                        <DataItemTemplate>
                            <dx:ASPxButton ID="btnImprimirLancamento" OnClick="btnImprimirLancamento_Click" runat="server" RenderMode="Link" AutoPostBack="false"
                                UseSubmitBehavior="false" OnInit="btnImprimirLancamento_Init">
                                <Image IconID="print_print_16x16gray">
                                </Image>
                            </dx:ASPxButton>
                            <dx:ASPxButton ID="btnIsentarLancamento" runat="server" RenderMode="Link" AutoPostBack="false"
                                UseSubmitBehavior="false" OnInit="btnIsentarLancamento_Init">
                                <Image IconID="edit_customization_16x16gray">
                                </Image>
                            </dx:ASPxButton>
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <div>
                <dx:ASPxHyperLink ID="hlEditarObsAlv" runat="server" ClientInstanceName="hlEditarObsAlv" Text="Editar observação do alvará sanitário" Theme="MetropolisBlue" EnableTheming="True" Cursor="pointer" OnLoad="hlEditarObsAlv_Load">
                    <ClientSideEvents Click="function(s, e) {
	popupObsAlvSan.Show();
}" />
                </dx:ASPxHyperLink>
                <uc2:UcAlteraDataValidade ID="UcAlteraDataValidade1" runat="server" />
            </div>
            <div>
                <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" ClientInstanceName="hlEditarObsAlv" Text="Enviar e-mail" Theme="MetropolisBlue" EnableTheming="True" Cursor="pointer">
                    <ClientSideEvents Click="function(s, e) {
	popupEnvioEmail.Show();
}" />
                </dx:ASPxHyperLink>
            </div>
            <uc1:UcGerarLancamentos ID="UcGerarLancamentos" runat="server" />
            <asp:ObjectDataSource ID="odsLancamentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LancamentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsLancamentos_Selecting" SelectMethod="RetornaLancamentosPorProcesso" TypeName="FEESC.Model.BLL.Siatu.LancamentoBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idProcesso" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>

<dx:ASPxPopupControl ID="popupObsAlvSan" runat="server" ClientInstanceName="popupObsAlvSan" HeaderText="Observação do alvará sanitário" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="550px">
    <ClientSideEvents PopUp="function(s, e) {
	cbpObsAlvSan.PerformCallback();
	btnObsAlvSan.SetVisible(false);
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpObsAlvSan" ClientInstanceName="cbpObsAlvSan" runat="server" Width="100%" OnCallback="cbpObsAlvSan_Callback" Theme="MetropolisBlue">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxMemo ID="memoObsAlvSan" runat="server" ClientInstanceName="memoObsAlvSan" Height="120px" Theme="MetropolisBlue" Width="100%">
                            <ClientSideEvents KeyUp="function(s, e) {
	btnObsAlvSan.SetVisible(true);
}" />
                        </dx:ASPxMemo>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>

            <div align="center" style="margin-top: 5px">
                <dx:ASPxButton ID="btnObsAlvSan" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue" ClientInstanceName="btnObsAlvSan" OnLoad="btnObsAlvSan_Load">
                    <ClientSideEvents Click="function(s, e) {
}" />
                </dx:ASPxButton>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

<dx:ASPxLoadingPanel ID="lpLoading" ClientInstanceName="lpLoading" Theme="MetropolisBlue" runat="server"></dx:ASPxLoadingPanel>
<dx:ASPxPopupControl ID="popupAlteracaoLancamento" runat="server" ClientInstanceName="popupAlteracaoLancamento" HeaderText="Lançamento" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="300px">
    <ClientSideEvents CloseUp="function(s,e){gvLancamentos.Refresh();gvAndamentosProc.Refresh();}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <div>
                <dx:ASPxComboBox ID="cbxOperacao" ClientInstanceName="cbxOperacao" runat="server" Caption="Conceder:" Theme="MetropolisBlue" Width="100%" ValueType="System.Int32">
                    <Items>
                        <dx:ListEditItem Value="1" Text="Cancelamento" />
                        <dx:ListEditItem Value="2" Text="Isenção" />
                    </Items>
                    <ValidationSettings Display="Dynamic" ValidateOnLeave="False" ValidationGroup="ConcederGrupoValidacao">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </dx:ASPxComboBox>
            </div>
            <div style="float: right; margin-top: 5px;">
                <dx:ASPxButton ID="btnAlterarLancamento" runat="server" Text="Conceder" ValidationGroup="ConcederGrupoValidacao" Theme="MetropolisBlue" AutoPostBack="false" UseSubmitBehavior="false">
                    <ClientSideEvents Click="function(s,e){
                                                 if (ASPxClientEdit.ValidateGroup('ConcederGrupoValidacao')) {
                                                     ConcederSituacaoLancamento(hdfHiddenField.Get('idProcesso'), hdfHiddenField.Get('id_lancamento'), cbxOperacao.GetValue(), 'cbConteudoPag.PerformCallback();popupAlteracaoLancamento.Hide();');
                                                 }
                                             }" />
                </dx:ASPxButton>
            </div>
            <dx:ASPxCallback ID="cbkAlterarLancamento" ClientInstanceName="cbkAlterarLancamento" runat="server" OnCallback="cbkAlterarLancamento_Callback">
                <ClientSideEvents EndCallback="function(s,e){popupAlteracaoLancamento.Hide();lpLoading.Hide();}" />
            </dx:ASPxCallback>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
