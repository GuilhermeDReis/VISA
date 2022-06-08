<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="VoltarProcesso.aspx.cs" Inherits="Visa.Pages.Administrativo.VoltarProcesso" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Src="~/UserControl/Visa/Selecao/UcSelecaoAlvaraSanitario.ascx" TagName="UcSelecaoAlvaraSanitario" TagPrefix="uc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        function OnPCInit() {
            AdjustPCSize();
        }
        function AdjustPCSize() {
            popupAndamento.UpdatePosition();
        }

        function OnGetSelectedFieldValuesFiscal(valor) {

            if (valor.length == 0) return;

            txtNome.SetText(valor[0][1]);

            hfFiscal.Set("IdFiscal", valor[0][0]);

        }

        function OnGetSelectedFieldValuesCoordenador(valorSelecionado) {

            if (valorSelecionado.length == 0) return;

            txtNome.SetText(valorSelecionado[0][1]);

            hfCoordenador.Set("IdCoordenador", valorSelecionado[0][0]);

        }


    </script>





    <%--###### pesquisa--%>
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" EnableDefaultAppearance="False" Width="100%" HeaderText="Filtros" Theme="MetropolisBlue">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
                <dx:ASPxCallbackPanel ID="ASPxCallbackPanel1" runat="server" Width="100%">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table>
                                <tr>
                                    <td style="padding-right: 5px;">
                                        <dx:ASPxTextBox ID="tbProc" Caption="Processo:" runat="server" Theme="MetropolisBlue" Width="200px" ClientInstanceName="tbProc">
                                            <CaptionSettings Position="Top"></CaptionSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" Text="Pesquisar" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {  
                                  gridPrincipal.PerformCallback();    
}" />
                            </dx:ASPxButton>
                            <br />
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <%--###### pesquisa--%>


    <dx:ASPxGridView ID="gridPrincipal" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" DataSourceID="sqlControle" OnCustomCallback="gridPrincipal_CustomCallback" OnCustomUnboundColumnData="gridPrincipal_CustomUnboundColumnData" ClientInstanceName="gridPrincipal" KeyFieldName="ID_PROCESSO" OnHtmlRowPrepared="gridPrincipal_HtmlRowPrepared">
        <Columns>
            <dx:GridViewDataTextColumn Caption="Processo" FieldName="PROCESSO" VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CpfCnpj" UnboundType="String" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Razão social" FieldName="RazaoSoc" UnboundType="String" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Tipo do processo" FieldName="TIPO_PROCESSO" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Status" FieldName="Status" UnboundType="String" VisibleIndex="4">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data de petição" FieldName="DATA_PETICAO" VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data de emissão" FieldName="DATA_EMISSAO" VisibleIndex="6">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data de validade" FieldName="DATA_VALIDADE" VisibleIndex="7">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Placa do veículo" FieldName="PLACA" VisibleIndex="8">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="8">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_ALVARA_SANITARIO" Visible="False" VisibleIndex="9">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_LICENCA_TRANSPORTE" Visible="False" VisibleIndex="10">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_PROCESSO" Visible="False" VisibleIndex="11">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_SEG_VIA" Visible="False" VisibleIndex="12">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_BAIXA_RT" Visible="False" VisibleIndex="14">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="ID_INC_RT" Visible="False" VisibleIndex="15">
            </dx:GridViewDataTextColumn>
        </Columns>
        <SettingsBehavior AllowSelectSingleRowOnly="True" />
        <Settings ShowTitlePanel="True" />
        <SettingsText Title="Processos" />
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        <Templates>
            <DetailRow>


                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Theme="MetropolisBlue" Font-Bold="True" Text="Ações disponíveis para este processo:">
                </dx:ASPxLabel>


                <div>
                    <cc1:FHyperLink ID="hlAndamento" runat="server" Theme="MetropolisBlue" Text="Visualizar andamento do processo no Visa" ClientInstanceName="hlAndamento">
                        <ClientSideEvents Click="function(s, e) {
	cbpProcVisa.PerformCallback();
	popupAndamento.Show();
}" />
                    </cc1:FHyperLink>
                </div>

            </DetailRow>
        </Templates>
    </dx:ASPxGridView>
    <cc1:FSqlDataSource ID="sqlControle" runat="server" OnSelecting="sqlControle_Selecting">
    </cc1:FSqlDataSource>


    <dx:ASPxPopupControl ID="popupAndamento" runat="server" Theme="MetropolisBlue" ClientInstanceName="popupAndamento" HeaderText="Andamento do processo  no Visa" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="1000px">
        <ClientSideEvents Shown="function(s, e) {
	OnPCInit();
}"></ClientSideEvents>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxCallbackPanel ID="cbpProcVisa" runat="server" Width="100%" ClientInstanceName="cbpProcVisa" OnCallback="cbpProcVisa_Callback" Theme="MetropolisBlue" Height="400px" ScrollBars="Vertical">
                    <ClientSideEvents EndCallback="function(s, e) {
	popupAndamento.UpdatePosition();
}" />
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Font-Bold="True" Font-Size="Small" Text="Análise de documentação" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbAnaliseObs" runat="server" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxGridView ID="gridAnaliseDocumentacao" ClientInstanceName="gridAnaliseDocumentacao" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gridAnaliseDocumentacao_CustomUnboundColumnData" OnCustomCallback="gridAnaliseDocumentacao_CustomCallback">
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="AnaliseDocumentacao.Processo.Id" ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="AnaliseDocumentacao.Processo" ShowInCustomizationForm="True" VisibleIndex="1" Width="100px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Solicitação" FieldName="DataSolicitacao" ShowInCustomizationForm="True" VisibleIndex="2" Width="120px">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Conclusão" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="3" Width="120px">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataCheckColumn Caption="Aprovado" FieldName="Aprovado" UnboundType="Boolean" ShowInCustomizationForm="True" VisibleIndex="9" Width="65px">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" ShowInCustomizationForm="True" VisibleIndex="5" Width="120px">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Usuários" FieldName="Fiscal" UnboundType="String" ShowInCustomizationForm="True" VisibleIndex="6">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="AnaliseDocumentacao.Observacao" ShowInCustomizationForm="True" VisibleIndex="8">
                                    </dx:GridViewDataTextColumn>
                                </Columns>
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <SettingsText Title="Análise de documentação" EmptyDataRow="Não foram localizadas análises para este processo" />
                            </dx:ASPxGridView>

                            <%-- <div>
                                <cc1:FHyperLink ID="hlAdicionarProcessoAoFluxo" runat="server" Theme="MetropolisBlue" Text="Adicionar processo ao fluxo." ClientInstanceName="hlAdicionarProcessoAoFluxo"  OnLoad="hlAdicionarProcessoAoFluxo_Load">
                                    <ClientSideEvents Click="function(s, e) {

                                                                    CallBackAdicionarProcessoAoFluxo.PerformCallback();
	                                                                //gridAnaliseDocumentacao.Refresh();
                                                                }" />
                                </cc1:FHyperLink>
                            </div>--%>

                            <%-- <dx:ASPxCallback ID="CallBackAdicionarProcessoAoFluxo" runat="server" ClientInstanceName="CallBackAdicionarProcessoAoFluxo" OnCallback="CallBackAdicionarProcessoAoFluxo_Callback">
                                
                            </dx:ASPxCallback>--%>

                            <br />
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Font-Bold="True" Font-Size="Small" Text="Fiscalizações" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbFiscObs" runat="server" Theme="MetropolisBlue">
                            </dx:ASPxLabel>

                            <dx:ASPxGridView ID="gridFiscalizacao" ClientInstanceName="gridFiscalizacao" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gridFiscalizacao_CustomUnboundColumnData" OnCustomCallback="gridFiscalizacao_CustomCallback" KeyFieldName="Id">
                                <ClientSideEvents EndCallback="function(s, e) {
	popupAndamento.UpdatePosition();
}" />
                                <Columns>
                                    <dx:GridViewDataDateColumn FieldName="DataInclusão" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de Conclusão" Width="120px" FieldName="DataConclusao" ShowInCustomizationForm="True" VisibleIndex="4">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="9">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Parecer" ShowInCustomizationForm="True" VisibleIndex="11" Visible="False">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn FieldName="AnaliseAtual" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                                    </dx:GridViewDataCheckColumn>
                                    <dx:GridViewDataDateColumn FieldName="DataParecer" ShowInCustomizationForm="True" Visible="False" VisibleIndex="13">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn FieldName="DataDeferimento" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="15">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" Width="100px" FieldName="Fiscalizacao.Processo" ShowInCustomizationForm="True" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Numero" Visible="false">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Fiscalizacao.Processo.Exercicio" Visible="false" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Setor" FieldName="Setor.Descricao" VisibleIndex="7">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Fiscais" FieldName="Fiscais" ShowInCustomizationForm="True" VisibleIndex="10" UnboundType="String">
                                        <DataItemTemplate>
                                            <asp:Table ID="tbFiscalData" runat="server">
                                            </asp:Table>
                                        </DataItemTemplate>
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataComboBoxColumn Caption="Situação" FieldName="Status" ShowInCustomizationForm="True" VisibleIndex="5">
                                        <PropertiesComboBox>
                                            <Items>
                                                <dx:ListEditItem Text="Aguardando envio para o fiscal" Value="0" />
                                                <dx:ListEditItem Text="Enviado para o fiscal" Value="1" />
                                                <dx:ListEditItem Text="Aguardando aprovação do coordenador" Value="2" />
                                                <dx:ListEditItem Text="Deferido pelo coordenador" Value="3" />
                                                <dx:ListEditItem Text="Indeferido pelo coordenador" Value="4" />
                                                <dx:ListEditItem Text="Deferido pelo setor administrativo" Value="5" />
                                                <dx:ListEditItem Text="Indeferido pelo setor administrativo" Value="6" />
                                            </Items>
                                        </PropertiesComboBox>
                                    </dx:GridViewDataComboBoxColumn>
                                </Columns>
                                <SettingsBehavior ColumnResizeMode="NextColumn" />
                                <SettingsText Title="Fiscalização" EmptyDataRow="Não localizado fiscalizações para este processo." />
                                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                                <Templates>
                                    <DetailRow>
                                        <dx:ASPxLabel ID="lbParecer" runat="server" ClientInstanceName="lbParecer" Theme="MetropolisBlue" OnInit="lbParecer_Init">
                                        </dx:ASPxLabel>
                                    </DetailRow>
                                </Templates>
                            </dx:ASPxGridView>
                            <br />
                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Font-Bold="True" Font-Size="Small" Text="Setor administrativo (Impressão/Assinatura/Retirada)" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <br />
                            <dx:ASPxLabel ID="lbAdmObs" runat="server" Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                            <dx:ASPxGridView ID="gridProcAdm" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gridProcAdm" OnCustomCallback="gridProcAdm_CustomCallback" OnCustomUnboundColumnData="gridProcAdm_CustomUnboundColumnData">
                                <Columns>
                                    <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Situação" FieldName="Situacao" ShowInCustomizationForm="True" UnboundType="String" VisibleIndex="2">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Processo" FieldName="ProcessoNum" ShowInCustomizationForm="True" VisibleIndex="1" UnboundType="String">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn Caption="Nome da pessoa" FieldName="NomePessoaRetirada" ShowInCustomizationForm="True" VisibleIndex="7">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de assinatura" FieldName="DataAssinatura" ShowInCustomizationForm="True" VisibleIndex="4">
                                        <PropertiesDateEdit DisplayFormatString="">
                                        </PropertiesDateEdit>
                                    </dx:GridViewDataDateColumn>
                                    <dx:GridViewDataDateColumn Caption="Data de retirada" FieldName="DataRetirada" ShowInCustomizationForm="True" VisibleIndex="6">
                                        <PropertiesDateEdit DisplayFormatString="">
                                        </PropertiesDateEdit>
                                    </dx:GridViewDataDateColumn>
                                </Columns>
                                <SettingsText Title="Processo administrativo" EmptyDataRow="Não foi encontrado item no setor administrativo para este processo" />
                            </dx:ASPxGridView>
                            <br />
                            <br />

                            <%--####################################################### botoes--%>
                            Retornar processo?
                              <div style="height: 20px; width: 600px">
                              </div>

                            <div class="divItemLinhaEsquerda">
                                <dx:ASPxButton ID="btnVoltarProcesso" runat="server" AutoPostBack="false" EnableTheming="True" Text="Sim" Theme="MetropolisBlue" Width="50px" RenderMode="Button">
                                    <ClientSideEvents Click="function(s, e) {   
                                                                                 popupConfirmaRetornoProcesso.Show(); 
                                                                                                                            
                                                                            }" />
                                </dx:ASPxButton>
                            </div>
                            <div class="divItemLinhaEsquerda">
                                <dx:ASPxButton ID="btnCancelarAcao" runat="server" EnableTheming="True" Text="Não" Theme="MetropolisBlue" Width="50px" RenderMode="Button">
                                    <ClientSideEvents Click="function(s, e) { }" />
                                </dx:ASPxButton>
                            </div>

                            <%--####################################################### botoes--%>

                            <%--####################################################### PopUp Confirmar Processo--%>

                            <dx:ASPxPopupControl ID="popupConfirmaRetornoProcesso" ClientInstanceName="popupConfirmaRetornoProcesso" runat="server"
                                PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
                                Modal="True" HeaderText="Confirmar Retorno do Processo" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
                                <ClientSideEvents Init="function(s, e) {
