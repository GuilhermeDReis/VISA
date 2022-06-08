<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadPalestras.aspx.cs" Inherits="Visa.Pages.Administrativo.CadPalestras" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        function OnGetSelectedFieldValuesAtos(valorSelecionado) {

            if (valorSelecionado.length == 0) return;

            txtAgenda.SetText(valorSelecionado[0][1]);

            txtHoraConsulta.SetText(valorSelecionado[0][2]);

            hfConsulta.Set("Id", valorSelecionado[0][0]);

            hfConsulta.Set("Nome", valorSelecionado[0][1]);

            hfConsulta.Set("HoraInicio", valorSelecionado[0][2]);

        }

        function VincularValores(myObj) {
            CallbackAgendaMedica.PerformCallback(JSON.stringify(myObj));

            popupNovaConsultaMedica.Hide();
        }

    </script>

    <%--popupAddConsulta--%>

    <dx:ASPxPopupControl ID="popupAddConsulta" ClientInstanceName="popupAddConsulta" runat="server"
        PopupElementID="popupArea" CloseAction="CloseButton" AllowDragging="True" ShowOnPageLoad="True"
        Modal="True" HeaderText="Agenda de Consultas Médicas" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {	
	                                                           popupAddConsulta.Hide();
                                                            }" />
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridAgendaConsultasMedicas" runat="server" ClientInstanceName="gridAgendaConsultasMedicas" Width="100%" KeyFieldName="Id" AutoGenerateColumns="False" DataSourceID="odsAgendaMed" EnableTheming="True" Theme="MetropolisBlue">
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" />
                    <Columns>
                        <dx:GridViewDataDateColumn FieldName="DataAgenda" ShowInCustomizationForm="True" VisibleIndex="0">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn FieldName="HoraInicio" ShowInCustomizationForm="True" VisibleIndex="1">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                            <PropertiesDateEdit DisplayFormatString="HH:mm"></PropertiesDateEdit>

                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn FieldName="NumAtendimentos" ShowInCustomizationForm="True" VisibleIndex="2">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" VisibleIndex="3">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="MedicoCarteiraSaude.PfSiatu.Nome" ShowInCustomizationForm="True" VisibleIndex="4">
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
                                                                    gridAgendaConsultasMedicas.GetSelectedFieldValues('Id;MedicoCarteiraSaude.PfSiatu.Nome;DataAgenda',OnGetSelectedFieldValuesAtos);
                                                                    popupAddConsulta.Hide();                
                                                                    }" />
                    </dx:ASPxButton>
                    <dx:ASPxButton ID="ASPxButton5" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                        <ClientSideEvents Click="function(s, e) {
	                                                                popupAddConsulta.Hide();
                                                                }" />
                    </dx:ASPxButton>
                </div>

                <%--Botoes atualizar e Cancelar--%>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>

    <%--popupAddConsulta--%>

    <%--PopUp Vincular Agenda--%>
    <div>
        <dx:ASPxPopupControl ID="popupNovaConsultaMedica" ClientInstanceName="popupNovaConsultaMedica" runat="server"
            PopupElementID="popupArea" CloseAction="CloseButton"
            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Agenda Médica de Colaboradores" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="700px" Theme="MetropolisBlue">
            <ClientSideEvents Init="function(s, e) {	
	                                                            popupNovaConsultaMedica.Hide();
                                                            }" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">
                    <div>
                        <div class="divItemLinhaDireita" style="width: 150px; height: 80px; padding: 10px">
                            <%-- <div class="divItemLinhaDireita" style="width: 150px; padding-top: 5px; float: right">
                               
                            </div>--%>
                        </div>

                        <%--######### DIV Combos ConsultaMedica #########--%>
                        <div class="divItemLinhaEsquerda" style="width: 320px; height: 80px">

                            <div class="divItemLinhaDireita" style="padding-top: 0px;">
                                <label style="float: left">Data da Consulta:</label>
                                <dx:ASPxTextBox ID="ASPxTextBox1" ClientInstanceName="txtHoraConsulta" runat="server" Width="80px" ReadOnly="True">
                                    <ClientSideEvents GotFocus="function(s, e) {
	popupAddConsulta.Show();
}" />
                                </dx:ASPxTextBox>
                            </div>


                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                                <label style="float: left">Selecione uma Consulta:</label>
                                <dx:ASPxTextBox ID="txtAgenda" ClientInstanceName="txtAgenda" runat="server" Width="200px" ReadOnly="True">
                                    <ClientSideEvents GotFocus="function(s, e) {
	popupAddConsulta.Show();
}" />
                                </dx:ASPxTextBox>
                            </div>

                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">

                                <label style="float: left">Compareceu</label>
                                <dx:ASPxComboBox ID="cbCompareceu" ClientInstanceName="cbCompareceu" runat="server">
                                    <Items>
                                        <dx:ListEditItem Text="Sim" Value="1" />
                                        <dx:ListEditItem Text="Não" Value="0" />
                                    </Items>
                                </dx:ASPxComboBox>
                            </div>
                            <div class="divItemLinhaEsquerda" style="padding-top: 0px;">
                                <label style="float: left">Deferido</label>
                                <dx:ASPxComboBox ID="cbDeferido" ClientInstanceName="cbDeferido" runat="server">
                                    <Items>
                                        <dx:ListEditItem Text="Sim" Value="1" />
                                        <dx:ListEditItem Text="Não" Value="0" />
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
	                                                                popupNovaConsultaMedica.Hide();
                                                                }" />
                                </dx:ASPxButton>
                            </div>
                            <div class="divItemLinhaDireita">
                                <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False" HorizontalAlign="Right">
                                    <ClientSideEvents Click="function(s, e) {  
                                    var myObj = {
					                                    IdAgendaMedCart : hfConsulta.Get('Id'),
                                                        Compareceu : cbCompareceu.GetValue(),
					                                    Deferido : cbDeferido.GetValue()
                                    }
                                     VincularValores(myObj); }" />
                                </dx:ASPxButton>
                            </div>
                        </div>

                        <%--Botoes atualizar e Cancelar--%>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
    </div>

    <dx:ASPxGridView ID="gridPalestras" ClientInstanceName="gridPalestras" runat="server" AutoGenerateColumns="False" Width="100%" KeyFieldName="Id" Theme="MetropolisBlue" DataSourceID="odsGridPalestras" OnRowInserting="gridPalestras_RowInserting" OnRowUpdating="gridPalestras_RowUpdating">
        <ClientSideEvents DetailRowExpanding="function(s, e) {            
	hfLinhaExpandida.Set('indexGridPalestras', e.visibleIndex);
}" />
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        <Templates>
            <DetailRow>
                <br />

                <!-- #### gridAgendaPalestras -->
                <dx:ASPxGridView ID="gridAgendaPalestras" KeyFieldName="Id" ClientInstanceName="gridAgendaPalestras" runat="server" AutoGenerateColumns="False" DataSourceID="odsAgendaPalestras" Width="100%" EnableTheming="True" Theme="MetropolisBlue" OnRowInserting="gridAgendaPalestras_RowInserting" EnableRowsCache="False" OnRowUpdating="gridAgendaPalestras_RowUpdating">
                    <ClientSideEvents
                        DetailRowExpanding="function(s, e) {    
     hfLinhaExpandida.Set('indexGridAgendaPalestras', e.visibleIndex);
                          
}" />
                    <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                    <Templates>
                        <DetailRow>
                            <br />

                            <!-- #### gridColaboradorPalestras -->

                            <dx:ASPxGridView ID="gridColaboradorPalestras" KeyFieldName="Id" ClientInstanceName="gridColaboradorPalestras" runat="server" AutoGenerateColumns="False" DataSourceID="odsColaboradorPalestra" Width="100%" EnableTheming="True" Theme="MetropolisBlue" OnCustomUnboundColumnData="gridColaboradorPalestras_CustomUnboundColumnData" OnRowInserting="gridColaboradorPalestras_RowInserting" >
                                <ClientSideEvents
                                    DetailRowExpanding="function(s, e) {    
     hfLinhaExpandida.Set('indexGridColaboradorPalestras', e.visibleIndex);                          
}" />

                                <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
                                <Templates>
                                    <DetailRow>
                                        <br />

                                        <!-- gridAgendaMedicaColaboradores -->

                                        <dx:ASPxGridView ID="gridAgendaMedicaColaboradores" ClientInstanceName="gridAgendaMedicaColaboradores" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsAgendaMedicaColaborador" EnableTheming="True" OnCustomUnboundColumnData="gridAgendaMedicaColaboradores_CustomUnboundColumnData" OnRowInserting="gridAgendaMedicaColaboradores_RowInserting" >
                                            <SettingsEditing Mode="PopupEditForm">
                                            </SettingsEditing>
                                            <Settings ShowTitlePanel="True" />
                                            <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                                            <SettingsPopup>
                                                <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                            </SettingsPopup>
                                            <SettingsText Title="Agenda Médica de Colaboradores" />
                                            <Columns>
                                                <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="false" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                                                    <HeaderTemplate>
                                                        <div class="divItemLinhaCentral">
                                                            <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                                                                <ClientSideEvents Click="function(s, e) {    
	                                                                        popupNovaConsultaMedica.Show();
                                                                        }" />
                                                            </dx:ASPxButton>
                                                        </div>
                                                    </HeaderTemplate>

                                                </dx:GridViewCommandColumn>

                                                <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" VisibleIndex="1" Width="50px" Visible="false">
                                                    <EditFormSettings Visible="false" />
                                                </dx:GridViewDataTextColumn>

                                                <dx:GridViewDataDateColumn Caption="Data Consulta" FieldName="AgMedCartSaude.DataAgenda" VisibleIndex="3">
                                                    <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy" EnableFocusedStyle="False">
                                                    </PropertiesDateEdit>
                                                    <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                                                    <CellStyle ForeColor="#555555">
                                                    </CellStyle>
                                                </dx:GridViewDataDateColumn>

                                                <dx:GridViewDataDateColumn Caption="Hora Consulta" FieldName="AgMedCartSaude.HoraInicio" VisibleIndex="4">
                                                    <PropertiesDateEdit DisplayFormatString="HH:mm"></PropertiesDateEdit>
                                                    <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                                                    <CellStyle ForeColor="#555555">
                                                    </CellStyle>
                                                </dx:GridViewDataDateColumn>

                                                <dx:GridViewDataTextColumn FieldName="AgMedCartSaude.MedicoCarteiraSaude.PfSiatu.Nome" Caption="Médico" VisibleIndex="5">
                                                    <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                                                    <CellStyle ForeColor="#555555">
                                                    </CellStyle>
                                                </dx:GridViewDataTextColumn>

                                                <dx:GridViewDataCheckColumn Caption="Compareceu" FieldName="Compareceu" VisibleIndex="7">
                                                    <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                                                    <CellStyle ForeColor="#555555">
                                                    </CellStyle>
                                                </dx:GridViewDataCheckColumn>
                                                
                                            </Columns>
                                        </dx:ASPxGridView>

                                        <!-- gridAgendaMedicaColaboradores -->
                                        <br />

                                    </DetailRow>
                                </Templates>

                                <SettingsPager PageSize="5">
                                </SettingsPager>
                                <SettingsEditing Mode="PopupEditForm">
                                </SettingsEditing>
                                <Settings ShowTitlePanel="True" />
                                <SettingsBehavior ConfirmDelete="True" />
                                <SettingsPopup>
                                    <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                </SettingsPopup>
                                <SettingsText Title="Colaboradores Por Palestra" />
                                <Columns>
                                    <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                                    </dx:GridViewCommandColumn>

                                    <dx:GridViewDataCheckColumn FieldName="Compareceu" VisibleIndex="5" Width="50px">
                                        <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                                        <CellStyle ForeColor="#555555">
                                        </CellStyle>
                                    </dx:GridViewDataCheckColumn>

                                    <dx:GridViewDataTextColumn FieldName="IdPessoaPf" VisibleIndex="2" Visible="false">
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Visible="false">
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="nome" UnboundType="String" VisibleIndex="4" Width="250px">
                                        <PropertiesTextEdit>
                                            <ValidationSettings Display="Dynamic">
                                                <RequiredField IsRequired="false" />
                                            </ValidationSettings>
                                        </PropertiesTextEdit>
                                        <EditFormSettings Visible="false" />
                                        <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                                        <CellStyle ForeColor="#555555">
                                        </CellStyle>
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn Caption="CPF" FieldName="pessoa.Cpf" UnboundType="String" VisibleIndex="6">
                                        <PropertiesTextEdit DisplayFormatString="000,000,000-00">
                                            <MaskSettings Mask="000,000,000-00" />
                                            <ValidationSettings Display="Dynamic">
                                                <RequiredField IsRequired="True" />
                                            </ValidationSettings>
                                        </PropertiesTextEdit>
                                        <EditFormSettings Visible="True" />
                                        <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                                        <CellStyle ForeColor="#555555">
                                        </CellStyle>
                                    </dx:GridViewDataTextColumn>
                                    
                                    <dx:GridViewDataTextColumn Caption="Telefone" FieldName="pessoa.Telefone" UnboundType="String" VisibleIndex="8">
                                        <HeaderStyle Font-Bold="True" Font-Size="Small" ForeColor="#336699" HorizontalAlign="Left" />
                                        <CellStyle ForeColor="#555555">
                                        </CellStyle>
                                        <EditFormSettings Visible="false" />
                                    </dx:GridViewDataTextColumn>

                                </Columns>
                            </dx:ASPxGridView>

                            <!-- #### gridColaboradorPalestras -->

                            <br />
                        </DetailRow>
                    </Templates>

                    <SettingsPager PageSize="5">
                    </SettingsPager>
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" />
                    <SettingsBehavior ConfirmDelete="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <SettingsText Title="Agenda de Palestras" />
                    <Columns>
                        <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataDateColumn FieldName="DataPalestra" VisibleIndex="1">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                            <PropertiesDateEdit DisplayFormatString="D">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>

                        <dx:GridViewDataTimeEditColumn FieldName="HoraPalestra" VisibleIndex="4" ReadOnly="false">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                            <PropertiesTimeEdit DisplayFormatString="t"></PropertiesTimeEdit>
                        </dx:GridViewDataTimeEditColumn>

                        <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="3" Visible="False">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn FieldName="Palestra.Id" Visible="false">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>

                    </Columns>
                </dx:ASPxGridView>
                <!-- #### gridAgendaPalestras -->

                <br />

            </DetailRow>
        </Templates>
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Palestras" />
        <Columns>
            <dx:GridViewCommandColumn ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowDeleteButton="True" ShowEditButton="True" ShowClearFilterButton="True">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="Tema" VisibleIndex="2" Caption="Tema">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>

            </dx:GridViewDataTextColumn>

            <dx:GridViewDataComboBoxColumn Caption="Palestrante" FieldName="IdPalestrante.usuarioSiatu.Nome" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="true" />
                <PropertiesComboBox DataSourceID="odsPalestrante" TextField="usuarioSiatu.Nome" ValueField="Id" ValueType="System.Int32">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataTextColumn Caption="Vagas" FieldName="NumVagas" VisibleIndex="4" Width="80px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>

                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Visible="False">
            </dx:GridViewDataTextColumn>

        </Columns>
    </dx:ASPxGridView>
    

    <%--OutrosComponentes--%>

    <asp:ObjectDataSource ID="odsGridPalestras" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.PalestraBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Visa.PalestraCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsPalestrante" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.PalestranteCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.VsPalestranteBLL" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAgendaMed" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.AgendaMedicoCartSaudeBLL"></asp:ObjectDataSource>
    

    <asp:ObjectDataSource ID="odsAgendaPalestras" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaListaPorPalestra" TypeName="FEESC.Model.BLL.Visa.PalestraAgendaBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.PalestraAgendaCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update" OnSelecting="odsAgendaPalestras_Selecting">
        <SelectParameters>
            <asp:Parameter DefaultValue="" Name="IdPalestra" Type="Int32"></asp:Parameter>
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsColaboradorPalestra" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaListaPorPalestraAgenda" TypeName="FEESC.Model.BLL.Visa.PalestraColaboradorBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.PalestraColaboradorCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update" OnSelecting="odsColaboradorPalestra_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idPalestra" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsAgendaMedicaColaborador" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaListaPorPalestraColaborador" TypeName="FEESC.Model.BLL.Visa.ConsultaMedColaboradorBLL" OnSelecting="odsAgendaMedicaColaborador_Selecting" DataObjectTypeName="FEESC.Model.CDL.Visa.ConsultaMedColaboradorCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter Name="idPalestraColaborador" Type="Int32" DefaultValue="" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsPessoa" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.PessoaPfBLL" DataObjectTypeName="FEESC.Model.CDL.Siatu.PessoaPfCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>


    <dx:ASPxHiddenField ID="hfLinhaExpandida" runat="server" ClientInstanceName="hfLinhaExpandida">
    </dx:ASPxHiddenField>

    <dx:ASPxHiddenField ID="hfConsulta" runat="server" ClientInstanceName="hfConsulta">
    </dx:ASPxHiddenField>

    <dx:ASPxCallback ID="CallbackAgendaMedica" runat="server" ClientInstanceName="CallbackAgendaMedica" OnCallback="CallbackAgendaMedica_Callback">
        <ClientSideEvents
            EndCallback="function(s, e) {
                                            gridAgendaMedicaColaboradores.Refresh();
                                                                                        }" />
    </dx:ASPxCallback>

</asp:Content>

