<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CadQuestionarios.aspx.cs" Inherits="Visa.Pages.Administrativo.CadQuestionarios" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">

        function OnGetSelectedFieldValuesQuestoes(selectedValue) {
            if (selectedValue.length == 0) {
                ApresentarMensagemPopup('Selecione uma Questão.', null, null, 'aviso');
                return;
            };
            CallbackQuestoes.PerformCallback(selectedValue);
            popupQuestoesVincular.Hide();
        }

        // Objeto de validacao dos campos
        var validacao = {
            Tipo: false,
            IdQuestaoClassificacao: false,
            Texto: false
        }

        function SubmitFormQuestoes(valores) {
            //percorre objeto de validação dos campos e veirifica se estao validos
            for (var v in validacao) {
                if (!validacao[v]) {
                    return;
                }
            }
            CallbackInserirQuestoes.PerformCallback(JSON.stringify(valores));
        }

        //função para determinar valor do objeto de validação dos campos
        function OnValidadeFields(s, e) {
            switch (s.globalName) {
                case "txtTexto":
                    validacao.Texto = e.isValid;
                    break;
                case "cbTipo":
                    validacao.Tipo = e.isValid;
                    break;
                case "cbQuestaoClassificacao":
                    validacao.IdQuestaoClassificacao = e.isValid;
                    break;
            }
        }

    </script>

    <dx:ASPxGridView ID="gridQuestionario" runat="server" AutoGenerateColumns="False" DataSourceID="odsGridQuestionario" Width="100%" KeyFieldName="Id" Theme="MetropolisBlue" ClientInstanceName="gridQuestionario" OnRowInserting="gridQuestionario_RowInserting" OnRowUpdating="gridQuestionario_RowUpdating">
        <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfLinhaExpandida.Set('index', e.visibleIndex);
}" />
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        <Templates>
            <DetailRow>

                <%--GridQuestoes--%>
                <dx:ASPxGridView ID="gridQuestoes" runat="server" ClientInstanceName="gridQuestoes" AutoGenerateColumns="False" KeyFieldName="Id" DataSourceID="odsQuestionarioQuestao" Theme="MetropolisBlue" Width="100%" OnRowDeleting="gridQuestoes_RowDeleting1">

                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="false" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <Columns>

                        <dx:GridViewDataTextColumn FieldName="IdAplicacao" Visible="False" VisibleIndex="1" Width="30px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Texto" Caption="QUESTÕES" VisibleIndex="2">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Tipo" VisibleIndex="3" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="DescTipo" ReadOnly="True" VisibleIndex="4" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn FieldName="Ativo" VisibleIndex="5" Visible="False">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="6" Visible="False">
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewCommandColumn ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowDeleteButton="True">
                            <HeaderTemplate>
                                <div class="divItemLinhaCentral">
                                    <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" RenderMode="Link" Text="Novo">
                                        <ClientSideEvents Click="function(s, e) {  
	                                                                        popupQuestoesVincular.Show();
                                                                        }" />
                                    </dx:ASPxButton>
                                </div>
                            </HeaderTemplate>
                        </dx:GridViewCommandColumn>

                    </Columns>

                </dx:ASPxGridView>
                <%--GridQuestoes--%>

                <!-- Popup  popupQuestoesVincular -->

                <div>
                    <dx:ASPxPopupControl ID="popupQuestoesVincular" ClientInstanceName="popupQuestoesVincular" runat="server"
                        PopupElementID="popupArea" CloseAction="CloseButton"
                        AllowDragging="True" ShowOnPageLoad="True" Modal="True" HeaderText="Questões" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="600px">
                        <ClientSideEvents Init="function(s, e) {	
	                                                            popupQuestoesVincular.Hide();
                                                            }" />
                        <ContentCollection>
                            <dx:PopupControlContentControl runat="server">

                                <div>

                                    <%--gridQuestoesVincular--%>

                                    <dx:ASPxGridView ID="gridQuestoesVincular" Theme="MetropolisBlue" EnableRowsCache="False" KeyFieldName="Id" ClientInstanceName="gridQuestoesVincular" runat="server" AutoGenerateColumns="False" DataSourceID="odsQuestoesVincular" Width="60%">
                                        <Settings ShowTitlePanel="false" />
                                        <Templates>
                                            <EditForm>
                                                <div style="width: 60%; height: 200px">
                                                    <br />
                                                    <div class="divItemLinhaDireita" style="width: 300px">
                                                        <dx:ASPxTextBox ID="txtTexto" ClientInstanceName="txtTexto" Caption="Texto" runat="server" Width="170px">
                                                            <ClientSideEvents Validation="OnValidadeFields" />
                                                            <ValidationSettings>
                                                                <RequiredField ErrorText="Digite um texto para questão." IsRequired="True" />
                                                            </ValidationSettings>
                                                        </dx:ASPxTextBox>
                                                        <br />
                                                    </div>

                                                    <div class="divItemLinhaDireita" style="width: 290px">
                                                        <dx:ASPxComboBox ID="cbTipo" ClientInstanceName="cbTipo" runat="server" Caption="Tipo" ValueType="System.Int32" EnableTheming="True" Theme="MetropolisBlue">
                                                            <ClientSideEvents Validation="OnValidadeFields" />
                                                            <ValidationSettings>
                                                                <RequiredField ErrorText="Selecione um Tipo." IsRequired="True" />
                                                            </ValidationSettings>
                                                            <Items>
                                                                <dx:ListEditItem Text="Sim/não" Value="1" />
                                                                <dx:ListEditItem Text="Seleção" Value="2" />
                                                                <dx:ListEditItem Text="Valor Numérico" Value="3" />
                                                                <dx:ListEditItem Text="Valor Decimal" Value="4" />
                                                                <dx:ListEditItem Text="Texto" Value="5" />
                                                                <dx:ListEditItem Text="Data" Value="6" />
                                                                <dx:ListEditItem Text="Multi-Seleção" Value="7" />
                                                            </Items>
                                                        </dx:ASPxComboBox>
                                                        <br />
                                                    </div>

                                                    <div class="divItemLinhaDireita" style="width: 345px">
                                                        <dx:ASPxComboBox ID="cbQuestaoClassificacao" ClientInstanceName="cbQuestaoClassificacao" Caption="Classificação" runat="server" ValueType="System.String" DataSourceID="odsQuestaoClassificacao" TextField="Descricao" ValueField="Id">
                                                            <ClientSideEvents Validation="OnValidadeFields" />
                                                            <ValidationSettings>
                                                                <RequiredField ErrorText="Selecine uma Classificação." IsRequired="True" />
                                                            </ValidationSettings>
                                                        </dx:ASPxComboBox>
                                                        <br />
                                                    </div>

                                                    <div class="divItemLinhaDireita" style="width: 350px">
                                                        <dx:ASPxComboBox ID="cbDispositivoLegal" ClientInstanceName="cbDispositivoLegal" Caption="Dispositivo Legal" runat="server" ValueType="System.Int32" DataSourceID="odsDispositivoLegal" TextField="Sigla" Theme="MetropolisBlue" ValueField="Id">
                                                        </dx:ASPxComboBox>
                                                        <br />
                                                    </div>

                                                    <div class="divItemLinhaEsquerda" style="width: 125px">
                                                        <div class="divItemLinhaDireita" style="width: 60px">
                                                            <dx:ASPxLabel runat="server" Text="Ativo: "></dx:ASPxLabel>
                                                            <dx:ASPxCheckBox ID="chkAtivo" ClientInstanceName="chkAtivo" runat="server"></dx:ASPxCheckBox>
                                                            <br />
                                                        </div>
                                                    </div>

                                                </div>

                                                <div class="divItemLinhaDireita">
                                                    <dx:ASPxButton ID="btAtualizar" runat="server" UseSubmitBehavior="true" Text="Atualizar" Theme="MetropolisBlue" ClientInstanceName="btAtualizar" RenderMode="Link">
                                                        <ClientSideEvents Click="function(s, e) {
                                                                                                        	var myObj = {
					                                                                                                        Texto : txtTexto.GetValue().toString(),
					                                                                                                        Tipo : cbTipo.GetValue(),
					                                                                                                        IdDispositivoLegal : cbDispositivoLegal.GetValue(),
					                                                                                                        IdQuestaoClassificacao : cbQuestaoClassificacao.GetValue(),
					                                                                                                        Ativo : chkAtivo.GetValue()
                                                                                                        }
                                                                                                            SubmitFormQuestoes(myObj);
                                                                                                            gridQuestoesVincular.Refresh();
                                                                                                        }" />
                                                    </dx:ASPxButton>

                                                    <dx:ASPxGridViewTemplateReplacement ID="TemplateReplacementCancel" ReplacementType="EditFormCancelButton" runat="server"></dx:ASPxGridViewTemplateReplacement>

                                                </div>

                                            </EditForm>
                                        </Templates>
                                        <SettingsEditing Mode="PopupEditForm">
                                        </SettingsEditing>
                                        <Settings ShowFilterRow="True" />
                                        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />
                                        <SettingsPopup>
                                            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                        </SettingsPopup>
                                        <Columns>
                                            <dx:GridViewDataTextColumn FieldName="Texto" Caption="TEXTO" VisibleIndex="1" PropertiesTextEdit-ClientInstanceName="txtTexto">
                                                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                                                <CellStyle ForeColor="#555555">
                                                </CellStyle>
                                                <PropertiesTextEdit ClientInstanceName="txtTexto"></PropertiesTextEdit>
                                            </dx:GridViewDataTextColumn>
                                            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowNewButtonInHeader="True" ShowEditButton="True" VisibleIndex="0" Width="80px">
                                            </dx:GridViewCommandColumn>
                                        </Columns>
                                        <Styles>
                                            <SelectedRow BackColor="#99CCFF" Font-Bold="True" ForeColor="Black">
                                            </SelectedRow>
                                        </Styles>
                                    </dx:ASPxGridView>

                                    <%--gridQuestoesVincular--%>

                                    <br />

                                    <%--CallBack CallbackQuestoes--%>
                                    <dx:ASPxCallback ID="CallbackQuestoes" runat="server" ClientInstanceName="CallbackQuestoes" OnCallback="CallbackQuestoes_Callback">
                                        <ClientSideEvents
                                            EndCallback="function(s, e) {
                                                                                           gridQuestoes.Refresh();
                                                                                          
                                                                                        }" />
                                    </dx:ASPxCallback>
                                    <%--CallBack CallbackQuestoes--%>

                                    <%--Botoes atualizar e Cancelar--%>

                                    <div class="divItemLinhaDireita">

                                        <dx:ASPxButton ID="btnAtualizar" ClientInstanceName="btnAtualizar" RenderMode="Link" runat="server" AutoPostBack="False" Text="Atualizar" Theme="MetropolisBlue" UseSubmitBehavior="False">
                                            <ClientSideEvents Click="function(s, e) {
                                                                                    gridQuestoesVincular.GetSelectedFieldValues('Id', OnGetSelectedFieldValuesQuestoes);
                                                                                    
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

                <br />

            </DetailRow>
        </Templates>
        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsText Title="Questionários" />
        <Columns>
            <dx:GridViewCommandColumn ShowNewButtonInHeader="True" VisibleIndex="0" Width="80px" ShowDeleteButton="True" ShowEditButton="True">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn Caption="QUESTIONÁRIO" FieldName="Descricao" VisibleIndex="2">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <PropertiesTextEdit>
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" VisibleIndex="1" Visible="False" Width="50px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="IdAplicacao" Visible="False" VisibleIndex="3" Caption="Aplicação" Name="Aplicacao">
            </dx:GridViewDataTextColumn>

        </Columns>
    </dx:ASPxGridView>


    <asp:ObjectDataSource ID="odsQuestoesVincular" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.QuestaoBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Visa.QuestaoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsDispositivoLegal" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.DispositivoLegalBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Visa.DispositivoLegalCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsQuestaoClassificacao" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.QuestaoClassificacaoBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Visa.QuestaoClassificacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsGridQuestionario" runat="server" SelectMethod="GetQuestionariosVisa" TypeName="FEESC.Model.BLL.Visa.QuestionarioBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Visa.QuestionarioCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsQuestionarioQuestao" runat="server" SelectMethod="GetQuestaoQuestionario" TypeName="FEESC.Model.BLL.Visa.QuestionarioQuestaoBLL" OldValuesParameterFormatString="original_{0}" DataObjectTypeName="FEESC.Model.CDL.Visa.QuestionarioQuestaoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update" OnSelecting="odsQuestionarioQuestao_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idQuestionario" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <dx:ASPxCallback ID="CallbackInserirQuestoes" runat="server" ClientInstanceName="CallbackInserirQuestoes" OnCallback="CallbackInserirQuestoes_Callback">
    </dx:ASPxCallback>

    <dx:ASPxHiddenField ID="hfLinhaExpandida" runat="server" ClientInstanceName="hfLinhaExpandida">
    </dx:ASPxHiddenField>

</asp:Content>
