<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcFiscDocs.ascx.cs" Inherits="Visa.Pages.FiscalizacaoProcesso.UserControls.UcFiscDocs" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<style>
    table.dxrpControl_MetropolisBlue {
        border-bottom-style: none;
        border-top-style: none;
    }
</style>
<dx:ASPxRoundPanel ID="rdpFiscDocs" runat="server" HeaderText="Documentos" ShowCollapseButton="true" Theme="MetropolisBlue" Width="100%" AllowCollapsingByHeaderClick="True">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView ID="gvFiscDocs" runat="server" KeyFieldName="Id" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" OnCustomUnboundColumnData="gvFiscDocs_CustomUnboundColumnData" ClientInstanceName="gvFiscDocs" DataSourceID="odsProcessoDocumentos" OnCustomCallback="gvFiscDocs_CustomCallback">
                <ClientSideEvents CustomButtonClick="function(s, e) {
	if(e.buttonID == 'btnDownloadArq')
	 	cbAcaoGrid.PerformCallback('Download;' + gvFiscDocs.GetRowKey(e.visibleIndex));
}" />
                <SettingsText Title="Fiscalizações por setor" />
<Columns>
                    <dx:GridViewDataTextColumn FieldName="NomeDocumento" VisibleIndex="1" Caption="Documento">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataColumn Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="8" Width="50px">
                        <DataItemTemplate>
                            <dx:ASPxButton runat="server" OnInit="btnDownloadArq_Init" AutoPostBack="false" Theme="MetropolisBlue" RenderMode="Link" ID="btnDownloadArq">
                                <Image IconID="actions_download_16x16office2013" ToolTip="Download do documento">
                                </Image>
                            </dx:ASPxButton>
                        </DataItemTemplate>
                    </dx:GridViewDataColumn>
                    <dx:GridViewDataCheckColumn Caption="Enviado" FieldName="Enviado" ShowInCustomizationForm="True" UnboundType="Boolean" VisibleIndex="7" Width="50px">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" Cursor="pointer" Font-Bold="True" Text="Fazer o download de todos os documentos" Theme="MetropolisBlue">
                <ClientSideEvents Click="function(s, e) {
    MostrarFLoadingPanel('Carregando...'); 
	cbDownloadTodos.PerformCallback();
}" />
            </dx:ASPxHyperLink>
            <dx:ASPxCallback ID="cbDownloadTodos" runat="server" ClientInstanceName="cbDownloadTodos" OnCallback="cbDownloadTodos_Callback">
                <ClientSideEvents EndCallback="function(s,e){
                    EsconderFLoadingPanel(); 
                    window.open('../../Pages/Analise/Impressoes/ImprimeTodosDocumentosDoProcesso.aspx');
                    }" />
            </dx:ASPxCallback>
            <dx:ASPxCallback ID="cbAcaoGrid" runat="server" ClientInstanceName="cbAcaoGrid" OnCallback="cbAcaoGrid_Callback">
                <ClientSideEvents CallbackComplete="function(s, e) {
	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',300,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',300,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
            </dx:ASPxCallback>
            <asp:ObjectDataSource ID="odsProcessoDocumentos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsDocProcessoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsProcessoDocumentos_Selecting" SelectMethod="RetornaListaDocumentosProcesso" TypeName="FEESC.Model.BLL.Visa.VsDocProcessoBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idProcesso" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>


