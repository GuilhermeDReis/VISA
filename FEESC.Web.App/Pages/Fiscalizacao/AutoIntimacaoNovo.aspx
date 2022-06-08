<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AutoIntimacaoNovo.aspx.cs" Inherits="Visa.Pages.Fiscalizacao.AutoIntimacaoNovo" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

<script type="text/javascript">
    window.onbeforeunload = closingCode;
    function closingCode() {
        cbFechaSessions.PerformCallback();
        return null;
    }
</script>

    <dx:ASPxCallbackPanel ID="cbpMenuLateral" runat="server" DefaultButton="btnPesquisar" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue" ClientInstanceName="cbpMenuLateral" OnCallback="cbpMenuLateral_Callback">
        <ClientSideEvents Init="function(s, e) {
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxNavBar ID="nvOpcoes" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="400px">
                    <Groups>
                        <dx:NavBarGroup Text="Filtros" ToolTip="Filtros">
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>
                                        <dx:LayoutItem Caption="CPF/CNPJ" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox ID="tbCpfCnpj" runat="server" ClientInstanceName="tbCpfCnpj" Width="220px">
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle"></CaptionSettings>
                                        </dx:LayoutItem>
                                        <dx:LayoutItem ShowCaption="False" VerticalAlign="Middle" HorizontalAlign="Center">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton ID="btnPesquisar" runat="server" AutoPostBack="False" ClientInstanceName="btnPesquisar" Height="20px" Text="Pesquisar" Theme="MetropolisBlue" Width="30px">
                                                        <ClientSideEvents Click="function(s, e) {
                                                            if(tbCpfCnpj.GetValue())
                                                            {
                                                                cbpMenuLateral.Toggle(); 
	                                                            pnGrid.PerformCallback();
                                                            }
                                                            else
                                                                ApresentarMensagemPopup('Insira algum CPF/CNPJ','Erro',250,'erro');
}" />
                                                    </dx:ASPxButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>


    <dx:ASPxCallbackPanel ID="pnGrid" runat="server" Width="100%" OnCallback="pnGrid_Callback" ClientInstanceName="pnGrid" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="lbPessoa" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0072C6" ClientInstanceName="lbPessoa" Theme="MetropolisBlue" Text="Nenhuma pessoa selecionada">
                </dx:ASPxLabel>
                <dx:ASPxPanel ID="pDados" runat="server" ClientInstanceName="pDados" ClientVisible="False" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <br />
                            <dx:ASPxFormLayout ID="formDadosIntima" runat="server" EnableTheming="True" Theme="MetropolisBlue" ClientInstanceName="formDadosIntima" RequiredMark="">
                                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="800" />
                                <Items>
                                    <dx:LayoutGroup ColCount="4" GroupBoxDecoration="None" ShowCaption="False" UseDefaultPaddings="False">
                                        <Items>
                                            <dx:LayoutItem ShowCaption="False" Width="12%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxLabel ID="ASPxFormLayout1_E6" runat="server" Text="Número de intimação:" Theme="MetropolisBlue">
                                                        </dx:ASPxLabel>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Número de intimação" ShowCaption="False" Width="38%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxTextBox ID="tbNumIntima" runat="server" Theme="MetropolisBlue" Width="250px" ClientInstanceName="tbNumIntima" NullText="Se não preenchido, será gerado um novo">
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                                <CaptionSettings VerticalAlign="Middle" />
                                            </dx:LayoutItem>
                                            <dx:LayoutItem ShowCaption="False" Width="10%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxLabel ID="ASPxFormLayout1_E7" runat="server" Text="Nome do fiscal:" Theme="MetropolisBlue">
                                                        </dx:ASPxLabel>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Nome do fiscal" ShowCaption="False" Width="40%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxTextBox ID="tbNomeFiscal" runat="server" Theme="MetropolisBlue" Width="250px" ClientInstanceName="tbNomeFiscal" ClientEnabled="False">
                                                        </dx:ASPxTextBox>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                                <CaptionSettings VerticalAlign="Middle" />
                                            </dx:LayoutItem>
                                            <dx:LayoutItem ShowCaption="False" Width="12%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxLabel ID="ASPxFormLayout1_E8" runat="server" Text="Data da intimação:" Theme="MetropolisBlue">
                                                        </dx:ASPxLabel>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Data da intimação" ShowCaption="False" Width="38%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxDateEdit ID="dtDataIntima" Width="250px" runat="server" Theme="MetropolisBlue" ClientInstanceName="dtDataIntima">
                                                            <ValidationSettings Display="Dynamic" ValidationGroup="groupObrigatorio">
                                                                <RequiredField IsRequired="True" />
                                                            </ValidationSettings>
                                                        </dx:ASPxDateEdit>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                                <CaptionSettings VerticalAlign="Middle" Location="Right" />
                                            </dx:LayoutItem>
                                            <dx:LayoutItem ShowCaption="False" Width="10%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxLabel ID="ASPxFormLayout1_E9" runat="server" Text="Data de retorno:" Theme="MetropolisBlue">
                                                        </dx:ASPxLabel>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                            </dx:LayoutItem>
                                            <dx:LayoutItem Caption="Data de retorno" ShowCaption="False" Width="40%">
                                                <LayoutItemNestedControlCollection>
                                                    <dx:LayoutItemNestedControlContainer runat="server">
                                                        <dx:ASPxDateEdit ID="dtDataRetorno" Width="250px" runat="server" Theme="MetropolisBlue" ClientInstanceName="dtDataRetorno">
                                                            <ValidationSettings Display="Dynamic" ValidationGroup="groupObrigatorio">
                                                                <RequiredField IsRequired="True" />
                                                            </ValidationSettings>
                                                        </dx:ASPxDateEdit>
                                                    </dx:LayoutItemNestedControlContainer>
                                                </LayoutItemNestedControlCollection>
                                                <CaptionSettings VerticalAlign="Middle" Location="Right" />
                                            </dx:LayoutItem>
                                        </Items>
                                        <SettingsItemCaptions HorizontalAlign="Right" />
                                    </dx:LayoutGroup>
                                    <dx:LayoutItem Caption="Enquadramento" Width="100%">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer runat="server">
                                                <dx:ASPxMemo ID="memoEnquadra" runat="server" Height="71px" Theme="MetropolisBlue" Width="100%">
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="groupObrigatorio">
                                                        <RequiredField IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxMemo>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                        <CaptionSettings HorizontalAlign="Left" Location="Top" />
                                    </dx:LayoutItem>
                                </Items>
                            </dx:ASPxFormLayout>
                            <br />
                            <dx:ASPxGridView ID="gvIrregularidades" runat="server" AutoGenerateColumns="False" EnableTheming="True" Theme="MetropolisBlue" Width="100%" ClientInstanceName="gvIrregularidades" KeyFieldName="Id" OnCustomCallback="gvIrregularidades_CustomCallback">
                                <ClientSideEvents CustomButtonClick="function(s, e) {
	if(e.buttonID == 'btnDeleteIrreg')
		cbDeletarIrreg.PerformCallback(e.visibleIndex);
	else
	{
		hfIrreg.Set('cpIndex', e.visibleIndex);
		popupIrregularidade.Show();
	}
}" />
                                <Settings ShowTitlePanel="True" />
                                <SettingsBehavior ConfirmDelete="True" AllowSort="False" />
                                <SettingsText Title="Irregularidades" CommandDelete="Excluir" CommandEdit="Editar" CommandNew="Novo" ConfirmDelete="Tem certeza que deseja excluir este item?" EmptyDataRow="Não à irregularidades adicionadas" />
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewCommandColumn Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="0" Width="45px" ButtonType="Image">
                                        <CustomButtons>
                                            <dx:GridViewCommandColumnCustomButton ID="btnEditIrreg">
                                                <Image IconID="edit_customization_16x16office2013" ToolTip="Editar">
                                                </Image>
                                            </dx:GridViewCommandColumnCustomButton>
                                            <dx:GridViewCommandColumnCustomButton ID="btnDeleteIrreg">
                                                <Image IconID="edit_delete_16x16office2013" ToolTip="Excluir">
                                                </Image>
                                            </dx:GridViewCommandColumnCustomButton>
                                        </CustomButtons>
                                        <HeaderTemplate>
                                            <div align="center">
                                                <dx:ASPxButton ID="ASPxButton2" ToolTip="Adicionar nova irregularidade" runat="server" AutoPostBack="False" Theme="MetropolisBlue" HoverStyle-BackColor="White">
                                                    <ClientSideEvents Click="function(s, e) {
    hfIrreg.Set('cpIndex',null);
	popupIrregularidade.Show();
}"></ClientSideEvents>

                                                    <Image Height="16px" IconID="actions_add_16x16office2013" Width="16px">
                                                    </Image>
                                                    <Border BorderStyle="None" />
                                                </dx:ASPxButton>
                                            </div>
                                        </HeaderTemplate>
                                    </dx:GridViewCommandColumn>
                                </Columns>
                            </dx:ASPxGridView>
                            <dx:ASPxCallback ID="cbDeletarIrreg" runat="server" ClientInstanceName="cbDeletarIrreg" OnCallback="cbDeletarIrreg_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
	gvIrregularidades.PerformCallback();
}" />
                            </dx:ASPxCallback>
                            <dx:ASPxHiddenField ID="hfIrreg" runat="server" ClientInstanceName="hfIrreg">
                            </dx:ASPxHiddenField>
                            <br />
                            <dx:ASPxGridView ID="gvExigencias" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="100%" ClientInstanceName="gvExigencias" KeyFieldName="Id" OnCustomCallback="gvExigencias_CustomCallback">
                                <ClientSideEvents CustomButtonClick="function(s, e) {
	if(e.buttonID == 'btnDeleteExig')
		cbDeletarExig.PerformCallback(e.visibleIndex);
	else
	{
		hfExig.Set('cpIndex', e.visibleIndex);
		popupExigencia.Show();
	}
}" />
                                <Settings ShowTitlePanel="True" />
                                <SettingsBehavior ConfirmDelete="True" AllowSort="False" />
                                <SettingsText Title="Exigências" CommandDelete="Excluir" CommandEdit="Editar" CommandNew="Novo" ConfirmDelete="Tem certeza que deseja excluir este item?" EmptyDataRow="Não à exigências adicionadas" />
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Ordem" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" ShowInCustomizationForm="True" VisibleIndex="3">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn FieldName="PrazoImediato" ShowInCustomizationForm="True" VisibleIndex="4" Width="50px">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataTextColumn Caption="Prazo de dias" FieldName="PrazoDias" ShowInCustomizationForm="True" VisibleIndex="5" Width="50px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewCommandColumn ShowInCustomizationForm="True" Caption="Ações" VisibleIndex="0" Width="45px" ButtonType="Image">
                                        <HeaderTemplate>
                                            <div align="center">
                                                <dx:ASPxButton ID="qwerqwer" ToolTip="Adicionar nova exigência" runat="server" AutoPostBack="False" Theme="MetropolisBlue" HoverStyle-BackColor="White">
                                                    <ClientSideEvents Click="function(s, e) {
                                                hfExig.Set('cpIndex',null);
	popupExigencia.Show();
}"></ClientSideEvents>

                                                    <Image Height="16px" IconID="actions_add_16x16office2013" Width="16px">
                                                    </Image>
                                                    <Border BorderStyle="None" />
                                                </dx:ASPxButton>
                                            </div>
                                        </HeaderTemplate>
                                        <CustomButtons>
                                            <dx:GridViewCommandColumnCustomButton ID="btnEditExig">
                                                <Image IconID="edit_customization_16x16office2013" ToolTip="Editar">
                                                </Image>
                                            </dx:GridViewCommandColumnCustomButton>
                                            <dx:GridViewCommandColumnCustomButton ID="btnDeleteExig">
                                                <Image IconID="edit_delete_16x16office2013" ToolTip="Excluir">
                                                </Image>
                                            </dx:GridViewCommandColumnCustomButton>
                                        </CustomButtons>
                                    </dx:GridViewCommandColumn>
                                </Columns>
                            </dx:ASPxGridView>
                            <dx:ASPxCallback ID="cbDeletarExig" runat="server" ClientInstanceName="cbDeletarExig" OnCallback="cbDeletarExig_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
	gvExigencias.PerformCallback();
}" />
                            </dx:ASPxCallback>
                            <dx:ASPxHiddenField ID="hfExig" runat="server" ClientInstanceName="hfExig">
                            </dx:ASPxHiddenField>
                            <br />
                            <div align="center">
                                <dx:ASPxButton ID="btnGravaAuto" runat="server" Text="Gravar" AutoPostBack="False" ClientInstanceName="btnGravaAuto" EnableTheming="True" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="function(s, e) {
	if(ASPxClientEdit.ValidateGroup('groupObrigatorio'))
    {
        cbGravarAuto.PerformCallback();
    }

}" />
                                </dx:ASPxButton>
                                <dx:ASPxCallback ID="cbGravarAuto" runat="server" ClientInstanceName="cbGravarAuto" OnCallback="cbGravarAuto_Callback">
                                </dx:ASPxCallback>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxPanel>

            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxPopupControl ID="popupIrregularidade" runat="server" HeaderText="Irregularidade" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="600px" ClientInstanceName="popupIrregularidade" Modal="True">
        <ClientSideEvents PopUp="function(s, e) {
	btnSalvaIrregularidade.SetVisible(false); 
    	memoDescIrregularidade.SetText('');
	cbpIrregularidade.PerformCallback();
}"></ClientSideEvents>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpIrregularidade" runat="server" Width="100%" ClientInstanceName="cbpIrregularidade" OnCallback="cbpIrregularidade_Callback" Theme="MetropolisBlue">
                    <ClientSideEvents EndCallback="function(s, e) {
                            if(cbpIrregularidade.cpFechar)
                        {
	popupIrregularidade.Hide();
gvIrregularidades.PerformCallback();
cbpIrregularidade.cpFechar = false;
                        }
}" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxMemo ID="memoDescIrregularidade" runat="server" Height="71px" Theme="MetropolisBlue" Width="100%" ClientInstanceName="memoDescIrregularidade" Caption="Descrição">
                                <ClientSideEvents KeyUp="function(s, e) {
}"
                                    KeyPress="function(s, e) {
