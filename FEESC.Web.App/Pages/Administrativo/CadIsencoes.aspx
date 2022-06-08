<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadIsencoes.aspx.cs" Inherits="Visa.Pages.Administrativo.CadIsencoes" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        function OnGetSelectedFieldValuesAlvara(valorSelecionado) {

            if (valorSelecionado.length == 0) return;

            txtAlvara.SetText(valorSelecionado[0][1] + "/" + valorSelecionado[0][2]);

            hfDados.Set("IdAlvara", valorSelecionado[0][0]);

            hfDados.Set("NumeroAlvara", valorSelecionado[0][1]);

            hfDados.Set("ExercicioAlvara", valorSelecionado[0][2]);

        }

        function OnGetSelectedFieldValuesLicencaTransporte(valorSelecionado) {

            if (valorSelecionado.length == 0) return;

            txtLicenca.SetText(valorSelecionado[0][1] + "/" + valorSelecionado[0][2]);

            hfDados.Set("IdLicenca", valorSelecionado[0][0]);

            hfDados.Set("NumeroLicenca", valorSelecionado[0][1]);

            hfDados.Set("ExercicioLicensa", valorSelecionado[0][2]);

        }

        function VincularValores(myObj) {

            CallbackVinculaDados.PerformCallback(JSON.stringify(myObj));

            popupIsencoes.Hide();
        }

    </script>



    <dx:ASPxGridView ID="gridIsencoes" ClientInstanceName="gridIsencoes" DataSourceID="odsGridIsencoes" runat="server" AutoGenerateColumns="False" KeyFieldName="Id" Width="100%" Theme="MetropolisBlue" EnableTheming="True">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Isenções" />
        <Columns>

            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="false" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowClearFilterButton="True">
                <HeaderTemplate>
                    <div class="divItemLinhaCentral">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                            <ClientSideEvents Click="function(s, e) {    
	                                                                        popupIsencoes.Show();
                                                                        }" />
                        </dx:ASPxButton>
                    </div>
                </HeaderTemplate>
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataDateColumn FieldName="DataParecer" VisibleIndex="1" Width="100px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataDateColumn>

            <dx:GridViewDataTextColumn FieldName="Obs" VisibleIndex="2">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Situacao" VisibleIndex="3" Width="60px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Alvara.NumeroAlvara" Caption="Num. Alvará" Width="100px" VisibleIndex="4">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="true" />
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Usuario.Nome" VisibleIndex="5">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

        </Columns>
    </dx:ASPxGridView>

    <%--popupAddLicencaTransporte--%>
    <dx:ASPxPopupControl ID="popupAddLicencaTransporte" ClientInstanceName="popupAddLicencaTransporte" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
        Modal="True" HeaderText="LicencaTransporte" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="800px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {	
	                                                popupAddLicencaTransporte.Hide();
                                                }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridLicencaTransporte" ClientInstanceName="gridLicencaTransporte" runat="server" KeyFieldName="Id" Width="100%" AutoGenerateColumns="False" DataSourceID="odsLicencaTransporte" EnableTheming="True" Theme="MetropolisBlue">
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <Columns>

                        <dx:GridViewDataTextColumn FieldName="Hash" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="RazaoSocial" ShowInCustomizationForm="True" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Observacao" ShowInCustomizationForm="True" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Ativo" ShowInCustomizationForm="True" Visible="False" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumeroLicenca" ShowInCustomizationForm="True" VisibleIndex="3" Width="100px">
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataCheckColumn FieldName="LicencaAtual" ShowInCustomizationForm="True" VisibleIndex="19" Width="100px">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataDateColumn FieldName="DataValidade" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn FieldName="DataPeticao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                        </dx:GridViewDataDateColumn>

                        <dx:GridViewDataTextColumn FieldName="Placa" ShowInCustomizationForm="True" Visible="False" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn FieldName="Modelo" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NomeProprietario" ShowInCustomizationForm="True" Visible="False" VisibleIndex="13">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Exercicio" ShowInCustomizationForm="True" VisibleIndex="4" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn FieldName="DataEmissao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="Renavam" ShowInCustomizationForm="True" VisibleIndex="15" Visible="False">
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn FieldName="NumeroLicencaAno" ShowInCustomizationForm="True" Visible="False" VisibleIndex="16" ReadOnly="True">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="EhCovs" ShowInCustomizationForm="True" Visible="False" VisibleIndex="17">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="18">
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
                                                                    gridLicencaTransporte.GetSelectedFieldValues('Id;NumeroLicenca;Exercicio',OnGetSelectedFieldValuesLicencaTransporte);
                                                                    popupAddLicencaTransporte.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton3" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupAddLicencaTransporte.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>
                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <%--popupAddLicencaTransporte--%>

    <%--popupAddAlvara--%>
    <dx:ASPxPopupControl ID="popupAddAlvara" ClientInstanceName="popupAddAlvara" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
        Modal="True" HeaderText="Alvara" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="800px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {	
	                                                           popupAddAlvara.Hide();
                                                            }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">

                 <dx:ASPxGridView ID="gridAlvara" KeyFieldName="Id" runat="server" ClientInstanceName="gridAlvara" Width="100%" AutoGenerateColumns="False" DataSourceID="odsAlvara" EnableTheming="True" Theme="MetropolisBlue">
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <Columns>
                        <dx:GridViewDataCheckColumn FieldName="AlvaraSanitarioAtual" ShowInCustomizationForm="True" Visible="False" VisibleIndex="3">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn FieldName="Ativo" ShowInCustomizationForm="True" Visible="False" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumeroAlvara" ShowInCustomizationForm="True" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn FieldName="DocumentacaoEntregue" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataCheckColumn FieldName="ProjetoAprovado" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataDateColumn FieldName="DataValidade" ShowInCustomizationForm="True" Visible="False" VisibleIndex="14">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="Exercicio" ShowInCustomizationForm="True" VisibleIndex="13">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn FieldName="DataEmissao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="15">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn FieldName="DataPeticao" ShowInCustomizationForm="True" Visible="False" VisibleIndex="16">
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="Obs" ShowInCustomizationForm="True" VisibleIndex="17">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Hash" ShowInCustomizationForm="True" Visible="False" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NroAlvaraAno" ReadOnly="True" ShowInCustomizationForm="True" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="RazaoSocial" ShowInCustomizationForm="True" VisibleIndex="19">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="IdBairro" ShowInCustomizationForm="True" Visible="False" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="IdLogradouro" ShowInCustomizationForm="True" Visible="False" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumeroParede" ShowInCustomizationForm="True" VisibleIndex="20">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="DescricaoLogradouro" ShowInCustomizationForm="True" Visible="False" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="EhCovs" ShowInCustomizationForm="True" Visible="False" VisibleIndex="8">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn FieldName="DocumentacaoPendente" ShowInCustomizationForm="True" Visible="False" VisibleIndex="21">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="0">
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
                                                                    gridAlvara.GetSelectedFieldValues('Id;NumeroAlvara;Exercicio',OnGetSelectedFieldValuesAlvara);
                                                                    popupAddAlvara.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton5" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupAddAlvara.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>

                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>


    </dx:ASPxPopupControl>
    <%--popupAddAlvara--%>

    <%--PopUp Isenções --%>
    <div>
        <dx:ASPxPopupControl ID="popupIsencoes" ClientInstanceName="popupIsencoes" runat="server"
            PopupElementID="popupArea" CloseAction="CloseButton"
            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Cadastro Isenções" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="700px" Theme="MetropolisBlue">
            <ClientSideEvents Init="function(s, e) {	
	                                                            popupIsencoes.Hide();
                                                            }" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <div>
                        <div class="divItemLinhaDireita" style="width: 150px; height: 150px; padding: 10px">
                        </div>

                        <%--######### DIV Combos Isenções #########--%>
                        <div class="divItemLinhaEsquerda" style="width: 400px; height: 80px">

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px">
                                <label style="float: left">Selecione uma Alvará:</label>

                                <div class="divItemLinhaDireita" >
                                    <dx:ASPxTextBox ID="txtAlvara" ClientInstanceName="txtAlvara" runat="server" ReadOnly="True">
                                        <ClientSideEvents GotFocus="function(s, e) {
	                                                                popupAddAlvara.Show();
                                                                }" />
                                    </dx:ASPxTextBox>
                                </div>

                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                                <label style="float: left">Selecione uma Licença:</label>

                                <div class="divItemLinhaDireita">
                                    <dx:ASPxTextBox ID="txtLicenca" ClientInstanceName="txtLicenca" runat="server" ReadOnly="True">
                                        <ClientSideEvents GotFocus="function(s, e) {
	                                                                popupAddLicencaTransporte.Show();
                                                                }" />
                                    </dx:ASPxTextBox>
                                </div>

                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">

                                <label style="float: left">Parecer </label>

                                <dx:ASPxComboBox ID="cbParecer" ClientInstanceName="cbParecer" runat="server">
                                    <Items>
                                        <dx:ListEditItem Text="Aguardando Parecer" Value="0" />
                                        <dx:ListEditItem Text="Deferido" Value="1" />
                                        <dx:ListEditItem Text="Indeferido" Value="2" />
                                    </Items>
                                </dx:ASPxComboBox>

                            </div>

                        </div>
                        <%--######### DIV Consultamedica #########--%>

                        <br />
                        <%--Botoes atualizar e Cancelar--%>

                        <div class="divItemLinhaDireita" style="width: 100%">
                            <div class="divItemLinhaDireita">
                                <dx:ASPxButton ID="btnCancelar" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                    <ClientSideEvents Click="function(s, e) {
	                                                                popupIsencoes.Hide();
                                                                }" />
                                </dx:ASPxButton>
                            </div>
                            <div class="divItemLinhaDireita">
                                <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False" HorizontalAlign="Right">
                                    <ClientSideEvents Click="function(s, e) {  
                                    var myObj = {
					                                IdAlvara : hfDados.Get('IdAlvara'),
                                                    IdLicenca : hfDados.Get('IdLicenca'),
                                                        
                                                    IdSituacao : cbParecer.GetValue()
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





    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsGridIsencoes" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsAlvaraLicencaIsencaoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvaraLicencaIsencaoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <DeleteParameters>
            <asp:Parameter Name="key" Type="Int32" />
        </DeleteParameters>
    </asp:ObjectDataSource>

    <dx:ASPxCallback ID="CallbackVinculaDados" runat="server" ClientInstanceName="CallbackVinculaDados" OnCallback="CallbackVinculaDados_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {
                                            gridIsencoes.Refresh();
                                                                                        }" />
    </dx:ASPxCallback>

    <%--<asp:ObjectDataSource ID="odsAutorizacaoVacinacao" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="ListaLicensas__Teste" TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.LicencaTransporteCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>--%>

    <asp:ObjectDataSource ID="odsLicencaTransporte" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="ListaLicensas" TypeName="FEESC.Model.BLL.Visa.LicencaTransporteBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.LicencaTransporteCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAlvara" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.AlvaraSanitarioCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <dx:ASPxHiddenField ID="hfDados" runat="server" ClientInstanceName="hfDados">
    </dx:ASPxHiddenField>

</asp:Content>
