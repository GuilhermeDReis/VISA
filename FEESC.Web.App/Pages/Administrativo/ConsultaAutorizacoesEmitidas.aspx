<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConsultaAutorizacoesEmitidas.aspx.cs" Inherits="Visa.Pages.Administrativo.ConsultaAutorizacoesEmitidas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        function OnGetSelectedFieldValuesRequerentes(valorSelecionado) {
            if (valorSelecionado.length == 0) return;

            txtRequerente.SetText(valorSelecionado[0][1]);
            hfDados.Set("IdRequerente", valorSelecionado[0][0]);
            hfDados.Set("Descricao", valorSelecionado[0][1]);
        }

        function OnGetSelectedFieldValuesProcessos(valorSelecionado) {
            if (valorSelecionado.length == 0) return;

            txtProcesso.SetText(valorSelecionado[0][0] + "/" + valorSelecionado[0][1]);
            hfDados.Set("Numero", valorSelecionado[0][0]);
            hfDados.Set("Exercicio", valorSelecionado[0][1]);
            hfDados.Set("IdProcesso", valorSelecionado[0][2]);
        }

        function VincularValores(obj) {
            CallbackUpdate.PerformCallback(JSON.stringify(obj));
            popupAutorizacao.Hide();
            gridPessoaFisicaJuridicaContribuintes.Refresh();
        }

    </script>

     

    <dx:ASPxPopupControl ID="popupRequerente" ClientInstanceName="popupRequerente" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" Modal="True" HeaderText="Requerentes" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {            	
	                                                            popupRequerente.Hide();
                                                            }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <%--GRID REQUERENTES--%>
               <dx:ASPxGridView ID="gridRequerentes" ClientInstanceName="gridRequerentes" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" DataSourceID="odsPessoa" Theme="MetropolisBlue">
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <Settings ShowFilterRow="True" />
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Nome" VisibleIndex="6" Visible="true">
                            <EditFormSettings Visible="True" />
                            <PropertiesTextEdit>
                                <ValidationSettings Display="Dynamic">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </PropertiesTextEdit>
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1">
                            <EditFormSettings Visible="false" />
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Styles>
                        <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                        </SelectedRow>
                    </Styles>
                </dx:ASPxGridView>
                <%--GRID REQUERENTES--%>

                <%--Botoes atualizar e Cancelar--%>
                <div class="divItemLinhaDireita">
                    <dx:ASPxButton ID="ASPxButton4" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {  
                                                                    gridRequerentes.GetSelectedFieldValues('Id;Nome',OnGetSelectedFieldValuesRequerentes);
                                                                    popupRequerente.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton5" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupRequerente.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>

                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <dx:ASPxPopupControl ID="popupProcessos" ClientInstanceName="popupProcessos" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Processos" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
        <ClientSideEvents Init="function(s, e) {	 popupProcessos.Hide();
                                                            }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <%--GRID PROCESSOS--%>
                <dx:ASPxGridView ID="gridProcessos" KeyFieldName="Id" ClientInstanceName="gridProcessos" runat="server" AutoGenerateColumns="False" DataSourceID="odsProcesso" Theme="MetropolisBlue">
                    <Settings ShowFilterRow="True" />
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Numero" VisibleIndex="1">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Exercicio" VisibleIndex="68">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="76">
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
                <%--GRID PROCESSOS--%>
                <%--Botoes atualizar e Cancelar--%>
                <div class="divItemLinhaDireita">
                    <dx:ASPxButton ID="ASPxButton6" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {  
                                                                    gridProcessos.GetSelectedFieldValues('Numero;Exercicio;Id',OnGetSelectedFieldValuesProcessos);
                                                                    popupProcessos.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton7" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupProcessos.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>
                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <%--GRID PRINCIPAL--%>
    <dx:ASPxGridView ID="gridAutorizacaoVacinacao" KeyFieldName="Id" ClientInstanceName="gridAutorizacaoVacinacao" runat="server" AutoGenerateColumns="False"
        Width="100%" Theme="MetropolisBlue" EnableTheming="True" DataSourceID="odsgridAutorizacaoVacinacao" OnCustomUnboundColumnData="gridAutorizacaoVacinacao_CustomUnboundColumnData" OnRowInserting="gridAutorizacaoVacinacao_RowInserting">
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Consultas Autorizações Emitidas" />
        <Columns>
            <dx:GridViewCommandColumn ShowNewButtonInHeader="True" VisibleIndex="0">
                <HeaderTemplate>
                    <div class="divItemLinhaCentral">
                        <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                            <ClientSideEvents Click="function(s, e) {    
                                                                            popupAutorizacao.Show();
	                                                                       
                                                                        }" />
                        </dx:ASPxButton>
                    </div>
                </HeaderTemplate>
            </dx:GridViewCommandColumn>

            <dx:GridViewDataComboBoxColumn Caption="Requerente" FieldName="Pessoa.Nome" VisibleIndex="7" Width="250px" Visible="true">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="true" />
                <PropertiesComboBox DataSourceID="odsPessoa" TextField="Nome" ValueField="Id" ValueType="System.Int32">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataCheckColumn Caption="Requerente outra cidade" FieldName="RequerenteOutraCidade" VisibleIndex="1">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataCheckColumn>

            <dx:GridViewDataComboBoxColumn Caption="Processo ERP" FieldName="Processo" VisibleIndex="2" Width="250px" Visible="true">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="false" />
                <PropertiesComboBox DataSourceID="odsProcesso" TextField="Numero" ValueField="Processo.id_processo" ValueType="System.String">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataTextColumn Caption="Local Vacinação" FieldName="Endereco" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataDateColumn Caption="Data Emissão" FieldName="DataEmissao" VisibleIndex="4">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataDateColumn>

            <dx:GridViewDataComboBoxColumn Caption="Usuário" FieldName="UsuarioAutorizacao.Nome" VisibleIndex="8" Width="250px" Visible="true">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="true" />
                <PropertiesComboBox DataSourceID="odsUsuario" TextField="Nome" ValueField="Id" ValueType="System.Int32">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataTextColumn FieldName="RelacaoFuncionarios" VisibleIndex="9" Visible="false">
                <EditFormSettings Visible="true" />
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="RelacaoResponsaveisAlvara" VisibleIndex="10" Visible="false">
                <EditFormSettings Visible="true" />
            </dx:GridViewDataTextColumn>

        </Columns>
    </dx:ASPxGridView>
    <%--GRID PRINCIPAL--%>

    <dx:ASPxPopupControl ID="popupAutorizacao" ClientInstanceName="popupAutorizacao" runat="server" PopupElementID="popupArea" CloseAction="CloseButton"
        AllowDragging="True" Modal="True" HeaderText="Autorização Vacinação" ShowOnPageLoad="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="500px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) { popupAutorizacao.Hide();
                                                            }" />

        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <div>
                    <div class="divItemLinhaDireita" style="width: 150px; height: 80px; padding: 10px">
                        <div class="divItemLinhaDireita" style="width: 150px; padding-top: 5px; float: right">
                            <dx:ASPxButton ID="ASPxButton2" runat="server" Text="Add Requerente" AutoPostBack="false" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {	                                        
	                                                            popupRequerente.Show();
                                                            }" />
                            </dx:ASPxButton>
                        </div>
                        <div class="divItemLinhaDireita" style="width: 150px; margin-top: 50px; float: right">
                            <dx:ASPxButton ID="ASPxButton3" runat="server" AutoPostBack="false" Text="Add Processo" Theme="MetropolisBlue">
                                <ClientSideEvents Click="function(s, e) {	
	                                                            popupProcessos.Show();
                                                            }" />
                            </dx:ASPxButton>
                        </div>
                    </div>
                    <%--######### DIV itens para insert #########--%>
                    <div class="divItemLinhaEsquerda" style="width: 298px; height: 300px">


                        <%--txt Requerente--%>
                        <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            <label style="float: left">Requerente</label>
                            <dx:ASPxTextBox ID="txtRequerente" ClientInstanceName="txtRequerente" runat="server" Width="290px" ReadOnly="True">
                            </dx:ASPxTextBox>
                        </div>

                        <%--combo requerente de outra cidade--%>
                        <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            <label style="float: left">Requerente é de outra cidade</label>
                            <dx:ASPxComboBox ID="cbOutraCidade" runat="server" ClientInstanceName="cbOutraCidade">
                                <Items>
                                    <dx:ListEditItem Text="Sim" Value="true" />
                                    <dx:ListEditItem Text="Não" Value="false" />
                                </Items>
                            </dx:ASPxComboBox>
                        </div>

                        <%--txt Processo--%>
                        <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            <label style="float: left">Processo</label>
                            <dx:ASPxTextBox ID="txtProcesso" ClientInstanceName="txtProcesso" runat="server" Width="290px" ReadOnly="True">
                            </dx:ASPxTextBox>
                        </div>

                        <%--txt Local da Vacinação--%>
                        <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            <label style="float: left">Local da Vacinação</label>
                            <dx:ASPxTextBox ID="txtLocal" ClientInstanceName="txtLocal" runat="server" Width="290px">
                            </dx:ASPxTextBox>
                        </div>

                        <%--txt Relação de Funcionarios--%>
                        <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            <label style="float: left">Relação de funcionarios</label>
                            <dx:ASPxTextBox ID="relFuncionarios" ClientInstanceName="relFuncionarios" runat="server" Width="290px">
                            </dx:ASPxTextBox>
                        </div>

                        <%--txt Relação de Responsaveis tecnicos--%>
                        <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            <label style="float: left">Relação de responsáveis técnicos</label>
                            <dx:ASPxTextBox ID="relResponsaveis" ClientInstanceName="relResponsaveis" runat="server" Width="290px">
                            </dx:ASPxTextBox>
                        </div>

                        <%--data de emissao--%>
                        <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                            <label style="float: left">Data de Emissão</label>
                            <dx:ASPxDateEdit ID="txtDataEmissao" ClientInstanceName="txtDataEmissao" runat="server" DisplayFormatString="yyyy-MM-dd"></dx:ASPxDateEdit>
                        </div>

                    </div>
                    <%--######### DIV itens para insert #########--%>

                    <br />
                    <%--Botoes atualizar e Cancelar--%>

                    <div class="divItemLinhaDireita" style="width: 100%">
                        <div class="divItemLinhaDireita">
                            <dx:ASPxButton ID="btnCancelar" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                <ClientSideEvents Click="function(s, e) {
	                                                                popupAutorizacao.Hide();
                                                                }" />
                            </dx:ASPxButton>
                        </div>
                        <div class="divItemLinhaDireita">
                            <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False" HorizontalAlign="Right">
                                <ClientSideEvents Click="function(s, e) {  
                                        var myObj = {      
                                                        DataEmissao : txtDataEmissao.GetValue().toString(),    
                                                        Endereco : txtLocal.GetValue().toString(),                                       
                                                        IdRequerente : hfDados.Get('IdRequerente'),
                                                        OutraCidade: cbOutraCidade.GetValue().toString(),                                                       
                                                        IdProcesso : hfDados.Get('IdProcesso'),
                                                        RelacaoFuncionarios : relFuncionarios.GetValue().toString(),  
                                                        RelacaoResponsaveis : relResponsaveis.GetValue().toString()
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

    <%--DATASOURCES--%>

    <asp:ObjectDataSource ID="odsgridAutorizacaoVacinacao" runat="server" OldValuesParameterFormatString="original_{0}"
        SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsAutorizacaoVacinacaoBLL"
        DataObjectTypeName="FEESC.Model.CDL.Visa.VsAutorizacaoVacinacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <DeleteParameters>
            <asp:Parameter Name="key" Type="Int32" />
        </DeleteParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsUsuario" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Framework.BLL.SisUsuarioBLL">
        <SelectParameters>
            <asp:Parameter DefaultValue="Nome" Name="ASort" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsPessoa" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="SelectByCPFIsNotNull" TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ViPessoaPfPjSiatuCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsProcesso" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaProcessos" TypeName="FEESC.Model.BLL.Siatu.ProcessoBLL" DataObjectTypeName="FEESC.Model.CDL.Siatu.ProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>


    <dx:ASPxCallback ID="CallbackUpdate" runat="server" ClientInstanceName="CallbackUpdate" OnCallback="CallbackUpdate_Callback">
    </dx:ASPxCallback>

    <dx:ASPxHiddenField ID="hfDados" runat="server" ClientInstanceName="hfDados">
    </dx:ASPxHiddenField>

</asp:Content>