txtNome.SetVisible(false);                                    	
popupConfirmaRetornoProcesso.Hide();
}" />
                                <ContentCollection>
                                    <dx:PopupControlContentControl runat="server">

                                        <dx:ASPxRadioButtonList ID="rblFiscalCoordenador" ClientInstanceName="rblFiscalCoordenador" runat="server" EnableTheming="True" RepeatDirection="Horizontal" SelectedIndex="0" Theme="MetropolisBlue" Width="100%">
                                            <Paddings PaddingLeft="0px" />
                                            <ClientSideEvents Init="function(s, e) {
                                                    if(rblFiscalCoordenador.GetValue() == 0){
                                                        txtNome.SetVisible(false);
                                                        hfVoltarProcesso.Set('statusVoltarProcesso', 0);                                                        
		                                                    
                                                    };}"
                                                ValueChanged="function(s, e) {
                                                
                                                    if(rblFiscalCoordenador.GetValue() == 0){
                                                        txtNome.SetVisible(false);
                                                        hfVoltarProcesso.Set('statusVoltarProcesso', 0);                                                        
		                                                    
                                                    };
                                                    if(rblFiscalCoordenador.GetValue() == 1){
                                                        txtNome.SetVisible(true);
		                                                txtNome.SetCaption('Selecione um Fiscal: ');	 
                                                        hfVoltarProcesso.Set('statusVoltarProcesso', 1);                                                                                                                     
                                                    };
                                                    if(rblFiscalCoordenador.GetValue() == 2){
                                                       txtNome.SetVisible(true); 
		                                               txtNome.SetCaption('Selecione um Coordenador: ');	
                                                       hfVoltarProcesso.Set('statusVoltarProcesso', 2);                                                        
                                                        
                                                    };
}" />
                                            <Items>
                                                <dx:ListEditItem Selected="True" Text="Aguardando envio para Fiscal" Value="0" />
                                                <dx:ListEditItem Text="Fiscal" Value="1" />
                                                <dx:ListEditItem Text="Coordenação" Value="2" />
                                            </Items>
                                            <Border BorderStyle="None" />
                                        </dx:ASPxRadioButtonList>

                                        <div class="divItemLinhaEsquerda" style="padding-top: 0px; margin-left: 10px; width: 100%">
                                            <dx:ASPxTextBox ID="txtNome" ClientInstanceName="txtNome" Caption="Selecione um " runat="server" Width="200px" ReadOnly="True">
                                                <ClientSideEvents GotFocus="function(s, e) {
                                                    
                                                    if(rblFiscalCoordenador.GetValue() == 1){
		                                               popupAddFiscal.Show();
                                                    };
                                                    if(rblFiscalCoordenador.GetValue() == 2){
		                                                popupAddCoordenador.Show();
                                                    };

	
}" />
                                            </dx:ASPxTextBox>
                                        </div>


                                        <%--Botoes atualizar e Cancelar--%>

                                        <div class="divItemLinhaDireita">
                                            <dx:ASPxButton ID="ASPxButton9" ClientInstanceName="btnConfirmar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Confirmar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s, e) {  
