<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadDocumentosAto.aspx.cs" Inherits="Visa.Pages.Administrativo.CadDocumentosAto" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        // Objeto de validacao dos campos
        var validacao = {
            GrupoAto: false,
            RiscoEpidemiologico: false,
            Codigo: false,
            Descricao: false,
        }

        function OnGetSelectedFieldValuesAtos(valorSelecionado) { 
            if (valorSelecionado.length == 0) return;
                      
            txtAto.SetText(valorSelecionado[0][1]);

            hfAto.Set("Id", valorSelecionado[0][0]);
            hfAto.Set("Descricao", valorSelecionado[0][1]);
            
        }

        function VincularValores(idAto, idDocumentos) {
            CallbackDocumentosAtos.PerformCallback(idAto + '|' + idDocumentos);
            popupDocAtosVincular.Hide();
            gridDocumentosAto.Refresh();
        }

        function SubmitFormAto(valores) {
            //percorre objeto de validação dos campos e veirifica se estao validos
            for (var v in validacao) {
                if (!validacao[v]) {                    
                    return;
                }
            }
            CallBackInserirAto.PerformCallback(JSON.stringify(valores));
            popupNovoAto.Hide();
        }

        function SubmitFormDocumento(valores) {
            CallBackInserirDocumento.PerformCallback(JSON.stringify(valores));
            popupNovoDocumento.Hide();
        }

        //função para determinar valor do objeto de validação dos campos
        function OnValidadeFields(s, e) {
            switch (s.globalName) {

                case "cbGrupoAto":
                    validacao.GrupoAto = e.isValid;
                    break;
                case "cbRiscoEpidemiologico":
                    validacao.RiscoEpidemiologico = e.isValid;
                    break;
                case "cbAtividadeEconomicaCNAE":
                    validacao.AtividadeEconomicaCNAE = e.isValid;
                    break;
                case "txtCodigo":
                    validacao.Codigo = e.isValid;
                    break;
                case "txtDescricao":
                    validacao.Descricao = e.isValid;
                    break;
                case "cbExclusivo":
                    validacao.Exclusivo = e.isValid;
                    break;
                case "txtCodigoDesc":
                    validacao.CodigoDesc = e.isValid;
                    break;
                case "txtValorReal":
                    validacao.ValorReal = e.isValid;
                    break;
                case "txtValor":
                    validacao.Valor = e.isValid;
                    break;
                case "txtObservacao":
                    validacao.Observacao = e.isValid;
                    break;
                case "cbValidadeAlvaraInicial":
                    validacao.ValidadeAlvaraInicial = e.isValid;
                    break;
            }
        }

    </script>
    
    <dx:ASPxPopupControl ID="popupNovoAto" ClientInstanceName="popupNovoAto" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Atos" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue" >
        <ClientSideEvents Init="function(s, e) {	
	                                                            popupNovoAto.Hide();
                                                            }" />

        <ContentCollection>
            <dx:PopupControlContentControl runat="server">

                <%--GRID ATOS--%>
                  <dx:ASPxGridView ID="gridAtos" ClientInstanceName="gridAtos" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" DataSourceID="odsGridAtos" Theme="MetropolisBlue" OnRowInserting="ASPxGridView1_RowInserting" >
                     
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <Settings ShowFilterRow="True" />
                    <Columns>
                        <dx:GridViewCommandColumn ShowClearFilterButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="50px">
                        </dx:GridViewCommandColumn>

                        <dx:GridViewDataTextColumn FieldName="Descricao" VisibleIndex="6" Visible="true">
                              <EditFormSettings Visible="True" />
                            <PropertiesTextEdit>
                                <ValidationSettings  Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesTextEdit>
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataComboBoxColumn Caption="Grupo Atos" FieldName="GrupoAto.Descricao" Visible="false" VisibleIndex="2">
                            <EditFormSettings Visible="true" />
                            <PropertiesComboBox DataSourceID="odsGrupoAto" TextField="Descricao" ValueField="Id">
                                  <ValidationSettings Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>

                        <dx:GridViewDataComboBoxColumn Caption="Atividade Econômica CNAE" FieldName="Cnae.Descricao" ReadOnly="True" Visible="False" VisibleIndex="4">
                            <EditFormSettings Visible="True" />
                            <PropertiesComboBox DataSourceID="odsAtividadeEconomicaCnae" TextField="Descricao" ValueField="Codigo">
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>

                        <dx:GridViewDataComboBoxColumn Caption="Risco Epidemiologico" FieldName="RiscoEpidemiologico.Descricao" Visible="false" VisibleIndex="3">
                            <EditFormSettings Visible="True" />
                            <PropertiesComboBox DataSourceID="odsRiscosEpidemiologicos" TextField="Descricao" ValueField="Id">
                                  <ValidationSettings Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesComboBox>
                        </dx:GridViewDataComboBoxColumn>
                        
                        <dx:GridViewDataCheckColumn FieldName="AtoTransporte" Visible="False" VisibleIndex="12">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataCheckColumn>

                        <dx:GridViewDataCheckColumn FieldName="RequerTecnico" Visible="False" VisibleIndex="9">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataCheckColumn>

                        <dx:GridViewDataCheckColumn FieldName="RequerQtdade" Visible="False" VisibleIndex="10">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataCheckColumn>

                        <dx:GridViewDataCheckColumn FieldName="RequerAnalise" Visible="False" VisibleIndex="8">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataCheckColumn>

                        <dx:GridViewDataTextColumn FieldName="Codigo" Visible="False" VisibleIndex="5">
                            <EditFormSettings Visible="True" />
                            <PropertiesTextEdit>
                                <ValidationSettings  Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn FieldName="Valor" Visible="False" VisibleIndex="17">
                            <EditFormSettings Visible="True" />
                            <PropertiesTextEdit>
                                <ValidationSettings  Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesTextEdit>
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn FieldName="Observacao" Visible="False" VisibleIndex="18">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataCheckColumn FieldName="Ativo" Visible="False" VisibleIndex="16">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataCheckColumn>

                        <dx:GridViewDataCheckColumn FieldName="AtoPessoaFisica" Visible="False" VisibleIndex="11">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataCheckColumn>
                        
                        <dx:GridViewDataTextColumn FieldName="QuestaoQuantidade" Visible="False" VisibleIndex="21">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataCheckColumn FieldName="Exclusivo" Visible="False" VisibleIndex="13">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataCheckColumn>
                        
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                            <EditFormSettings Visible="false" />
                        </dx:GridViewDataTextColumn>
                        
                        <dx:GridViewDataDateColumn FieldName="ValidadeAlvaraInicial" Visible="False" VisibleIndex="19">
                            <EditFormSettings Visible="True" />
                        </dx:GridViewDataDateColumn>

                    </Columns>
                    <Styles>
                        <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                        </SelectedRow>
                    </Styles>
                </dx:ASPxGridView>
           
                <%--GRID ATOS--%>

                <%--Botoes atualizar e Cancelar--%>

                <div class="divItemLinhaDireita">
                    <dx:ASPxButton ID="ASPxButton4" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {  
                                                                    gridAtos.GetSelectedFieldValues('Id;Descricao',OnGetSelectedFieldValuesAtos);
                                                                    popupNovoAto.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton5" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupNovoAto.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>

                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>


        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxPopupControl ID="popupNovoDocumento" ClientInstanceName="popupNovoDocumento" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Novo Documento" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
        <ClientSideEvents Init="function(s, e) {	
	                                                            popupNovoDocumento.Hide();
                                                            }" />


        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxFormLayout ID="ASPxFormLayout2" runat="server">
                    <Items>

                        <dx:LayoutItem FieldName="Descricao">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer runat="server">
                                    <dx:ASPxTextBox ID="txtDescrDocumento" runat="server" ClientInstanceName="txtDescrDocumento" Width="170px">
                                        <ValidationSettings>
                                            <RequiredField ErrorText="Favor inserir uma Descricão." IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem FieldName="TipoDocumento">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer runat="server">
                                    <dx:ASPxComboBox ID="cbTipoDocumento" runat="server" ClientInstanceName="cbTipoDocumento" DataSourceID="odsTipoDocumento" TextField="TipoDocumento" Theme="MetropolisBlue" ValueField="Codigo">
                                        <ValidationSettings>
                                            <RequiredField ErrorText="Favor selecionar um tipo de Documento." IsRequired="True" />
                                        </ValidationSettings>
                                    </dx:ASPxComboBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem HorizontalAlign="Right" RequiredMarkDisplayMode="Hidden" ShowCaption="False" Width="100%">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer runat="server">

                                    <div style="height: 20px; width: 600px">
                                    </div>

                                    <div class="divItemLinhaDireita">
                                        <dx:ASPxButton ID="CancelarCadAto0" runat="server" EnableTheming="True" Text="Cancelar" Theme="MetropolisBlue" Width="50px" RenderMode="Link">
                                            <ClientSideEvents Click="function(s, e) { popupNovoDocumento.Hide(); ASPxFormLayout1.Refresh();}" />
                                        </dx:ASPxButton>
                                    </div>
                                    <div class="divItemLinhaDireita">
                                        <dx:ASPxButton ID="submitButton0" runat="server" EnableTheming="True" Text="Atualizar" Theme="MetropolisBlue" Width="50px" RenderMode="Link">
                                            <ClientSideEvents Click="function(s, e) {                                               
	                                                                              var myObj = { 
                                                                                         Descricao:txtDescrDocumento.GetValue().toString(),
                                                                                         TipoDocumento:cbTipoDocumento.GetValue().toString(),
                                                                                        }
                                                                                             SubmitFormDocumento(myObj);
                                                                            }" />
                                        </dx:ASPxButton>
                                    </div>
                                    
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:ASPxFormLayout>
            </dx:PopupControlContentControl>
        </ContentCollection>

    </dx:ASPxPopupControl>

    <dx:ASPxGridView ID="gridDocumentosAto" ClientInstanceName="gridDocumentosAto" runat="server" KeyFieldName="Id" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" EnableTheming="True" DataSourceID="odsDocumentosAto">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Documentos dos Atos" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowClearFilterButton="True">
                <HeaderTemplate>
                    <div class="divItemLinhaCentral">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                            <ClientSideEvents Click="function(s, e) {    
	                                                                        popupDocAtosVincular.Show();
                                                                        }" />
                        </dx:ASPxButton>
                    </div>
                </HeaderTemplate>
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Visible="false">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Decrição Ato" FieldName="Ato.Descricao" VisibleIndex="2" Width="30%">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Documento" FieldName="Documento.Descricao" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
        </Columns>
    </dx:ASPxGridView>

    <div>
        <dx:ASPxPopupControl ID="popupDocAtosVincular" ClientInstanceName="popupDocAtosVincular" runat="server"
            PopupElementID="popupArea" CloseAction="CloseButton"
            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Cadastro Documentos dos Atos" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="700px" Theme="MetropolisBlue">
            <ClientSideEvents Init="function(s, e) {	
	                                                            popupDocAtosVincular.Hide();
                                                            }" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <div>
                        <div class="divItemLinhaDireita" style="width: 150px; height: 80px; padding: 10px">
                            <div class="divItemLinhaDireita" style="width: 150px; padding-top: 5px; float: right">
                                <dx:ASPxButton ID="ASPxButton2" runat="server" Text="Atos" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="function(s, e) {	
	                                                            popupNovoAto.Show();
                                                            }" />
                                </dx:ASPxButton>
                            </div>
                            <div class="divItemLinhaDireita" style="width: 150px; padding-top: 13px; float: right">
                                <dx:ASPxButton ID="ASPxButton3" runat="server" Text="Novo Documento" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="function(s, e) {	
	                                                            popupNovoDocumento.Show();
                                                            }" />
                                </dx:ASPxButton>
                            </div>
                        </div>

                        <%--######### DIV Combos Atod Documentos #########--%>                        
                        <div class="divItemLinhaEsquerda" style="width: 298px; height: 80px">
                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                                <label style="float: left">Atos</label>
                                <dx:ASPxTextBox ID="txtAto" ClientInstanceName="txtAto" runat="server" Width="290px" ReadOnly="True">
                                </dx:ASPxTextBox>
                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                                <label style="float: left">Documentos</label>
                                <dx:ASPxComboBox ID="cbDocumentos" ClientInstanceName="cbDocumentos" Visible="true" runat="server" ValueType="System.Int32" DataSourceID="odsDocumentos" TextField="Descricao" ValueField="Id" EnableTheming="True" Theme="MetropolisBlue" Width="290px">
                                    <ValidationSettings>
                                        <RequiredField IsRequired="true" ErrorText="Favor selecionar um Documento." />
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                            </div>
                        </div>
                        <%--######### DIV Combos Atod Documentos #########--%>

                        <br />
                        <%--Botoes atualizar e Cancelar--%>

                        <div class="divItemLinhaDireita" style="width: 100%">
                            <div class="divItemLinhaDireita">
                                <dx:ASPxButton ID="btnCancelar" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                    <ClientSideEvents Click="function(s, e) {
	                                                                popupDocAtosVincular.Hide();
                                                                }" />
                                </dx:ASPxButton>
                            </div>
                            <div class="divItemLinhaDireita">
                                <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False" HorizontalAlign="Right">
                                    <ClientSideEvents Click="function(s, e) {  

                                    var ato = hfAto.Get('Id');
                                     var doc = cbDocumentos.GetValue().toString();
                                     VincularValores(ato, doc);
                                                                                    
                                                                                 }" />
                                </dx:ASPxButton>
                            </div>
                        </div>

                        <%--Botoes atualizar e Cancelar--%>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
    </div>


    <%--DATASOURCES--%>

    <asp:ObjectDataSource ID="odsGrupoAto" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.GrupoAtoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.GrupoAtoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsRiscosEpidemiologicos" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsRiscoEpidemiologicoBLL"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsTipoDocumento" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ViTipoDocumentoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ViTipoDocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAtividadeEconomicaCnae" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.AtividadeEconomicaCNAEBLL"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAtoFormulario" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsDocumentosAto" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsDocumentoAtoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.VsDocumentoAtoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter Name="ASort" Type="String" DefaultValue="Descricao" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsGridAtos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.AtoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.AtoBLL" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsDocumentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter Name="ASort" Type="String" DefaultValue="Descricao" />
        </SelectParameters>
    </asp:ObjectDataSource>
    
    <%--CALLBACKS--%>

    <dx:ASPxCallback ID="CallbackDocumentosAtos" runat="server" ClientInstanceName="CallbackDocumentosAtos"
        OnCallback="ASPxCallbackAtos_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {
                                            gridDocumentosAto.Refresh();
                                                                                        }" />
    </dx:ASPxCallback>

    <dx:ASPxCallback ID="CallBackInserirAto" runat="server" ClientInstanceName="CallBackInserirAto" OnCallback="CallBackInserirAto_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {
                                            gridDocumentosAto.Refresh();
                                                                                        }" />
    </dx:ASPxCallback>


    <dx:ASPxCallback ID="CallBackAto" runat="server" ClientInstanceName="CallBackAto" OnCallback="CallBackAto_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {
                                            gridAtos.Refresh();
                                                                                        }" />
    </dx:ASPxCallback>

    <dx:ASPxCallback ID="CallBackInserirDocumento" runat="server" ClientInstanceName="CallBackInserirDocumento" OnCallback="CallBackInserirDocumento_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {
                                            gridDocumentosAto.Refresh();
                                                                                        }" />
    </dx:ASPxCallback>

     <dx:ASPxHiddenField ID="hfAto" runat="server" ClientInstanceName="hfAto">
    </dx:ASPxHiddenField>

</asp:Content>
