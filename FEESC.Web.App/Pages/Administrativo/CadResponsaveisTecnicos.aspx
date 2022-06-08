<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadResponsaveisTecnicos.aspx.cs" Inherits="Visa.Pages.Administrativo.CadResponsaveisTecnicos" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        function OnGetSelectedFieldValuesConselho(valorSelecionado) {
            if (valorSelecionado.length == 0) return;

            txtConselho.SetText(valorSelecionado[0][1]);

            hfConsultas.Set("IdConselho", valorSelecionado[0][0]);

            hfConsultas.Set("Nome", valorSelecionado[0][1]);

        }

        function OnGetSelectedFieldValuesPessoa(valorSelecionado) {
            if (valorSelecionado.length == 0) return;

            txtCpf.SetText(valorSelecionado[0][1]);

            hfConsultas.Set("IdPessoa", valorSelecionado[0][0]);

            hfConsultas.Set("Cpf", valorSelecionado[0][1]);

        }

        function VincularValores(myObj) {

            CallbackConselho.PerformCallback(JSON.stringify(myObj));
            LimpaValores();
            popupResponsavelTecnico.Hide();
        }

        function LimpaValores() {
            txtCpf.SetText("");
            txtConselho.SetText("");
            txtNroConselho.SetText("");

            hfConsultas.Remove("IdConselho");
            hfConsultas.Remove("Nome");
            hfConsultas.Remove("IdPessoa");
            hfConsultas.Remove("Cpf");
        }

      
    </script>

    <%--popupAddPessoa--%>

    <dx:ASPxPopupControl ID="popupAddPessoa" ClientInstanceName="popupAddPessoa" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
        Modal="True" HeaderText="Selecionar Responsável" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {	
	                                                           popupAddPessoa.Hide();
                                                            }" />

        <ContentCollection>
            <dx:PopupControlContentControl runat="server">

                <dx:ASPxGridView ID="gridPessoaSiatu" runat="server" ClientInstanceName="gridPessoaSiatu" KeyFieldName="Cpf" Width="100%" AutoGenerateColumns="False" DataSourceID="odsPessoa" EnableTheming="True" Theme="MetropolisBlue">
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <SettingsSearchPanel Visible="True" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="false" VisibleIndex="0" Width="120px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Cpf" ShowInCustomizationForm="True" VisibleIndex="0" Width="120px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Styles>
                        <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                        </SelectedRow>
                    </Styles>
                </dx:ASPxGridView>

                <%--Botoes atualizar e Cancelar--%>

                <div class="divItemLinhaDireita">
                    <dx:ASPxButton ID="ASPxButton4" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {  
                                                                    gridPessoaSiatu.GetSelectedFieldValues('Id;Cpf', OnGetSelectedFieldValuesPessoa);
                                                                    popupAddPessoa.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton5" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupAddPessoa.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>

                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>

    </dx:ASPxPopupControl>

    <%--popupAddPessoa--%>


    <%--popupAddConselho--%>

    <dx:ASPxPopupControl ID="popupAddConselho" ClientInstanceName="popupAddConselho" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
        Modal="True" HeaderText="Selecionar Conselho" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {	
	                                                           popupAddConselho.Hide();
                                                            }" />

        <ContentCollection>
            <dx:PopupControlContentControl runat="server">

                <dx:ASPxGridView ID="gridConselho" runat="server" ClientInstanceName="gridConselho" Width="100%" KeyFieldName="Id" AutoGenerateColumns="False" DataSourceID="odsConselho" EnableTheming="True" Theme="MetropolisBlue">
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="1" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Nome" ShowInCustomizationForm="True" VisibleIndex="2">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Sigla" ShowInCustomizationForm="True" VisibleIndex="3">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Styles>
                        <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                        </SelectedRow>
                    </Styles>
                </dx:ASPxGridView>

                <%--Botoes atualizar e Cancelar--%>

                <div class="divItemLinhaDireita">
                    <dx:ASPxButton ID="ASPxButton2" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {  
                                                                    gridConselho.GetSelectedFieldValues('Id;Nome',OnGetSelectedFieldValuesConselho);
                                                                    popupAddConselho.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton3" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupAddConselho.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>

                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>


    </dx:ASPxPopupControl>

    <%--popupAddConselho--%>




    <%--PopUp Principal Adicionar Responsavel--%>
    <div>
        <dx:ASPxPopupControl ID="popupResponsavelTecnico" ClientInstanceName="popupResponsavelTecnico" runat="server"
            PopupElementID="popupArea" CloseAction="CloseButton"
            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Responsável Técnico" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="500px" Theme="MetropolisBlue" Height="260px">
            <ClientSideEvents Init="function(s, e) {	
	                                                            popupResponsavelTecnico.Hide();
                                                            }" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <div>
                        <div class="divItemLinhaDireita" style="width: 200px; height: 100px; padding: 10px">
                        </div>


                        <div class="divItemLinhaEsquerda" style="width: 200px; height: 80px">

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                                <label style="float: left">CPF:</label>
                                <dx:ASPxTextBox ID="txtCpf" ClientInstanceName="txtCpf" runat="server" Width="100px" ReadOnly="True">
                                    <ClientSideEvents GotFocus="function(s, e) {
	popupAddPessoa.Show();
}" />
                                </dx:ASPxTextBox>
                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                                <label style="float: left">Conselho:</label>
                                <dx:ASPxTextBox ID="txtConselho" ClientInstanceName="txtConselho" runat="server" Width="300px" ReadOnly="True">
                                    <ClientSideEvents GotFocus="function(s, e) {
	popupAddConselho.Show();
}" />
                                </dx:ASPxTextBox>
                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">

                                <label style="float: left">Número Conselho</label>

                                <dx:ASPxTextBox ID="txtNroConselho" ClientInstanceName="txtNroConselho" runat="server" Width="80px" ReadOnly="false">
                                </dx:ASPxTextBox>
                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">

                                <label style="float: left">Aprovado</label>

                                <dx:ASPxComboBox ID="cbAprovado" ClientInstanceName="cbAprovado" runat="server">
                                    <Items>
                                        <dx:ListEditItem Text="Sim" Value="True" />
                                        <dx:ListEditItem Text="Não" Value="False" />
                                    </Items>
                                </dx:ASPxComboBox>

                            </div>

                        </div>

                        <br />
                        <%--Botoes atualizar e Cancelar--%>
                        <div class="divItemLinhaDireita" style="width: 100%">
                            <div class="divItemLinhaDireita">
                                <dx:ASPxButton ID="btnCancelar" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                    <ClientSideEvents Click="function(s, e) {
	                                                                popupResponsavelTecnico.Hide();
                                                                }" />
                                </dx:ASPxButton>
                            </div>
                            <div class="divItemLinhaDireita">
                                <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False" HorizontalAlign="Right">
                                    <ClientSideEvents Click="function(s, e) {  
                                   
                                         var myObj = {
					                                    IdPessoa : hfConsultas.Get('IdPessoa'),
                                                        IdConselho :  hfConsultas.Get('IdConselho'),
					                                    NroConselho : txtNroConselho.GetValue(),
					                                    Aprovado : cbAprovado.GetValue()
                                    }
                                        
                                     VincularValores(myObj);
                                                                                    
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

    <%--PopUp Principal Adicionar Responsavel--%>

    

    <dx:ASPxGridView ID="gridResponsavelTecnico" ClientInstanceName="gridResponsavelTecnico" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsResponsavel" EnableTheming="True">
       <%-- <ClientSideEvents CustomButtonClick="function(s, e) {
	        if(e.buttonID == 'Editar'){
                                 //alert('Row index: ' + e.visibleIndex);
                                 EditarRT(e.visibleIndex);                                
                             }
        }" />--%>
               
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Responsáveis Técnicos" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowClearFilterButton="True">
               <%-- <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="Editar" Text="Editar">
                    </dx:GridViewCommandColumnCustomButton>
                </CustomButtons>--%>
                <HeaderTemplate>
                    <div class="divItemLinhaCentral">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                            <ClientSideEvents Click="function(s, e) {    
	                                                                        popupResponsavelTecnico.Show();
                                                                        }" />
                        </dx:ASPxButton>
                    </div>
                </HeaderTemplate>

            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" Visible="false" VisibleIndex="1" Width="50px">
                <EditFormSettings Visible="false" />
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="CPF" FieldName="Pessoa.CpfCnpj" Width="150px" VisibleIndex="2">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>

                <EditFormSettings Visible="true" />
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Nome" FieldName="Pessoa.Nome" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Conselho" FieldName="ConselhoTecnico.Nome" VisibleIndex="4">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Num. Conselho" FieldName="NroConselho" VisibleIndex="5">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Aprovado" VisibleIndex="6">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

        </Columns>
    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsResponsavel" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ResponsavelTecnicoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsConselho" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ConselhoTecnicoBLL"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsPessoa" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaNomeCpfPessoa" TypeName="FEESC.Model.BLL.Siatu.PessoaBLL" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <dx:ASPxHiddenField ID="hfConsultas" runat="server" ClientInstanceName="hfConsultas">
    </dx:ASPxHiddenField>

    <dx:ASPxCallback ID="CallbackConselho" runat="server" ClientInstanceName="CallbackConselho" OnCallback="CallbackConselho_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {
                                            gridResponsavelTecnico.Refresh();
                                                                                        }" />
    </dx:ASPxCallback>

    <%--<dx:ASPxCallback ID="CallBackEditar" runat="server" ClientInstanceName="CallBackEditar" OnCallback="CallBackEditar_Callback">
    </dx:ASPxCallback>--%>

</asp:Content>