//CHAMAR CALLBACK
callbackVoltarProcesso.PerformCallback();
popupConfirmaRetornoProcesso.Hide();                
}" />
                                            </dx:ASPxButton>
                                            <dx:ASPxButton ID="ASPxButton10" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s, e) {
popupConfirmaRetornoProcesso.Hide();
}" />
                                            </dx:ASPxButton>
                                        </div>

                                        <%--Botoes atualizar e Cancelar--%>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>

                            <%--####################################################### PopUp Confirmar Processo--%>

                            <%--####################################################### PopUp Add Nomes--%>

                            <%--popupAddFiscal--%>

                            <dx:ASPxPopupControl ID="popupAddFiscal" ClientInstanceName="popupAddFiscal" runat="server"
                                PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
                                Modal="True" HeaderText="Adicionar Fiscal" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
                                <ClientSideEvents Init="function(s, e) {	
popupAddFiscal.Hide();
}" />
                                <ContentCollection>
                                    <dx:PopupControlContentControl runat="server">
                                        <dx:ASPxGridView ID="gridFiscais" runat="server" ClientInstanceName="gridFiscais" Width="100%" KeyFieldName="Id" AutoGenerateColumns="False" DataSourceID="odsFiscais" EnableTheming="True" Theme="MetropolisBlue">
                                            <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                                            <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                                            <Columns>

                                                <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="0" Visible="false">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn FieldName="Usuario.Nome" VisibleIndex="1">
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <Styles>
                                                <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                                                </SelectedRow>
                                            </Styles>
                                        </dx:ASPxGridView>


                                        <%--Botoes atualizar e Cancelar--%>

                                        <div class="divItemLinhaDireita">
                                            <dx:ASPxButton ID="ASPxButton11" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s, e) { 
                                                  
gridFiscais.GetSelectedFieldValues('Id;Usuario.Nome',OnGetSelectedFieldValuesFiscal);
popupAddFiscal.Hide();                
}" />
                                            </dx:ASPxButton>
                                            <dx:ASPxButton ID="ASPxButton12" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s, e) {
popupAddFiscal.Hide();
}" />
                                            </dx:ASPxButton>
                                        </div>

                                        <%--Botoes atualizar e Cancelar--%>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>

                            <%--popupAddFiscal--%>

                            <asp:ObjectDataSource ID="odsFiscais" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaFiscaisAtivosVisa" TypeName="FEESC.Model.BLL.Visa.FiscalBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

                            <%--popupAddCoordenador--%>

                            <dx:ASPxPopupControl ID="popupAddCoordenador" ClientInstanceName="popupAddCoordenador" runat="server"
                                PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
                                Modal="True" HeaderText="Adicionar Coordenador" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
                                <ClientSideEvents Init="function(s, e) {	
