<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadSetorFiscalizacao.aspx.cs" Inherits="Visa.Pages.Administrativo.CadSetorFiscalizacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        function OnGetSelectedFieldValuesAtos(selectedValue) {
            if (selectedValue.length == 0) {
                ApresentarMensagemPopup('Selecione um Ato.', null, null, 'aviso');
                return;
            };
            CallbackAtos.PerformCallback(selectedValue);
            popupAtosVincular.Hide();
        }
        function OnGetSelectedFieldValuesFiscais(selectedValue) {
            if (selectedValue.length == 0) {
                ApresentarMensagemPopup('Selecione um Fiscal.', null, null, 'aviso');
                return;
            };
            CallbackFiscais.PerformCallback(selectedValue);
            popupFiscaisVincular.Hide();
        }
        function OnGetSelectedFieldValuesResponsavel(selectedValue) {
            if (selectedValue.length == 0) {
                ApresentarMensagemPopup('Selecione um Resposável.', null, null, 'aviso');
                return;
            };
            CallbackResponsavel.PerformCallback(selectedValue);
            popupResponsavelVincular.Hide();
        }
    </script>
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" HeaderText="Cadastro de Setores" runat="server" ShowCollapseButton="false" Width="100%" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxGridView ID="gridSetores" runat="server" ClientInstanceName="gridSetores" AutoGenerateColumns="False" DataSourceID="odsGridFiscalizacao" Width="100%" KeyFieldName="Id" Theme="MetropolisBlue" OnRowInserting="gridSetores_RowInserting" OnRowUpdating="gridSetores_RowUpdating">
                    <ClientSideEvents RowClick="function(s, e) {
	                                    hfLinhaExpandida.Set('index', e.visibleIndex);

                                        switch(pageControlInformacoes.GetActiveTabIndex()) {
                                            case 0:
                                                gridAtos.Refresh();
                                                break;
                                            case 1:
                                                gridFiscais.Refresh();
                                                break;
                                            case 2:
                                                gridResponsaveis.Refresh();
                                                break;
                                        }

                                    }" />
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="true" AllowSelectSingleRowOnly="true" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <SettingsText Title="Cadastro de Setores" />
                    <Columns>
                        <dx:GridViewCommandColumn ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowDeleteButton="True" ShowEditButton="True" ShowClearFilterButton="True">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn FieldName="IdSecretaria" Visible="False" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                            <PropertiesTextEdit>
                                <ValidationSettings Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Observação" FieldName="Obs" VisibleIndex="4">
                            <PropertiesTextEdit>
                                <ValidationSettings Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Aplicacao" VisibleIndex="5" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="CodigoERP" ReadOnly="True" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data de Criação" FieldName="DataCriacao" VisibleIndex="7" Width="100px">
                            <EditFormSettings Visible="False" />
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="8">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataComboBoxColumn Caption="Responsável" FieldName="Responsavel.Id" VisibleIndex="3" Width="250px">
                            <PropertiesComboBox DataSourceID="odsResponsaveis" TextField="Nome" ValueField="Id" ValueType="System.Int32">
                                <ValidationSettings Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                    </Columns>
                </dx:ASPxGridView>

                <dx:ASPxHiddenField ID="hfLinhaExpandida" runat="server" ClientInstanceName="hfLinhaExpandida">
                </dx:ASPxHiddenField>

                <asp:ObjectDataSource ID="odsGridFiscalizacao" runat="server" SelectMethod="RetornaSetoresPorIdAplicacao" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
                    <SelectParameters>
                        <asp:Parameter DefaultValue="3" Name="idAplicacao" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>

                <dx:ASPxCallback ID="callbackAtivarInativarFiscal" ClientInstanceName="callbackAtivarInativarFiscal" runat="server" OnCallback="callbackAtivarInativarFiscal_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) { ApresentarMensagemPopup(e.result, 'Aviso', 350, 'aviso'); }" 
                                      EndCallback="function(s, e) { EsconderFLoadingPanel(); gridFiscais.Refresh(); }" />
                </dx:ASPxCallback>

                <br />

                <dx:ASPxPageControl ID="pageControlInformacoes" ClientInstanceName="pageControlInformacoes" runat="server" Width="100%" Theme="MetropolisBlue" ActiveTabIndex="3">
                    <ClientSideEvents ActiveTabChanged="function(s, e) {
                                                            cbxRelatorioSomenteAtosAtivos.SetChecked(false);

                                                            switch(pageControlInformacoes.GetActiveTabIndex()) {
                                                                case 0:
                                                                    gridAtos.Refresh();
                                                                    break;
                                                                case 1:
                                                                    gridFiscais.Refresh();
                                                                    break;
                                                                case 2:
                                                                    gridResponsaveis.Refresh();
                                                                    break;
                                                            }

                                                        }" />
                    <TabPages>
                        <dx:TabPage Text="Atos">
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl1" runat="server">

                                    <dx:ASPxGridView ID="gridAtos" ClientInstanceName="gridAtos" runat="server" AutoGenerateColumns="False" DataSourceID="odsAtoSetor" Width="100%" EnableTheming="True" OnCustomUnboundColumnData="gridAtos_CustomUnboundColumnData" Theme="MetropolisBlue" KeyFieldName="Id">
                                        <SettingsPager PageSize="5">
                                        </SettingsPager>
                                        <SettingsEditing Mode="PopupEditForm">
                                        </SettingsEditing>
                                        <Settings ShowFilterRow="True" />
                                        <SettingsBehavior ConfirmDelete="True" />
                                        <SettingsDataSecurity AllowEdit="False" />
                                        <SettingsPopup>
                                            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                        </SettingsPopup>
                                        <Columns>
                                            <dx:GridViewDataTextColumn FieldName="Id_Ato" VisibleIndex="1" Visible="False">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn FieldName="Id_Setor" VisibleIndex="2" Visible="False">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="3" Visible="False" Width="80px">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Código" FieldName="codigo" UnboundType="String" VisibleIndex="4" Width="80px">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="descricao" UnboundType="String" VisibleIndex="5">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Status" FieldName="ativo" UnboundType="String" VisibleIndex="6" Width="50px">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="50px" ShowClearFilterButton="True">
                                                <HeaderTemplate>
                                                    <div class="divItemLinhaCentral">
                                                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                                                            <ClientSideEvents Click="function(s, e) {
                                                                            gridAtosParaVincular.Refresh();    
	                                                                        popupAtosVincular.Show();
                                                                        }" />
                                                        </dx:ASPxButton>
                                                    </div>
                                                </HeaderTemplate>
                                            </dx:GridViewCommandColumn>
                                        </Columns>
                                    </dx:ASPxGridView>

                                    <!-- ####  gridAtos-->


                                    <!-- Popup  popupAtosVincular -->

                                    <div>
                                        <dx:ASPxPopupControl ID="popupAtosVincular" ClientInstanceName="popupAtosVincular" runat="server" Theme="MetropolisBlue"
                                            PopupElementID="popupArea" CloseAction="CloseButton"
                                            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Atos" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
                                            <ClientSideEvents Init="function(s, e) {	
	                                                            popupAtosVincular.Hide();
                                                            }"
                                                Shown="function(s, e) {

                                                }" />
                                            <ContentCollection>
                                                <dx:PopupControlContentControl runat="server">
                                                    <div>

                                                        <%--gridAtosVincular--%>

                                                        <dx:ASPxGridView ID="gridAtosParaVincular" ClientInstanceName="gridAtosParaVincular" Theme="MetropolisBlue" runat="server" AutoGenerateColumns="False" DataSourceID="odsAtoSetorParaVincular" OnCustomUnboundColumnData="gridAtosParaVincular_CustomUnboundColumnData" Width="100%" KeyFieldName="Id">
                                                            <Settings ShowFilterRow="True" />
                                                            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
                                                            <Columns>
                                                                <dx:GridViewDataTextColumn FieldName="Id_Ato" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn FieldName="Id_Setor" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn Caption="Codigo" FieldName="codigo" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="3" Width="80px">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="descricao" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="4">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn Caption="Ativo" FieldName="Ativo" UnboundType="Boolean" ShowInCustomizationForm="True" VisibleIndex="5" Visible="False">
                                                                </dx:GridViewDataTextColumn>
                                                            </Columns>
                                                        </dx:ASPxGridView>

                                                        <%--gridAtosVincular--%>

                                                        <br />


                                                        <%--CallBack CallbackAtos--%>

                                                        <dx:ASPxCallback ID="CallbackAtos" runat="server" ClientInstanceName="CallbackAtos"
                                                            OnCallback="ASPxCallbackAtos_Callback">
                                                            <ClientSideEvents
                                                                EndCallback="function(s, e) {
                                                                                            gridAtos.Refresh();
                                                                                        }" />
                                                        </dx:ASPxCallback>

                                                        <%--CallBack CallbackAtos--%>


                                                        <%--Botoes atualizar e Cancelar--%>

                                                        <div class="divItemLinhaDireita">

                                                            <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                                <ClientSideEvents Click="function(s, e) {
                                                                                    gridAtosParaVincular.GetSelectedFieldValues('Id_Ato', OnGetSelectedFieldValuesAtos);
                                                                                    
                                                                                 }" />
                                                            </dx:ASPxButton>
                                                            <dx:ASPxButton ID="btnCancelar" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                                <ClientSideEvents Click="function(s, e) {
	                                                                popupAtosVincular.Hide();
                                                                }" />
                                                            </dx:ASPxButton>

                                                        </div>

                                                        <%--Botoes atualizar e Cancelar--%>
                                                    </div>
                                                </dx:PopupControlContentControl>
                                            </ContentCollection>
                                        </dx:ASPxPopupControl>
                                    </div>
                                    <!-- Popup   popupAtosVincular -->

                                    <!-- #### gridAtos -->
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Text="Fiscais">
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl2" runat="server">

                                    <!-- #### gridFiscais -->

                                    <dx:ASPxGridView ID="gridFiscais" ClientInstanceName="gridFiscais" runat="server" AutoGenerateColumns="False" DataSourceID="odsFiscais" Width="100%" EnableTheming="True" Theme="MetropolisBlue" KeyFieldName="Id">
                                        <SettingsPager PageSize="5">
                                        </SettingsPager>
                                        <Settings ShowFilterRow="True" />
                                        <SettingsBehavior ConfirmDelete="True" />
                                        <SettingsEditing Mode="PopupEditForm">
                                        </SettingsEditing>
                                        <SettingsDataSecurity AllowEdit="False" />
                                        <SettingsPopup>
                                            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                        </SettingsPopup>
                                        <Columns>
                                            <dx:GridViewDataTextColumn VisibleIndex="1" Width="80px" Caption="#">
                                                <DataItemTemplate>
                                                    <div align="center">
                                                        <dx:ASPxButton ID="btAtivaInativar" runat="server" Text="Ativar" OnLoad="btAtivaInativar_Load" RenderMode="Link" AutoPostBack="false" Theme="MetropolisBlue"></dx:ASPxButton>
                                                    </div>
                                                </DataItemTemplate>
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataCheckColumn FieldName="Ativo" VisibleIndex="4" Width="50px">
                                            </dx:GridViewDataCheckColumn>
                                            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="0" Visible="false">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Fiscal.Id" VisibleIndex="2" Width="50px" CellStyle-HorizontalAlign="Left">
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Fiscal.Usuario.Nome" VisibleIndex="3">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="50px" ShowClearFilterButton="True">
                                                <HeaderTemplate>
                                                    <div class="divItemLinhaCentral">
                                                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo" Theme="MetropolisBlue">
                                                            <ClientSideEvents Click="function(s, e) {
	                                                            gridFiscaisVincular.Refresh();    
                                                                popupFiscaisVincular.Show();
                                                        }" />
                                                        </dx:ASPxButton>
                                                    </div>
                                                </HeaderTemplate>
                                            </dx:GridViewCommandColumn>
                                        </Columns>
                                    </dx:ASPxGridView>

                                    <!-- #### gridFiscais -->


                                    <!-- Popup  popupFiscaisVincular -->

                                    <div>
                                        <dx:ASPxPopupControl ID="popupFiscaisVincular" ClientInstanceName="popupFiscaisVincular" runat="server" Theme="MetropolisBlue"
                                            PopupElementID="popupArea" CloseAction="CloseButton"
                                            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Fiscais" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
                                            <ClientSideEvents Init="function(s, e) {	
	                                                            popupFiscaisVincular.Hide();
                                                            }"
                                                Shown="function(s, e) {

                                                            }" />
                                            <ContentCollection>
                                                <dx:PopupControlContentControl runat="server">

                                                    <div>

                                                        <%--gridFiscaisVincular--%>

                                                        <dx:ASPxGridView ID="gridFiscaisVincular" ClientInstanceName="gridFiscaisVincular" runat="server" AutoGenerateColumns="False" DataSourceID="odsFiscalSetorParaVincular" KeyFieldName="Id" Width="100%">
                                                            <Settings ShowFilterRow="True" />
                                                            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
                                                            <Columns>
                                                                <dx:GridViewCommandColumn ShowClearFilterButton="True" Visible="False" VisibleIndex="0">
                                                                </dx:GridViewCommandColumn>
                                                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn Caption="Código Usuário" FieldName="Id" VisibleIndex="1" Width="50px" Visible="False">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="Nome" VisibleIndex="3">
                                                                </dx:GridViewDataTextColumn>
                                                            </Columns>
                                                        </dx:ASPxGridView>

                                                        <%--gridFiscaisVincular--%>




                                                        <br />

                                                        <%--CallBack CallbackFiscais--%>

                                                        <dx:ASPxCallback ID="CallbackFiscais" runat="server" ClientInstanceName="CallbackFiscais"
                                                            OnCallback="CallbackFiscais_Callback">
                                                            <ClientSideEvents EndCallback="function(s, e) {
                                                                                     gridFiscais.Refresh();
                                                                                     gridFiscaisVincular.Refresh();
 
                                                                                    }" />
                                                        </dx:ASPxCallback>

                                                        <%--CallBack CallbackFiscais--%>

                                                        <%--Botoes atualizar e Cancelar--%>

                                                        <div class="divItemLinhaDireita">

                                                            <dx:ASPxButton ID="btnAtualizarFiscais" ClientInstanceName="btnAtualizarFiscais" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                                <ClientSideEvents Click="function(s, e) {
			                                                                        //Pega id do usuario e envia para o metodo
                                                                                    gridFiscaisVincular.GetSelectedFieldValues('Id', OnGetSelectedFieldValuesFiscais);

                                                                                 }" />
                                                            </dx:ASPxButton>
                                                            <dx:ASPxButton ID="btnCancelarFiscais" ClientInstanceName="btnCancelarFiscais" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                                <ClientSideEvents Click="function(s, e) {
	                                                                popupFiscaisVincular.Hide();
                                                                }" />
                                                            </dx:ASPxButton>
                                                        </div>

                                                    </div>

                                                </dx:PopupControlContentControl>
                                            </ContentCollection>
                                        </dx:ASPxPopupControl>
                                    </div>

                                    <!-- Popup   popupFiscaisVincular -->

                                    <!-- #### gridFiscais -->

                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Text="Responsáveis">
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl3" runat="server">

                                    <!-- #### gridResponsaveis -->
                                    <dx:ASPxGridView ID="gridResponsaveis" ClientInstanceName="gridResponsaveis" runat="server" AutoGenerateColumns="False" DataSourceID="odsResponsaveisPorSetor" Width="100%" EnableTheming="True" Theme="MetropolisBlue" KeyFieldName="Id">
                                        <SettingsPager PageSize="5">
                                        </SettingsPager>
                                        <Settings ShowFilterRow="True" />
                                        <SettingsBehavior ConfirmDelete="True" />
                                        <SettingsEditing Mode="PopupEditForm">
                                        </SettingsEditing>
                                        <SettingsDataSecurity AllowEdit="False" />
                                        <SettingsPopup>
                                            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                        </SettingsPopup>
                                        <Columns>
                                            <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" VisibleIndex="0" Visible="False">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Responsáveis" FieldName="Responsavel.Nome" VisibleIndex="2">
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Responsavel.Id" VisibleIndex="1" Width="50px">
                                                <CellStyle HorizontalAlign="Left">
                                                </CellStyle>
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="50px" ShowClearFilterButton="True">
                                                <HeaderTemplate>
                                                    <div class="divItemLinhaCentral">
                                                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                                                            <ClientSideEvents Click="function(s, e) {
                                                                gridResponsavelVincular.Refresh(); 
                                                                popupResponsavelVincular.Show();
                                                            }" />
                                                        </dx:ASPxButton>
                                                    </div>
                                                </HeaderTemplate>
                                            </dx:GridViewCommandColumn>
                                        </Columns>
                                    </dx:ASPxGridView>
                                    <!-- Popup  popupResponsavelVincular -->

                                    <div>
                                        <dx:ASPxPopupControl ID="popupResponsavelVincular" ClientInstanceName="popupResponsavelVincular" runat="server" Theme="MetropolisBlue"
                                            PopupElementID="popupArea" CloseAction="CloseButton"
                                            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Responsavel" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
                                            <ClientSideEvents Init="function(s, e) {	
									                                popupResponsavelVincular.Hide();
							        	                        }" />
                                            <ContentCollection>
                                                <dx:PopupControlContentControl runat="server">
                                                    <div>

                                                        <%--gridResponsavelVincular--%>

                                                        <dx:ASPxGridView ID="gridResponsavelVincular" ClientInstanceName="gridResponsavelVincular" runat="server" AutoGenerateColumns="False" DataSourceID="odsResponsavelVincular" KeyFieldName="Id" Width="100%" Theme="MetropolisBlue">
                                                            <Settings ShowFilterRow="True" />
                                                            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />

                                                            <Columns>
                                                                <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn Caption="Código Usuário" FieldName="Id" Visible="False" VisibleIndex="1" Width="50px">
                                                                </dx:GridViewDataTextColumn>
                                                                <dx:GridViewDataTextColumn Caption="Responsável" FieldName="Nome" VisibleIndex="3">
                                                                </dx:GridViewDataTextColumn>
                                                            </Columns>

                                                        </dx:ASPxGridView>

                                                        <%--gridResponsavelVincular--%>

                                                        <br />

                                                        <%--CallBack CallbackResponsavel--%>

                                                        <dx:ASPxCallback ID="CallbackResponsavel" runat="server" ClientInstanceName="CallbackResponsavel"
                                                            OnCallback="CallbackResponsavel_Callback">
                                                            <ClientSideEvents EndCallback="function(s, e) {
                                                                                            gridResponsaveis.Refresh();
                                                                                            gridResponsavelVincular.Refresh();
                                                                                        }" />
                                                        </dx:ASPxCallback>

                                                        <%--CallBack CallbackResponsavel--%>

                                                        <%--Botoes atualizar e Cancelar--%>

                                                        <div class="divItemLinhaDireita">

                                                            <dx:ASPxButton ID="btnAtualizarResponsavel" ClientInstanceName="btnAtualizarResponsavel" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                                <ClientSideEvents Click="function(s, e) {
				                                                    gridResponsavelVincular.GetSelectedFieldValues('Id', OnGetSelectedFieldValuesResponsavel);
			                                                     }" />
                                                            </dx:ASPxButton>
                                                            <dx:ASPxButton ID="btnCancelarResponsavel" ClientInstanceName="btnCancelarResponsavel" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                                <ClientSideEvents Click="function(s, e) {
										                                            popupResponsavelVincular.Hide();
									                                            }" />
                                                            </dx:ASPxButton>

                                                        </div>

                                                    </div>
                                                </dx:PopupControlContentControl>
                                            </ContentCollection>
                                        </dx:ASPxPopupControl>
                                    </div>
                                    <!-- Popup   popupResponsavelVincular -->

                                    <!-- #### gridResponsaveis -->
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                        <dx:TabPage Text="Relatório">
                            <ContentCollection>
                                <dx:ContentControl ID="ContentControl4" runat="server">
                                    <table>
                                        <tr>
                                            <td>
                                                <dx:ASPxCheckBox ID="cbxRelatorioSomenteAtosAtivos" ClientInstanceName="cbxRelatorioSomenteAtosAtivos" runat="server" Text="Somente ativos" Theme="MetropolisBlue"></dx:ASPxCheckBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <dx:ASPxButton ID="btImprimirRelatorioAtos" runat="server" Text="Download do relatório de atos" Theme="MetropolisBlue" OnClick="btImprimirRelatorioAtos_Click"></dx:ASPxButton>
                                            </td>
                                        </tr>
                                    </table>
                                </dx:ContentControl>
                            </ContentCollection>
                        </dx:TabPage>
                    </TabPages>
                </dx:ASPxPageControl>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

    <dx:ASPxGridViewExporter ID="gridViewExporter" runat="server" GridViewID="gridAtos"></dx:ASPxGridViewExporter>

    <asp:ObjectDataSource ID="odsResponsaveis" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Framework.BLL.SisUsuarioBLL">
        <SelectParameters>
            <asp:Parameter DefaultValue="Nome" Name="ASort" Type="String"></asp:Parameter>
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsFiscais" runat="server" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscFiscalSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaFiscalSetorTodos" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL" UpdateMethod="Update" OnSelecting="odsAtoSetor_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idSetor" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsResponsaveisPorSetor" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsResponsavelSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaResponsaveisPorSetor" TypeName="FEESC.Model.BLL.Visa.VsResponsavelSetorBLL" UpdateMethod="Update" OnSelecting="odsAtoSetor_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idSetor" Type="Int32" DefaultValue="18" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAtoSetor" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAtoSetorFiscalizacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaAtosPorSetorSomenteAtivos" TypeName="FEESC.Model.BLL.Visa.VsAtoSetorFiscalizacaoBLL" UpdateMethod="Update" OnSelecting="odsAtoSetor1_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idSetor" Type="Int32" />
            <asp:Parameter Name="ativo" Type="Boolean" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAtoSetorParaVincular" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAtoSetorFiscalizacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaAtosNaoVinculadosNoSetor" TypeName="FEESC.Model.BLL.Visa.VsAtoSetorFiscalizacaoBLL" UpdateMethod="Update" OnSelecting="odsAtoSetor_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idSetor" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsFiscalSetorParaVincular" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.UsuarioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaUsuarioFiscalNaoVinculadoaoSetor" TypeName="FEESC.Model.BLL.Siatu.UsuarioBLL" UpdateMethod="Update" OnSelecting="odsAtoSetor_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idSetor" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsResponsavelVincular" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.UsuarioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaUsuarioResponsaveisNaoVinculadosNoSetor" TypeName="FEESC.Model.BLL.Siatu.UsuarioBLL" UpdateMethod="Update" OnSelecting="odsAtoSetor_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idSetor" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
