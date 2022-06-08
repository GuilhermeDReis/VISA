<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Estruturas.aspx.cs" Inherits="Visa.Pages.Administrativo.Estruturas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        var myObj;

        function PreencheEditar(index) {

            if (index != null)
                CallbackUpdate.PerformCallback(index);
        }
        
        function LimpaObjeto() {

            hfEstrutura.Set("IdEstruturaPai", 0);
            hfEstrutura.Set("EstruturaPaiTitulo", "");
            myObj = {
                Id: 0,
                Tipo: -1,
                TipoSelecionado: -1,
                EstruturaPaiId: '',
                EstruturaPaiTitulo: '',
                Titulo: '',
                VisualizarMenu: '',
                VisualizarMenuSelecionado: -1,
                Controller: '',
                CampoLigacaoPai: '',
                VisaoInicial: '',
                ComandoInicialController: '',
                ParametroInicialController: '',
                SelecaoGrid: '',
                SelecaoGridSelecionado: -1,
                URL: '',
                ChavePrimaria: '',
                TextoAgenda: '',
                DataInicio: '',
                DataFim: ''
            }

            PreencheLimpaCampos(myObj);            
        }

        function OnGetSelectedFieldValuesEstruturaPai(valorSelecionado) {

            if (valorSelecionado.length == 0) return;
            
            hfEstrutura.Set("IdEstruturaPai", valorSelecionado[0][0]);
            hfEstrutura.Set("EstruturaPaiTitulo", valorSelecionado[0][1]);
            txtEstruturaPai.SetText(valorSelecionado[0][1]);
        }

        function verificaNulo(componente) {

            if (componente.GetValue() != null) {
                return true;
            }
            return false;
        }

        function PreencheLimpaCampos(obj) {

            //se myObj estiver preenchido preenchera os campos, do contrario limpa campos.            
            hfEstrutura.Set("Id", obj.Id);
            hfEstrutura.Set("IdEstruturaPai",obj.EstruturaPaiId );
            hfEstrutura.Set("EstruturaPaiTitulo", obj.EstruturaPaiTitulo);

            cbTipo.SetSelectedIndex(obj.Tipo);
            txtEstruturaPai.SetText(obj.EstruturaPaiTitulo);
            txtTitulo.SetText(obj.Titulo);
            cbVisualizarMenu.SetSelectedIndex(obj.VisualizarMenu ? 0: 1);
            txtController.SetText(obj.Controller);
            txtLigacaoPai.SetText(obj.CampoLigacaoPai);
            txtVisaoInicial.SetText(obj.VisaoInicial);
            txtComandoInicial.SetText(obj.ComandoInicialController);
            txtParamentoInicial.SetText(obj.ParametroInicialController);
            cbSelecaoGrid.SetSelectedIndex(obj.SelecaoGridSelecionado);
            txtUrl.SetText(obj.URL);
            txtTexto.SetText(obj.TextoAgenda);
            txtDataInicio.SetText(obj.DataInicio);
            txtDataFim.SetText(obj.DataFim);                                  
        }
         
    </script>
        
    <dx:ASPxGridView ID="gridEstruturas" ClientInstanceName="gridEstruturas" DataSourceID="odsGridEstruturas" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" EnableTheming="True" OnCustomCallback="gridEstruturas_CustomCallback">
         <ClientSideEvents CustomButtonClick="function(s, e) {
                                                if (e.buttonID == 'editar') {
	                                                gridEstruturas.GetRowValues(e.visibleIndex,'Id', PreencheEditar);
                                                    e.processOnServer = false;
                                                } else {
                                                    e.processOnServer = true;
                                                }	
                                    }" />
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Estruturas" />
        <Columns>
            <dx:GridViewCommandColumn ShowClearFilterButton="True" ShowDeleteButton="True" ShowEditButton="false" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                <HeaderTemplate>
                    <div class="divItemLinhaCentral">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                            <ClientSideEvents Click="function(s, e) {   
                                                                        LimpaObjeto();
                                                                        popupPrincipal.Show();	                                                                       
                                                                    }" />
                        </dx:ASPxButton>
                    </div>
                </HeaderTemplate>

                 <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="editar" Text="Editar">
                        <Styles>
                        </Styles>
                    </dx:GridViewCommandColumnCustomButton>
                </CustomButtons>

            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Width="50px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Titulo" VisibleIndex="2" Width="200px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Tipo" VisibleIndex="3" Width="150px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataCheckColumn FieldName="VerNoMenu" VisibleIndex="4" Width="100px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataTextColumn FieldName="Url" VisibleIndex="5">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Controller" VisibleIndex="6">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="EstruturaPai.Titulo" Caption="Estrutura Pai" VisibleIndex="7">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
        </Columns>
    </dx:ASPxGridView>

    <dx:ASPxPopupControl ID="popupEstrutura" ClientInstanceName="popupEstrutura" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" Modal="True" HeaderText="Estrutura pai" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {            	
	                                                            popupEstrutura.Hide();
                                                            }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <%--GRID gridEstruturaPai--%>
              <dx:ASPxGridView ID="gridEstruturaPai" ClientInstanceName="gridEstruturaPai" DataSourceID="odsGridEstruturas" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Theme="MetropolisBlue">
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <Settings ShowFilterRow="True" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">                            
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Titulo" VisibleIndex="1" Visible="true">                                                      
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="EstruturaPai.Titulo" Caption="Estrutura Pai" VisibleIndex="2">
                             <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Tipo" VisibleIndex="3">
                             <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Controller" VisibleIndex="4">
                             <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Url" VisibleIndex="5">
                             <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Styles>
                        <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                        </SelectedRow>
                    </Styles>
                </dx:ASPxGridView>
                <%--GRID Estrutura--%>

                <%--Botoes atualizar e Cancelar--%>
                <div class="divItemLinhaDireita">
                    <dx:ASPxButton ID="ASPxButton4" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {  
                                                                    gridEstruturaPai.GetSelectedFieldValues('Id;Titulo', OnGetSelectedFieldValuesEstruturaPai);
                                                                    popupEstrutura.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton5" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupEstrutura.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>

                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxPopupControl ID="popupPrincipal" ClientInstanceName="popupPrincipal" runat="server" PopupElementID="popupArea" CloseAction="CloseButton" ScrollBars="Vertical"
        AllowDragging="True" Modal="True" HeaderText="Estruturas" ShowOnPageLoad="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="505px" Height="500px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) { popupPrincipal.Hide(); }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <div style="display: table">

                    <%--Painel Direita--%>
                    <div style="float: right; width: 40%">

                        <div  style="margin-top: 0px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">
                            <label style="float: left; width: 100%; font-weight: bold; color: #666">
                                Estruturas
                            </label>
                            <label style="float: left; color: #666">
                                Dados comuns para cadastro da estrutura
                            </label>
                        </div>

                        <div  style="margin-top: 172px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">
                            <label style="float: left; width: 100%; font-weight: bold; color: #666">
                                Formulário
                            </label>
                            <label style="float: left; color: #666">
                                Quando a estrutura for do tipo formulário
                            </label>
                        </div>

                        <div  style="margin-top: 248px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">
                            <label style="float: left; width: 100%; font-weight: bold; color: #666">
                                Página
                            </label>
                            <label style="float: left; color: #666">
                                Quando a estrutura for do tipo página
                            </label>
                        </div>

                         <div  style="margin-top: 68px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">
                            <label style="float: left; width: 100%; font-weight: bold; color: #666">
                                Agenda
                            </label>
                            <label style="float: left; color: #666">
                               Quando a estrutura for do tipo página
                            </label>
                        </div>

                    </div>

                     <%--Painel Esquerda--%> 
                    <div style="float: left; width: 60%">

                            <%--estruturas--%>
                        <div  style="margin-top: 0px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">

                            <%--txt Tipo--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666">Tipo:</label>
                                <dx:ASPxComboBox ID="cbTipo" runat="server" Width="260px" ClientInstanceName="cbTipo">
                                    <Items>
                                        <dx:ListEditItem Text="Pasta" Value="0" />
                                        <dx:ListEditItem Text="Formulário" Value="1" />
                                        <dx:ListEditItem Text="Página" Value="2" />
                                        <dx:ListEditItem Text="Agenda" Value="3" />
                                        <dx:ListEditItem Text="OlapReport" Value="4" />
                                        <dx:ListEditItem Text="Report" Value="5" />
                                        <dx:ListEditItem Text="Link" Value="6" />
                                    </Items>
                                </dx:ASPxComboBox>
                            </div>

                            <%--combo Estrutura Pai--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666">Estrutura Pai:</label>
                                <dx:ASPxTextBox ID="txtEstruturaPai" ClientInstanceName="txtEstruturaPai" runat="server" Width="260px">
                                <ClientSideEvents GotFocus="function(s, e) {
                                                                                popupEstrutura.Show();
                                                                                }" />
                                </dx:ASPxTextBox>
                            </div>

                            <%--Titulo--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666">Título:</label>
                                <dx:ASPxTextBox ID="txtTitulo" ClientInstanceName="txtTitulo" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                            <%--combo Visualizar no menu--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666">Visualizar no Menu:</label>
                                <dx:ASPxComboBox ID="cbVisualizarMenu" runat="server" Width="260px" ClientInstanceName="cbVisualizarMenu">
                                    <Items>
                                        <dx:ListEditItem Text="Sim" Value="true" />
                                        <dx:ListEditItem Text="Não" Value="false" />
                                    </Items>
                                </dx:ASPxComboBox>
                            </div>

                        </div>

                            <%--Formularios--%>
                        <div  style="margin-top: 20px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">
                        
                            <%--txt Controlelr--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Controller</label>
                                <dx:ASPxTextBox ID="txtController" ClientInstanceName="txtController" runat="server" Width="260px" >
                                </dx:ASPxTextBox>
                            </div>

                            <%--txt Campo ligação pai--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Campo Ligação Pai</label>
                                <dx:ASPxTextBox ID="txtLigacaoPai" ClientInstanceName="txtLigacaoPai" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                            <%--txt Visão inicial--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Visão Inicial</label>
                                <dx:ASPxTextBox ID="txtVisaoInicial" ClientInstanceName="txtVisaoInicial" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                            <%--txt Comando Inicial Controller--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Comando Inicial Controller</label>
                                <dx:ASPxTextBox ID="txtComandoInicial" ClientInstanceName="txtComandoInicial" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                            <%--txt Comando Inicial Controller--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Parâmetro Inicial Controller</label>
                                <dx:ASPxTextBox ID="txtParamentoInicial" ClientInstanceName="txtParamentoInicial" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                            <%--check Seleção no grid--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Seleção no Grid</label>
                                 <dx:ASPxComboBox ID="cbSelecaoGrid" ClientInstanceName="cbSelecaoGrid" runat="server" Width="260px" >
                                    <Items>
                                       <dx:ListEditItem Text="N/A" Value="0"/>
                                        <dx:ListEditItem Text="Seleção Única" Value="1"/>
                                        <dx:ListEditItem Text="Multipla Seleção" Value="2"/>
                                    </Items>
                                </dx:ASPxComboBox>
              
                            </div>

                        </div>

                            <%--Paginas--%>
                        <div  style="margin-top: 20px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">
                    
                             <%--txt URL--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">URL</label>
                                <dx:ASPxTextBox ID="txtUrl" ClientInstanceName="txtUrl" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>                    
                        </div>

                               <%--Agenda--%>
                        <div  style="margin-top: 30px; border-width: thin; border-style: solid; border-color: transparent; border-top-color: #336699">
                    
                             <%--txt Chave Primaria--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Campo para Chave Primaria</label>
                                <dx:ASPxTextBox ID="txtChavePrimaria" ClientInstanceName="txtChavePrimaria" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                              <%--txt texto para agenda--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Campo texto para agenda</label>
                                <dx:ASPxTextBox ID="txtTexto" ClientInstanceName="txtTexto" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                              <%--txt data inicio--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Campo data início</label>
                                <dx:ASPxTextBox ID="txtDataInicio" ClientInstanceName="txtDataInicio" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>

                              <%--txt data fim--%>
                            <div  style="padding-top: 0px;">
                                <label style="float: left; color: #666"">Campo data fim</label>
                                <dx:ASPxTextBox ID="txtDataFim" ClientInstanceName="txtDataFim" runat="server" Width="260px">
                                </dx:ASPxTextBox>
                            </div>
                    
                        </div>

                    </div>

                    <br />
                    <%--Botoes atualizar e Cancelar--%>
                    <div class="divItemLinhaDireita" style="width: 100%">
                        <div class="divItemLinhaDireita">
                            <dx:ASPxButton ID="btnCancelar" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                <ClientSideEvents Click="function(s, e) {                                                                    
	                                                                popupPrincipal.Hide();
                                                                }" />
                            </dx:ASPxButton>
                        </div>
                        <div class="divItemLinhaDireita">
                            <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False" HorizontalAlign="Right">
                                <ClientSideEvents Click="function(s, e) {  
                                         myObj = {                                                    
                                                    Tipo: cbTipo.GetValue().toString(),
                                                    TipoSelecionado:cbTipo.GetSelectedIndex(),
                                                    EstruturaPaiId: hfEstrutura.Get('IdEstruturaPai'),
                                                    EstruturaPaiTitulo: hfEstrutura.Get('EstruturaPaiTitulo'),
                                                    Titulo: txtTitulo.GetValue().toString(),
                                                    VisualizarMenu: cbVisualizarMenu.GetValue().toString(),
                                                    VisualizarMenuSelecionado: cbVisualizarMenu.GetSelectedIndex(),
                                                    Controller: verificaNulo(txtController) ? txtController.GetValue().toString() : '',
                                                    CampoLigacaoPai: verificaNulo(txtLigacaoPai) ? txtLigacaoPai.GetValue().toString() : '',
                                                    VisaoInicial: verificaNulo(txtVisaoInicial) ? txtVisaoInicial.GetValue().toString() : '',
                                                    ComandoInicialController: verificaNulo(txtComandoInicial) ? txtComandoInicial.GetValue().toString() : '',
                                                    ParametroInicialController: verificaNulo(txtParamentoInicial) ? txtParamentoInicial.GetValue().toString() : '',
                                                    SelecaoGrid: verificaNulo(cbSelecaoGrid) ? cbSelecaoGrid.GetValue().toString() : '',
                                                    SelecaoGridSelecionado: cbSelecaoGrid.GetSelectedIndex(),
                                                    URL: verificaNulo(txtUrl) ? txtUrl.GetValue().toString() : '',
                                                    ChavePrimaria: verificaNulo(txtChavePrimaria) ? txtChavePrimaria.GetValue().toString() : '',
                                                    TextoAgenda: verificaNulo(txtTexto) ? txtTexto.GetValue().toString() : '',
                                                    DataInicio: verificaNulo(txtDataInicio) ? txtDataInicio.GetValue().toString() : '',
                                                    DataFim: verificaNulo(txtDataFim) ? txtDataFim.GetValue().toString() : '',
                                                }  
                                        CallbackInsert.PerformCallback(JSON.stringify(myObj));
                                        }" />
                            </dx:ASPxButton>
                        </div>
                    </div>
                    <%--Botoes atualizar e Cancelar--%>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
   
    <%--Datasources--%>
    <asp:ObjectDataSource ID="odsGridEstruturas" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Framework.BLL.SisEstruturaBLL" DataObjectTypeName="FEESC.Framework.CDL.SisEstruturaCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <DeleteParameters>
            <asp:Parameter Name="key" Type="Int32" />
        </DeleteParameters>
    </asp:ObjectDataSource>

     <dx:ASPxCallback ID="CallbackInsert" runat="server" ClientInstanceName="CallbackInsert" OnCallback="CallbackInsert_Callback">
          <ClientSideEvents CallbackComplete="function(s, e) {                                                        
                                                  gridEstruturas.Refresh();
                                                  popupPrincipal.Hide();
                                                }" />
    </dx:ASPxCallback>

     <dx:ASPxCallback ID="CallbackUpdate" runat="server" ClientInstanceName="CallbackUpdate" OnCallback="CallbackUpdate_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {                                                        
                                                    var obj = JSON.parse( e.result );
                                                    PreencheLimpaCampos(obj);
	                                                popupPrincipal.Show();
                                                }" />
                </dx:ASPxCallback>

      <dx:ASPxHiddenField ID="hfEstrutura" runat="server" ClientInstanceName="hfEstrutura">
    </dx:ASPxHiddenField>
</asp:Content>