popupAddCoordenador.Hide();
}" />
                                <ContentCollection>
                                    <dx:PopupControlContentControl runat="server">

                                        <dx:ASPxGridView ID="gridCoordenador" runat="server" KeyFieldName="Id" ClientInstanceName="gridCoordenador" Width="100%" AutoGenerateColumns="False" DataSourceID="odsFiscais" EnableTheming="True" Theme="MetropolisBlue">
                                            <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                                            <Columns>
                                                <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="0" Visible="false">
                                                </dx:GridViewDataTextColumn>
                                                <dx:GridViewDataTextColumn FieldName="Usuario.Nome" VisibleIndex="1">
                                                </dx:GridViewDataTextColumn>
                                            </Columns>
                                            <Styles>
                                                <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                                                </SelectedRow>
                                            </Styles>
                                        </dx:ASPxGridView>

                                        <%--Botoes atualizar e Cancelar--%>

                                        <div class="divItemLinhaDireita">
                                            <dx:ASPxButton ID="ASPxButton13" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s, e) {  
gridCoordenador.GetSelectedFieldValues('Id;Usuario.Nome',OnGetSelectedFieldValuesCoordenador);
popupAddCoordenador.Hide();                
}" />
                                            </dx:ASPxButton>
                                            <dx:ASPxButton ID="ASPxButton14" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s, e) {
popupAddCoordenador.Hide();
}" />
                                            </dx:ASPxButton>
                                        </div>

                                        <%--Botoes atualizar e Cancelar--%>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>

                            <%--popupAddCoordenador--%>
                            <asp:ObjectDataSource ID="odsCoordenador" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.FiscalBLL"></asp:ObjectDataSource>

                            <dx:ASPxHiddenField ID="hfCoordenador" ClientInstanceName="hfCoordenador" runat="server"></dx:ASPxHiddenField>
                            <dx:ASPxHiddenField ID="hfFiscal" ClientInstanceName="hfFiscal" runat="server"></dx:ASPxHiddenField>
                            <dx:ASPxHiddenField ID="hfVoltarProcesso" ClientInstanceName="hfVoltarProcesso" runat="server"></dx:ASPxHiddenField>

                            <dx:ASPxCallback ID="callbackVoltarProcesso" runat="server" ClientInstanceName="callbackVoltarProcesso" OnCallback="callbackVoltarProcesso_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
                                        cbpProcVisa.PerformCallback();
                                                                                    }" />
                            </dx:ASPxCallback>

                            <%--####################################################### PopUp Add Nomes--%>





                       <%--     <dx:ASPxPanel ID="pnRemoveProc" runat="server" Width="100%" ClientInstanceName="pnRemoveProc" OnLoad="pnRemoveProc_Load">
                                <PanelCollection>
                                    <dx:PanelContent runat="server">
                                        <div id="info-text" class="grid-texto">
                                            <span style="color: rgb(34, 34, 34); font-family: arial, sans-serif; font-size: 12.8000001907349px; font-style: normal; font-variant: normal; font-weight: bold; letter-spacing: normal; line-height: normal; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; display: inline !important; float: none; background-color: rgb(255, 255, 255);">Atenção!</span> O comando abaixo deve ser utilizado somente para <span style="color: rgb(34, 34, 34); font-family: arial, sans-serif; font-size: 12.8000001907349px; font-style: normal; font-variant: normal; font-weight: bold; letter-spacing: normal; line-height: normal; orphans: auto; text-align: start; text-indent: 0px; text-transform: none; white-space: normal; widows: 1; word-spacing: 0px; -webkit-text-stroke-width: 0px; display: inline !important; float: none; background-color: rgb(255, 255, 255);">processos que já foram 
                                emitidos, ou estão sendo tramitados pelo ERP</span> e que não 
                                devem aparecer para andamento no novo sistema VISA.

                                        </div>
                                        <dx:ASPxHyperLink ID="hlRemProc" runat="server" ClientInstanceName="hlRemProc" Text="Remover processo das telas de análise de documentação e fiscalização" OnLoad="hlRemProc_Load">
                                            <ClientSideEvents Click="function(s, e) {
	popupRemProc.Show();
	popupAndamento.UpdatePosition();
}" />
                                        </dx:ASPxHyperLink>

                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxPanel>

                            <dx:ASPxCallback ID="cbRevProc" runat="server" ClientInstanceName="cbRevProc" OnCallback="cbRevProc_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
	popupRemProc.Hide();
	cbpProcVisa.PerformCallback();
	popupAndamento.UpdatePosition();
	gridPrincipal.PerformCallback();
}" />
                            </dx:ASPxCallback>--%>




                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

</asp:Content>
