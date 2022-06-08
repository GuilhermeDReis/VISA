<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcArquivoProcesso.ascx.cs" Inherits="Visa.Pages.Generico.UcArquivoProcesso" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<dx:ASPxRoundPanel runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Arquivos do processo" ShowCollapseButton="True" Width="100%" Theme="MetropolisBlue" ID="rdpArquivoProcesso" Collapsed="True">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxGridView runat="server" ClientInstanceName="gvArquivosProc" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" Theme="MetropolisBlue" Width="100%" EnableTheming="True" ID="gvArquivosProc" KeyFieldName="Id" OnCustomUnboundColumnData="gvArquivosProc_CustomUnboundColumnData" OnCustomCallback="gvArquivosProc_CustomCallback" OnInit="gvArquivosProc_Init">
                <SettingsPager Visible="False"></SettingsPager>
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px"></ProgressBar>
                </StylesEditors>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846"></PageNumber>
                    <Summary ForeColor="#1E395B"></Summary>
                </StylesPager>
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="Id" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Usuario" ShowInCustomizationForm="True" Width="65px" Visible="false" VisibleIndex="8"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="UsuarioNome" UnboundType="String" ShowInCustomizationForm="True" Caption="Usuário" Width="140px" Visible="true" VisibleIndex="2"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="DataEnvio" ShowInCustomizationForm="True" Width="130px" Caption="Data de envio" VisibleIndex="1"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Processo" ShowInCustomizationForm="True" Visible="false" Width="80px" VisibleIndex="7">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ProcessoStr" UnboundType="String" ShowInCustomizationForm="True" Width="80px" Caption="Processo" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="Arquivo" ShowInCustomizationForm="True" Visible="false" VisibleIndex="10">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="ArquivoNome" UnboundType="String" Caption="Arquivo" ShowInCustomizationForm="True" Visible="true" VisibleIndex="3">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Ações" ShowInCustomizationForm="True" VisibleIndex="11" Width="30px">
                        <DataItemTemplate>
                            <div align="center">
                                <dx:ASPxButton runat="server" OnInit="btnDownloadArqProc_Init" AutoPostBack="false" Theme="MetropolisBlue" RenderMode="Link" ID="btnDownloadArqProc">
                                    <Image IconID="actions_download_16x16office2013" ToolTip="Download do documento">
                                    </Image>
                                </dx:ASPxButton>
                            </div>
                        </DataItemTemplate>
                    </dx:GridViewDataTextColumn>
                </Columns>
                <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css">
                    <Header SortingImageSpacing="5px" ImageSpacing="5px"></Header>
                    <LoadingPanel ImageSpacing="5px"></LoadingPanel>
                </Styles>
                <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanelOnStatusBar>

                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                </Images>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                </ImagesFilterControl>
            </dx:ASPxGridView>
            <br />
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="#0072C6" Text="Enviar arquivo" Theme="MetropolisBlue">
            </dx:ASPxLabel>
            <dx:ASPxUploadControl ID="ucUploadArq" runat="server" ClientInstanceName="ucUploadArq" OnFileUploadComplete="ucUploadArq_FileUploadComplete" ShowProgressPanel="True" ShowUploadButton="True" Theme="MetropolisBlue" UploadMode="Standard" Width="500px">
                <ClientSideEvents FilesUploadComplete="function(s, e) {
    MostrarFLoadingPanel('Carregando...'); 
	cbEnviaArq.PerformCallback();
}"></ClientSideEvents>

                <BrowseButton Text="Procurar...">
                </BrowseButton>
                <UploadButton Text="Enviar">
                </UploadButton>
                <CancelButton Text="Cancelar">
                </CancelButton>
                <AdvancedModeSettings DropZoneText="Arraste o(os) arquivo(os) aqui" EnableFileList="True" EnableMultiSelect="True">
                </AdvancedModeSettings>
            </dx:ASPxUploadControl>
            <dx:ASPxCallback ID="cbEnviaArq" runat="server" OnCallback="cbEnviaArq_Callback" ClientInstanceName="cbEnviaArq">
                <ClientSideEvents CallbackComplete="function(s, e) {
	gvArquivosProc.PerformCallback();
    EsconderFLoadingPanel();
}" />
            </dx:ASPxCallback>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxRoundPanel>



