<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcEnviaEmail.ascx.cs" Inherits="Visa.Pages.Generico.UcEnviaEmail" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxSpellChecker.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxSpellChecker" TagPrefix="dx" %>


<script type="text/javascript">

    var emailValido;
    //Basicamente um email deve possuir as seguintes opções em seu campo.
    //Não possuir espaços;
    //Possuir o @;
    //Possuir algum caracter após o @;
    //Possuir algum caracter antes do @;
    //Possuir pelo menos um ponto após o caracter depois do @;
    //Possuir algum caracter após o ponto.
    function validacaoEmail(field) {
        usuario = field.value.substring(0, field.value.indexOf("@"));
        dominio = field.value.substring(field.value.indexOf("@") + 1, field.value.length);
        if ((usuario.length >= 1) &&
            (dominio.length >= 3) &&
            (usuario.search("@") == -1) &&
            (dominio.search("@") == -1) &&
            (usuario.search(" ") == -1) &&
            (dominio.search(" ") == -1) &&
            (dominio.search(".") != -1) &&
            (dominio.indexOf(".") >= 1) &&
            (dominio.lastIndexOf(".") < dominio.length - 1)) {
            emailValido = true;
        } else {
            emailValido = false;
        }
    }
</script>

<dx:ASPxPopupControl ID="popupEnvioEmail" runat="server" HeaderText="Novo e-mail" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Theme="MetropolisBlue" Width="800px" ClientInstanceName="popupEnvioEmail" Modal="True">
    <ClientSideEvents PopUp="function (s,e){
