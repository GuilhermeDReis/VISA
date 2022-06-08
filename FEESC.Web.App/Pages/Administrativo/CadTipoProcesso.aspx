<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadTipoProcesso.aspx.cs" Inherits="Visa.Pages.Administrativo.CadTipoProcesso" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">

        function OnGetSelectedFieldValuesDocumentos(selectedValue) {
            if (selectedValue.length == 0) {
                ApresentarMensagemPopup('Selecione um Documento.', null, null, 'aviso');
                return;
            };

            //monta objeto javascript para deserializar no C#
            var myObj = {
                LinhaExpandida: hfLinhaExpandida.Get("index"),
                idDocumento: selectedValue[0],

            }

            CallBackDocumentosVincular.PerformCallback(JSON.stringify(myObj));
            gridDocumentos.Refresh();
            popupDocumentosVincular.Hide();
        }

    </script>

    <!-- Popup  popupDocumentosVincular -->

    <div>
        <dx:ASPxPopupControl ID="popupDocumentosVincular" ClientInstanceName="popupDocumentosVincular" runat="server"
            PopupElementID="popupArea" CloseAction="CloseButton"
            AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Documentos" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
            <ClientSideEvents Init="function(s, e) {	
	                                                            popupDocumentosVincular.Hide();
                                                            }" />
            <ContentCollection>
                <dx:PopupControlContentControl runat="server">

                    <div>

                        <%--gridDocumentosVincular--%>

                        <dx:ASPxGridView ID="gridDocumentosVincular" ClientInstanceName="gridDocumentosVincular" DataSourceID="odsDocumentosVincular" KeyFieldName="Id" Theme="MetropolisBlue" EnableRowsCache="False" runat="server" AutoGenerateColumns="False" Width="60%">

                            <Settings ShowFilterRow="True" />
                            <SettingsEditing Mode="PopupEditForm">
                            </SettingsEditing>
                            <Settings ShowTitlePanel="false" />
                            <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
                            <SettingsPopup>
                                <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                            </SettingsPopup>
                            <Columns>

                                <dx:GridViewDataTextColumn FieldName="Descricao" VisibleIndex="5">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="4">
                                </dx:GridViewDataTextColumn>

                            </Columns>
                            <Styles>
                                <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                                </SelectedRow>
                            </Styles>
                        </dx:ASPxGridView>

                        <%--gridQuestoesVincular--%>

                        <br />

                        <%--Botoes atualizar e Cancelar--%>

                        <div class="divItemLinhaDireita">

                            <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                <ClientSideEvents Click="function(s, e) {
                                                                                    gridDocumentosVincular.GetSelectedFieldValues('Id', OnGetSelectedFieldValuesDocumentos);
                                                                                    
                                                                                 }" />
                            </dx:ASPxButton>
                            <dx:ASPxButton ID="btnCancelar" ClientInstanceName="btnCancelar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Cancelar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                <ClientSideEvents Click="function(s, e) {
	                                                                popupQuestoesVincular.Hide();
                                                                }" />
                            </dx:ASPxButton>

                        </div>

                        <%--Botoes atualizar e Cancelar--%>
                    </div>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
    </div>
    <!-- Popup   popupQuestoesVincular -->


    <dx:ASPxGridView ID="gridTipoProcesso" ClientInstanceName="gridTipoProcesso" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsGridTipoProcesso" EnableTheming="True">
        <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfLinhaExpandida.Set('index', e.visibleIndex);
}" />
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        <Templates>
            <DetailRow>

                <%--gridDocumentos--%>

                <dx:ASPxGridView ID="gridDocumentos" ClientInstanceName="gridDocumentos" KeyFieldName="Id" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsDocumentos" EnableTheming="True">
                    <ClientSideEvents CustomButtonClick="function(s, e) {
                                                if (e.buttonID == 'btDeletar') {
	                                                hfLinhaExpandida.Set('indexGridDocumentos', e.visibleIndex);
	                                                CallBackDesvincularDocumento.PerformCallback(e.visibleIndex);
                                                    gridDocumentos.Refresh();
                                                    e.processOnServer = false;
                                                } else {
                                                    e.processOnServer = true;
                                                }	
                                    }" />
                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="True" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <SettingsText Title="Documentos" />
                    <Columns>
                        <dx:GridViewCommandColumn ShowDeleteButton="false" ShowEditButton="false" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton ID="btDeletar" Text="Delete">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                            <HeaderTemplate>
                                <div class="divItemLinhaCentral">
                                    <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                                        <ClientSideEvents Click="function(s, e) {  
	                                                                        popupDocumentosVincular.Show();
                                                                        }" />
                                    </dx:ASPxButton>
                                </div>
                            </HeaderTemplate>
                        </dx:GridViewCommandColumn>

                        <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" Visible="false" VisibleIndex="1" Width="50px">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                            <EditFormSettings Visible="false" />
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn FieldName="Descricao" VisibleIndex="2">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="TipoProcessos" Visible="false" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="TipoDocumento" Visible="false" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>

                    </Columns>
                </dx:ASPxGridView>

                <%--gridDocumentos--%>
            </DetailRow>
        </Templates>
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Cadastro Tipo Processo" />
        <Columns>
            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowClearFilterButton="True">
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="Documentos" Visible="false" VisibleIndex="2" Width="60px">
                <EditFormSettings Visible="False" />
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Id" Caption="Id" ReadOnly="true" Visible="False" VisibleIndex="1" Width="80px">
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataComboBoxColumn FieldName="IdGrupoErp" VisibleIndex="4" Width="100px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesComboBox DataSourceID="odsGrupoErp" TextField="DescricaoGrupo" ValueField="Id">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataCheckColumn FieldName="EmiteTaxasDiversas" VisibleIndex="6" Width="100px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesCheckEdit ClientInstanceName="chkAtivo">
                </PropertiesCheckEdit>
            </dx:GridViewDataCheckColumn>

            <dx:GridViewDataComboBoxColumn FieldName="IdAssuntoErp" VisibleIndex="5" Width="100px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesComboBox DataSourceID="odsAssuntoErp" TextField="Id" ValueField="Id">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
                <EditFormSettings Visible="True" />
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataTextColumn FieldName="Nome" VisibleIndex="3">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

        </Columns>

    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsAssuntoErp" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Faema.ErpAssuntoBLL" DataObjectTypeName="FEESC.Model.CDL.Erp.ErpAssuntoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsGrupoErp" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Erp.GrupoProtocoloERPBLL" DataObjectTypeName="FEESC.Model.CDL.Erp.GrupoProtocoloERPCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsGridTipoProcesso" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaTiposProcessoAlvara" TypeName="FEESC.Model.BLL.Visa.TipoProcessoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.TipoProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <DeleteParameters>
            <asp:Parameter Name="key" Type="Int32" />
        </DeleteParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsDocumentos" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaDocumentosPorTipoProcesso" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" OnSelecting="odsDocumentos_Selecting" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter DefaultValue="" Name="idTipoProcesso" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsDocumentosVincular" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaDocumentosParaVincularTipoProcesso" TypeName="FEESC.Model.BLL.Visa.DocumentoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.DocumentoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter DefaultValue="" Name="idTipoProcesso" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <dx:ASPxHiddenField ID="hfLinhaExpandida" runat="server" ClientInstanceName="hfLinhaExpandida">
    </dx:ASPxHiddenField>

    <dx:ASPxCallback ID="CallBackDocumentosVincular" runat="server" ClientInstanceName="CallBackDocumentosVincular" OnCallback="CallBackDocumentosVincular_Callback">
    </dx:ASPxCallback>

    <dx:ASPxCallback ID="CallBackDesvincularDocumento" runat="server" ClientInstanceName="CallBackDesvincularDocumento" OnCallback="CallBackDesvincularDocumento_Callback">
    </dx:ASPxCallback>

</asp:Content>