btnSalvaIrregularidade.SetVisible(true); 
}" />
                                <CaptionSettings Position="Top" VerticalAlign="Top" />
                            </dx:ASPxMemo>
                            <br />
                            <div align="center">
                                <dx:ASPxButton ID="btnSalvaIrregularidade" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue" ClientInstanceName="btnSalvaIrregularidade" ClientVisible="False">
                                    <ClientSideEvents Click="function(s, e) {
	cbpIrregularidade.PerformCallback('salvar');
}" />
                                </dx:ASPxButton>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupExigencia" runat="server" HeaderText="Exigência" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="600px" ClientInstanceName="popupExigencia" Modal="True">
        <ClientSideEvents PopUp="function(s, e) {
    	memoExigencia.SetText('');
   cbPrazoImediato.SetValue(false);
   sePrazoVolta.SetNumber(0);
   cbpExigencia.PerformCallback();
}"></ClientSideEvents>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpExigencia" runat="server" Width="100%" ClientInstanceName="cbpExigencia" OnCallback="cbpExigencia_Callback" Theme="MetropolisBlue">
                    <ClientSideEvents EndCallback="function(s, e) {
    if(cbpExigencia.cpFechar)
                        {
	popupExigencia.Hide();
        gvExigencias.PerformCallback();
                        cbpExigencia.cpFechar = false;
                        }
}" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <dx:ASPxCheckBox ID="cbPrazoImediato" runat="server" CheckState="Unchecked" Theme="MetropolisBlue" Text="Prazo imediato" ClientInstanceName="cbPrazoImediato">
                                        </dx:ASPxCheckBox>
                                    </td>
                                    <td>
                                        <dx:ASPxSpinEdit ID="sePrazoVolta" runat="server" Number="0" Theme="MetropolisBlue" Width="65px" Caption="Prazo de dias para a volta" ClientInstanceName="sePrazoVolta">
                                            <CaptionSettings VerticalAlign="Middle" />
                                        </dx:ASPxSpinEdit>
                                    </td>
                                </tr>
                            </table>
                            <dx:ASPxMemo ID="memoExigencia" runat="server" Height="71px" Width="100%" Caption="Descrição" ClientInstanceName="memoExigencia">
                                <CaptionSettings Position="Top" />
                            </dx:ASPxMemo>
                            <br />
                            <div align="center">
                                <dx:ASPxButton ID="btnSalvarExigencia" runat="server" AutoPostBack="False" Text="Salvar" Theme="MetropolisBlue" ClientInstanceName="btnSalvaIrregularidade">
                                    <ClientSideEvents Click="function(s, e) {
	cbpExigencia.PerformCallback('salvar');
}" />
                                </dx:ASPxButton>
                            </div>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
                                    <dx:ASPxHiddenField ID="hfDadosPag" ClientInstanceName="hfDadosPag" runat="server">
                                </dx:ASPxHiddenField>
    </asp:Content>