flEmailLayout.GetItemByName('liCc').SetVisible(false);
flEmailLayout.GetItemByName('liCco').SetVisible(false);
tkbEmailDestinatario.PerformCallback();
tkbCcEmail.PerformCallback();
tkbCcoEmail.PerformCallback();
htmlTextoEmail.SetHtml('',true);
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <div align="center" style="margin-bottom:8px">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Este e-mail, só servirá para aviso, seu e-mail será informado para receber a resposta." Width="100%" Font-Bold="True">
                </dx:ASPxLabel>
            </div>
            <dx:ASPxFormLayout Width="100%" ID="flEmailLayout" runat="server" Theme="MetropolisBlue" AlignItemCaptionsInAllGroups="True" ClientInstanceName="flEmailLayout">
                <Items>
                    <dx:LayoutItem Caption="Enviar para">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                <dx:ASPxTokenBox ID="tkbEmailDestinatario" runat="server" Width="100%" AllowMouseWheel="True" Tokens="" Theme="MetropolisBlue" ClientInstanceName="tkbEmailDestinatario" DataSourceID="odsEmailUsuario" OnCallback="tkbEmailDestinatario_Callback" TextField="Contato" ValueField="Contato">
                                </dx:ASPxTokenBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                        <CaptionSettings VerticalAlign="Middle" />
                    </dx:LayoutItem>
                    <dx:LayoutItem ShowCaption="False" HorizontalAlign="Right">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                <div align="right">
                                    <dx:ASPxCheckBoxList Style="border: none" ID="cblDetalhesEmail" ClientInstanceName="cblDetalhesEmail" runat="server" RepeatDirection="Horizontal" Theme="MetropolisBlue">
                                        <ClientSideEvents SelectedIndexChanged="function(s, e) {
	flEmailLayout.GetItemByName(&quot;liCc&quot;).SetVisible(cblDetalhesEmail.GetItem(0).selected);
    flEmailLayout.GetItemByName(&quot;liCco&quot;).SetVisible(cblDetalhesEmail.GetItem(1).selected);
}"></ClientSideEvents>
                                        <Items>
                                            <dx:ListEditItem Text="Cc" Value="0" />
                                            <dx:ListEditItem Text="Cco" Value="1" />
                                        </Items>
                                    </dx:ASPxCheckBoxList>
                                </div>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Name="liCc" ClientVisible="false" Caption="Cc">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                <dx:ASPxTokenBox ID="tkbCcEmail" Width="100%" runat="server" AllowMouseWheel="True" Tokens="" Theme="MetropolisBlue" ClientInstanceName="tkbCcEmail" DataSourceID="odsEmailUsuario" OnCallback="tkbCcEmail_Callback" TextField="Contato" ValueField="Contato">
                                </dx:ASPxTokenBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                        <CaptionSettings VerticalAlign="Middle" />
                    </dx:LayoutItem>
                    <dx:LayoutItem Name="liCco" ClientVisible="false" Caption="Cco">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                <dx:ASPxTokenBox ID="tkbCcoEmail" Width="100%" runat="server" AllowMouseWheel="True" Tokens="" Theme="MetropolisBlue" ClientInstanceName="tkbCcoEmail" DataSourceID="odsEmailUsuario" OnCallback="tkbCcoEmail_Callback" TextField="Contato" ValueField="Contato">
                                </dx:ASPxTokenBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                        <CaptionSettings VerticalAlign="Middle" />
                    </dx:LayoutItem>
                    <dx:LayoutItem Name="liAssunto" Caption="Assunto">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                <dx:ASPxTextBox ID="tbAssuntoEmail" runat="server" Width="100%" Theme="MetropolisBlue" ClientInstanceName="tbAssuntoEmail">
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                        <CaptionSettings VerticalAlign="Middle" />
                    </dx:LayoutItem>
                    <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                    <dx:ASPxHtmlEditor ID="htmlTextoEmail" Border-BorderColor="#c0c0c0" Border-BorderWidth="1px" runat="server" Height="250px" Width="750px" Theme="MetropolisBlue" ClientInstanceName="htmlTextoEmail">
                                        <Toolbars>
                                            <dx:HtmlEditorToolbar Name="StandardToolbar1">
                                                <Items>
                                                    <dx:ToolbarCutButton Visible="False">
                                                    </dx:ToolbarCutButton>
                                                    <dx:ToolbarCopyButton Visible="False">
                                                    </dx:ToolbarCopyButton>
                                                    <dx:ToolbarPasteButton Visible="False">
                                                    </dx:ToolbarPasteButton>
                                                    <dx:ToolbarPasteFromWordButton Visible="False">
                                                    </dx:ToolbarPasteFromWordButton>
                                                    <dx:ToolbarUndoButton BeginGroup="True">
                                                    </dx:ToolbarUndoButton>
                                                    <dx:ToolbarRedoButton>
                                                    </dx:ToolbarRedoButton>
                                                    <dx:ToolbarRemoveFormatButton BeginGroup="True" Visible="False">
                                                    </dx:ToolbarRemoveFormatButton>
                                                    <dx:ToolbarSuperscriptButton BeginGroup="True" Visible="False">
                                                    </dx:ToolbarSuperscriptButton>
                                                    <dx:ToolbarSubscriptButton Visible="False">
                                                    </dx:ToolbarSubscriptButton>
                                                    <dx:ToolbarInsertOrderedListButton BeginGroup="True">
                                                    </dx:ToolbarInsertOrderedListButton>
                                                    <dx:ToolbarInsertUnorderedListButton>
                                                    </dx:ToolbarInsertUnorderedListButton>
                                                    <dx:ToolbarIndentButton BeginGroup="True" Visible="False">
                                                    </dx:ToolbarIndentButton>
                                                    <dx:ToolbarOutdentButton Visible="False">
                                                    </dx:ToolbarOutdentButton>
                                                    <dx:ToolbarInsertLinkDialogButton BeginGroup="True">
                                                    </dx:ToolbarInsertLinkDialogButton>
                                                    <dx:ToolbarUnlinkButton>
                                                    </dx:ToolbarUnlinkButton>
                                                    <dx:ToolbarInsertImageDialogButton Visible="False">
                                                    </dx:ToolbarInsertImageDialogButton>
                                                    <dx:ToolbarTableOperationsDropDownButton BeginGroup="True">
                                                        <Items>
                                                            <dx:ToolbarInsertTableDialogButton BeginGroup="True">
                                                            </dx:ToolbarInsertTableDialogButton>
                                                            <dx:ToolbarTablePropertiesDialogButton BeginGroup="True">
                                                            </dx:ToolbarTablePropertiesDialogButton>
                                                            <dx:ToolbarTableRowPropertiesDialogButton>
                                                            </dx:ToolbarTableRowPropertiesDialogButton>
                                                            <dx:ToolbarTableColumnPropertiesDialogButton>
                                                            </dx:ToolbarTableColumnPropertiesDialogButton>
                                                            <dx:ToolbarTableCellPropertiesDialogButton>
                                                            </dx:ToolbarTableCellPropertiesDialogButton>
                                                            <dx:ToolbarInsertTableRowAboveButton BeginGroup="True">
                                                            </dx:ToolbarInsertTableRowAboveButton>
                                                            <dx:ToolbarInsertTableRowBelowButton>
                                                            </dx:ToolbarInsertTableRowBelowButton>
                                                            <dx:ToolbarInsertTableColumnToLeftButton>
                                                            </dx:ToolbarInsertTableColumnToLeftButton>
                                                            <dx:ToolbarInsertTableColumnToRightButton>
                                                            </dx:ToolbarInsertTableColumnToRightButton>
                                                            <dx:ToolbarSplitTableCellHorizontallyButton BeginGroup="True">
                                                            </dx:ToolbarSplitTableCellHorizontallyButton>
                                                            <dx:ToolbarSplitTableCellVerticallyButton>
                                                            </dx:ToolbarSplitTableCellVerticallyButton>
                                                            <dx:ToolbarMergeTableCellRightButton>
                                                            </dx:ToolbarMergeTableCellRightButton>
                                                            <dx:ToolbarMergeTableCellDownButton>
                                                            </dx:ToolbarMergeTableCellDownButton>
                                                            <dx:ToolbarDeleteTableButton BeginGroup="True">
                                                            </dx:ToolbarDeleteTableButton>
                                                            <dx:ToolbarDeleteTableRowButton>
                                                            </dx:ToolbarDeleteTableRowButton>
                                                            <dx:ToolbarDeleteTableColumnButton>
                                                            </dx:ToolbarDeleteTableColumnButton>
                                                        </Items>
                                                    </dx:ToolbarTableOperationsDropDownButton>
                                                    <dx:ToolbarFullscreenButton BeginGroup="True">
                                                    </dx:ToolbarFullscreenButton>
                                                </Items>
                                            </dx:HtmlEditorToolbar>
                                            <dx:HtmlEditorToolbar Name="StandardToolbar2">
                                                <Items>
                                                    <dx:ToolbarParagraphFormattingEdit Width="120px">
                                                        <Items>
                                                            <dx:ToolbarListEditItem Text="Normal" Value="p" />
                                                            <dx:ToolbarListEditItem Text="Heading  1" Value="h1" />
                                                            <dx:ToolbarListEditItem Text="Heading  2" Value="h2" />
                                                            <dx:ToolbarListEditItem Text="Heading  3" Value="h3" />
                                                            <dx:ToolbarListEditItem Text="Heading  4" Value="h4" />
                                                            <dx:ToolbarListEditItem Text="Heading  5" Value="h5" />
                                                            <dx:ToolbarListEditItem Text="Heading  6" Value="h6" />
                                                            <dx:ToolbarListEditItem Text="Address" Value="address" />
                                                            <dx:ToolbarListEditItem Text="Normal (DIV)" Value="div" />
                                                        </Items>
                                                    </dx:ToolbarParagraphFormattingEdit>
                                                    <dx:ToolbarFontNameEdit>
                                                        <Items>
                                                            <dx:ToolbarListEditItem Text="Times New Roman" Value="Times New Roman" />
                                                            <dx:ToolbarListEditItem Text="Tahoma" Value="Tahoma" />
                                                            <dx:ToolbarListEditItem Text="Verdana" Value="Verdana" />
                                                            <dx:ToolbarListEditItem Text="Arial" Value="Arial" />
                                                            <dx:ToolbarListEditItem Text="MS Sans Serif" Value="MS Sans Serif" />
                                                            <dx:ToolbarListEditItem Text="Courier" Value="Courier" />
                                                        </Items>
                                                    </dx:ToolbarFontNameEdit>
                                                    <dx:ToolbarFontSizeEdit>
                                                        <Items>
                                                            <dx:ToolbarListEditItem Text="1 (8pt)" Value="1" />
                                                            <dx:ToolbarListEditItem Text="2 (10pt)" Value="2" />
                                                            <dx:ToolbarListEditItem Text="3 (12pt)" Value="3" />
                                                            <dx:ToolbarListEditItem Text="4 (14pt)" Value="4" />
                                                            <dx:ToolbarListEditItem Text="5 (18pt)" Value="5" />
                                                            <dx:ToolbarListEditItem Text="6 (24pt)" Value="6" />
                                                            <dx:ToolbarListEditItem Text="7 (36pt)" Value="7" />
                                                        </Items>
                                                    </dx:ToolbarFontSizeEdit>
                                                    <dx:ToolbarBoldButton BeginGroup="True">
                                                    </dx:ToolbarBoldButton>
                                                    <dx:ToolbarItalicButton>
                                                    </dx:ToolbarItalicButton>
                                                    <dx:ToolbarUnderlineButton>
                                                    </dx:ToolbarUnderlineButton>
                                                    <dx:ToolbarStrikethroughButton>
                                                    </dx:ToolbarStrikethroughButton>
                                                    <dx:ToolbarJustifyLeftButton BeginGroup="True">
                                                    </dx:ToolbarJustifyLeftButton>
                                                    <dx:ToolbarJustifyCenterButton>
                                                    </dx:ToolbarJustifyCenterButton>
                                                    <dx:ToolbarJustifyRightButton>
                                                    </dx:ToolbarJustifyRightButton>
                                                    <dx:ToolbarBackColorButton BeginGroup="True">
                                                        <Items>
                                                            <dx:ColorEditItem Color="Black" />
                                                            <dx:ColorEditItem Color="#993300" />
                                                            <dx:ColorEditItem Color="#333300" />
                                                            <dx:ColorEditItem Color="#003300" />
                                                            <dx:ColorEditItem Color="#003366" />
                                                            <dx:ColorEditItem Color="Navy" />
                                                            <dx:ColorEditItem Color="#333399" />
                                                            <dx:ColorEditItem Color="#333333" />
                                                            <dx:ColorEditItem Color="Maroon" />
                                                            <dx:ColorEditItem Color="#FF6600" />
                                                            <dx:ColorEditItem Color="Olive" />
                                                            <dx:ColorEditItem Color="Green" />
                                                            <dx:ColorEditItem Color="Teal" />
                                                            <dx:ColorEditItem Color="Blue" />
                                                            <dx:ColorEditItem Color="#666699" />
                                                            <dx:ColorEditItem Color="Gray" />
                                                            <dx:ColorEditItem Color="Red" />
                                                            <dx:ColorEditItem Color="#FF9900" />
                                                            <dx:ColorEditItem Color="#99CC00" />
                                                            <dx:ColorEditItem Color="#339966" />
                                                            <dx:ColorEditItem Color="#33CCCC" />
                                                            <dx:ColorEditItem Color="#3366FF" />
                                                            <dx:ColorEditItem Color="Purple" />
                                                            <dx:ColorEditItem Color="#999999" />
                                                            <dx:ColorEditItem Color="Magenta" />
                                                            <dx:ColorEditItem Color="#FFCC00" />
                                                            <dx:ColorEditItem Color="Yellow" />
                                                            <dx:ColorEditItem Color="Lime" />
                                                            <dx:ColorEditItem Color="Cyan" />
                                                            <dx:ColorEditItem Color="#00CCFF" />
                                                            <dx:ColorEditItem Color="#993366" />
                                                            <dx:ColorEditItem Color="Silver" />
                                                            <dx:ColorEditItem Color="#FF99CC" />
                                                            <dx:ColorEditItem Color="#FFCC99" />
                                                            <dx:ColorEditItem Color="#FFFF99" />
                                                            <dx:ColorEditItem Color="#CCFFCC" />
                                                            <dx:ColorEditItem Color="#CCFFFF" />
                                                            <dx:ColorEditItem Color="#99CCFF" />
                                                            <dx:ColorEditItem Color="#CC99FF" />
                                                            <dx:ColorEditItem Color="White" />
                                                        </Items>
                                                    </dx:ToolbarBackColorButton>
                                                    <dx:ToolbarFontColorButton>
                                                        <Items>
                                                            <dx:ColorEditItem Color="Black" />
                                                            <dx:ColorEditItem Color="#993300" />
                                                            <dx:ColorEditItem Color="#333300" />
                                                            <dx:ColorEditItem Color="#003300" />
                                                            <dx:ColorEditItem Color="#003366" />
                                                            <dx:ColorEditItem Color="Navy" />
                                                            <dx:ColorEditItem Color="#333399" />
                                                            <dx:ColorEditItem Color="#333333" />
                                                            <dx:ColorEditItem Color="Maroon" />
                                                            <dx:ColorEditItem Color="#FF6600" />
                                                            <dx:ColorEditItem Color="Olive" />
                                                            <dx:ColorEditItem Color="Green" />
                                                            <dx:ColorEditItem Color="Teal" />
                                                            <dx:ColorEditItem Color="Blue" />
                                                            <dx:ColorEditItem Color="#666699" />
                                                            <dx:ColorEditItem Color="Gray" />
                                                            <dx:ColorEditItem Color="Red" />
                                                            <dx:ColorEditItem Color="#FF9900" />
                                                            <dx:ColorEditItem Color="#99CC00" />
                                                            <dx:ColorEditItem Color="#339966" />
                                                            <dx:ColorEditItem Color="#33CCCC" />
                                                            <dx:ColorEditItem Color="#3366FF" />
                                                            <dx:ColorEditItem Color="Purple" />
                                                            <dx:ColorEditItem Color="#999999" />
                                                            <dx:ColorEditItem Color="Magenta" />
                                                            <dx:ColorEditItem Color="#FFCC00" />
                                                            <dx:ColorEditItem Color="Yellow" />
                                                            <dx:ColorEditItem Color="Lime" />
                                                            <dx:ColorEditItem Color="Cyan" />
                                                            <dx:ColorEditItem Color="#00CCFF" />
                                                            <dx:ColorEditItem Color="#993366" />
                                                            <dx:ColorEditItem Color="Silver" />
                                                            <dx:ColorEditItem Color="#FF99CC" />
                                                            <dx:ColorEditItem Color="#FFCC99" />
                                                            <dx:ColorEditItem Color="#FFFF99" />
                                                            <dx:ColorEditItem Color="#CCFFCC" />
                                                            <dx:ColorEditItem Color="#CCFFFF" />
                                                            <dx:ColorEditItem Color="#99CCFF" />
                                                            <dx:ColorEditItem Color="#CC99FF" />
                                                            <dx:ColorEditItem Color="White" />
                                                        </Items>
                                                    </dx:ToolbarFontColorButton>
                                                </Items>
                                            </dx:HtmlEditorToolbar>
                                        </Toolbars>
                                        <Settings AllowHtmlView="False" AllowPreview="False" />
                                        <SettingsValidation ValidationGroup="val_ocorr">
                                            <RequiredField ErrorText="Informe uma descrição" IsRequired="True" />
                                        </SettingsValidation>
                                        <Border BorderColor="Silver" BorderWidth="1px"></Border>
                                    </dx:ASPxHtmlEditor>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                        <CaptionSettings Location="Top" />
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Anexos">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                <dx:ASPxUploadControl Style="margin-top: 5px; margin-bottom: 5px" ID="upcAnexoEmail" OnFileUploadComplete="upcAnexoEmail_FileUploadComplete" runat="server" ShowProgressPanel="true" Theme="MetropolisBlue" UploadMode="Standard" Width="450px" ClientInstanceName="upcAnexoEmail">
                                    <ValidationSettings MaxFileSize="2097152" MaxFileSizeErrorText="Arquivo muito grande. Envie arquivos com no máximo 2 Mb!">
                                    </ValidationSettings>
                                    <ClientSideEvents FilesUploadComplete="function(s, e) {
		cbEnvioDeEmail.PerformCallback();
}" />
                                    <AdvancedModeSettings EnableDragAndDrop="True" EnableFileList="True" EnableMultiSelect="True">
                                    </AdvancedModeSettings>
                                </dx:ASPxUploadControl>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                        <CaptionSettings VerticalAlign="Middle" />
                    </dx:LayoutItem>
                    <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                                <div align="center">
                                    <dx:ASPxButton ID="btnEnviarEmail" runat="server" AutoPostBack="False" Text="Enviar" Theme="MetropolisBlue" ClientInstanceName="btnEnviarEmail">
                                        <ClientSideEvents Click="function(s, e) {
    MostrarFLoadingPanel('Enviando e-mail...');

	if(upcAnexoEmail.GetText())
        upcAnexoEmail.Upload();
    else
	    cbEnvioDeEmail.PerformCallback();
}" />
                                    </dx:ASPxButton>
                                    <dx:ASPxCallback ID="cbEnvioDeEmail" runat="server" ClientInstanceName="cbEnvioDeEmail" OnCallback="cbEnvioDeEmail_Callback">
                                        <ClientSideEvents CallbackComplete="function(s,e){
                                                popupEnvioEmail.Hide();
                                                EsconderFLoadingPanel();
                                            	if(s.cpMensagemErro != null)
                                                    ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	                                            else if(s.cpMensagem != null)
                                                    ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');
	
	                                            s.cpMensagem = null;
	                                            s.cpMensagemErro = null;
                                            }" />
                                    </dx:ASPxCallback>
                                    <asp:ObjectDataSource ID="odsEmailUsuario" runat="server" DataObjectTypeName="FEESC.Model.CDL.FeescContatoEmailUsuarioCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsEmailUsuario_Selecting" SelectMethod="RetornaContatosPorUsuario" TypeName="FEESC.Model.BLL.FeescContatoEmailUsuarioBLL" UpdateMethod="Update">
                                        <SelectParameters>
                                            <asp:Parameter Name="idUsuario" Type="Int32" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                </div>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:ASPxFormLayout>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>

