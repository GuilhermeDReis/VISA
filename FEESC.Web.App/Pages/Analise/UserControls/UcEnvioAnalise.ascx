<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcEnvioAnalise.ascx.cs" Inherits="Visa.Pages.Analise.UserControls.UcEnvioAnalise" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../Generico/UcLogMotivo.ascx" TagName="UcLogMotivo" TagPrefix="uc1" %>




<style type="text/css">
    .dxpcLite_MetropolisBlue .dxpc-header.dxpc-withBtn,
    .dxdpLite_MetropolisBlue .dxpc-header.dxpc-withBtn {
        padding-top: 4px;
        padding-bottom: 4px;
    }

    .dxpcLite_MetropolisBlue .dxpc-header,
    .dxdpLite_MetropolisBlue .dxpc-header {
        border-bottom: 1px solid #909aa6;
        padding: 5px 0 6px 12px;
    }

    .dxpcLite_MetropolisBlue .dxpc-closeBtn,
    .dxdpLite_MetropolisBlue .dxpc-closeBtn,
    .dxpcLite_MetropolisBlue .dxpc-pinBtn,
    .dxdpLite_MetropolisBlue .dxpc-pinBtn,
    .dxpcLite_MetropolisBlue .dxpc-refreshBtn,
    .dxdpLite_MetropolisBlue .dxpc-refreshBtn,
    .dxpcLite_MetropolisBlue .dxpc-collapseBtn,
    .dxdpLite_MetropolisBlue .dxpc-collapseBtn,
    .dxpcLite_MetropolisBlue .dxpc-maximizeBtn,
    .dxdpLite_MetropolisBlue .dxpc-maximizeBtn {
        padding: 1px 6px 0 1px;
        float: right;
    }

    .dxpcLite_MetropolisBlue .dxpc-content,
    .dxdpLite_MetropolisBlue .dxpc-content {
        color: Black;
        white-space: normal;
        padding: 9px 12px 10px;
    }

    td {
        margin: 0;
        padding: 0;
    }

    .dxeBase {
        font: 12px Tahoma, Geneva, sans-serif;
    }

    .dxgvControl_MetropolisBlue,
    .dxgvDisabled_MetropolisBlue {
        border: 1px solid #8ba0bc;
        font: 11px Verdana, Geneva, sans-serif;
        background-color: #e4effa;
        color: Black;
        cursor: default;
    }

    .dxgvTable_MetropolisBlue {
        -webkit-tap-highlight-color: rgba(0,0,0,0);
    }

    .dxgvTable_MetropolisBlue {
        background-color: White;
        border-width: 0;
        border-collapse: separate !important;
        overflow: hidden;
        color: Black;
    }

    .dxgvPagerTopPanel_MetropolisBlue,
    .dxgvPagerBottomPanel_MetropolisBlue {
        background: #e4effa none;
    }
</style>

<div>
    <dx:ASPxHyperLink ID="hlAlterarSetor" runat="server" Cursor="pointer" Text="Alterar setor" Theme="MetropolisBlue" OnLoad="hlAlterarSetor_Load">
        <ClientSideEvents Click="function(s, e) {
				cbxSetoresAnalise.PerformCallback();
			popupAlteraSetor.Show();
}" />
    </dx:ASPxHyperLink>
</div>
<div>
    <dx:ASPxHyperLink ID="hlFiscais" runat="server" Cursor="pointer" Text="Adicionar/Retirar fiscal" Theme="MetropolisBlue" OnLoad="hlFiscais_Load">
        <ClientSideEvents Click="function(s, e) {
            popupFiscaisAnalise.Show();
}" />
    </dx:ASPxHyperLink>
</div>
<div>
    <dx:ASPxHyperLink ID="hlAssumirAnalise" runat="server" Cursor="pointer" Text="Assumir análise de documentação" ClientInstanceName="hlAssumirAnalise" OnLoad="hlAssumirAnalise_Load" Theme="MetropolisBlue" />
</div>
<div>
    <dx:ASPxHyperLink ID="hlEnviarParaFiscal" runat="server" Cursor="pointer" Text="Enviar análise de documentação de volta para coordenação" ClientInstanceName="hlEnviarParaFiscal" Theme="MetropolisBlue" OnLoad="hlEnviarParaFiscal_Load">
        <ClientSideEvents Click="function(s, e) {
	popupEnviaOutroFisc.Show();
}" />
    </dx:ASPxHyperLink>
</div>
<div>

    <dx:ASPxHyperLink ID="hlRetomarAnalise" Cursor="pointer" runat="server" ClientInstanceName="hlRetomarAnalise" OnLoad="hlRetomarAnalise_Load" Text="Retormar análise de documentação" Theme="MetropolisBlue" />

</div>

<dx:ASPxPopupControl ID="popupAlteraSetor" runat="server" Theme="MetropolisBlue" Width="400px" ClientInstanceName="popupAlteraSetor" HeaderText="Alterar setor" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table>
                <tr>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Setor: " Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="cbxSetoresAnalise" runat="server" Theme="MetropolisBlue" Width="300px" ClientInstanceName="cbxSetoresAnalise" DataSourceID="odsSetores" OnCallback="cbxSetoresAnalise_Callback" SelectedIndex="0" TextField="Descricao" ValueField="Id">
                        </dx:ASPxComboBox>
                        <asp:ObjectDataSource ID="odsSetores" runat="server" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaSetoresVisa" TypeName="FEESC.Model.BLL.Fluxo.SwFiscSetorBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                    </td>
                </tr>
            </table>
            <div align="center">
                <dx:ASPxButton ID="ASPxButton3" runat="server" AutoPostBack="False" Text="Alterar" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
	cbAlteraSetor.PerformCallback();
}" />
                </dx:ASPxButton>
                <dx:ASPxCallback ID="cbAlteraSetor" runat="server" ClientInstanceName="cbAlteraSetor" OnCallback="cbAlteraSetor_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	popupAlteraSetor.Hide();
    gvAnaliseSetor.PerformCallback();

	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                </dx:ASPxCallback>
            </div>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>
<dx:ASPxPopupControl ID="EncFiscSetorPopup" runat="server" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
    CssPostfix="MetropolisBlue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css"
    ClientInstanceName="EncFiscSetorPopup" HeaderText="Encaminha/Retirar fiscal do processo"
    Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Width="700px" Theme="MetropolisBlue">
    <LoadingPanelImage Url="~/App_Themes/MetropolisBlue/Web/Loading.gif">
    </LoadingPanelImage>
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table>
                <tr>
                    <%-- <td>
                                <dx:ASPxLabel ID="lbSetores0" runat="server" ClientInstanceName="lbSetores" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
                                    CssPostfix="MetropolisBlue" Text="Setores">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxComboBox ID="cbxSetoresComum" runat="server" ClientInstanceName="cbxSetoresComum"
                                    CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css" CssPostfix="MetropolisBlue"
                                    DataSourceID="odsSetoresComumUser" OnCallback="cbxSetoresComum_Callback" Spacing="0"
                                    SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css" TextField="Descricao"
                                    ValueField="Id" ValueType="System.Int32">
                                    <ClientSideEvents EndCallback="function(s, e) {
	cbxListaFisc.PerformCallback();
}"
                                        SelectedIndexChanged="function(s, e) {
	cbxListaFisc.PerformCallback();
}" />
                                    <LoadingPanelImage Url="~/App_Themes/MetropolisBlue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                </dx:ASPxComboBox>
                            </td>--%>
                    <td>
                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Fiscal:" Theme="MetropolisBlue">
                        </dx:ASPxLabel>
                    </td>
                    <td>
                        <dx:ASPxComboBox ID="cbxListaFisc" runat="server" ClientInstanceName="cbxListaFisc"
                            CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css" CssPostfix="MetropolisBlue"
                            DataSourceID="odsFiscalSetor" OnCallback="cbxListaFisc_Callback" Spacing="0"
                            SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css" TextField="Fiscal"
                            ValueField="Id" ValueType="System.Int32" Width="300px" Theme="MetropolisBlue">
                            <LoadingPanelImage Url="~/App_Themes/MetropolisBlue/Editors/Loading.gif">
                            </LoadingPanelImage>
                            <LoadingPanelStyle ImageSpacing="5px">
                            </LoadingPanelStyle>
                            <ButtonStyle Width="13px">
                            </ButtonStyle>
                            <ValidationSettings Display="Dynamic" ValidationGroup="groupEnc">
                                <RequiredField IsRequired="True" />
                            </ValidationSettings>
                        </dx:ASPxComboBox>
                    </td>
                    <td>
                        <dx:ASPxButton ID="btnAddFiscal" runat="server" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
                            CssPostfix="MetropolisBlue" SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css"
                            Text="Adicionar" ValidationGroup="groupEnc" AutoPostBack="False" Theme="MetropolisBlue">
                            <ClientSideEvents Click="function(s, e) {
	cbEncFiscSet.PerformCallback();
}" />
                        </dx:ASPxButton>
                    </td>
                </tr>
            </table>
            <asp:ObjectDataSource ID="odsFiscalSetor" runat="server" OnSelecting="odsFiscalSetor_Selecting"
                SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                <SelectParameters>
                    <asp:Parameter Name="idSetor" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <dx:ASPxCallback ID="cbEncFiscSet" runat="server" ClientInstanceName="cbEncFiscSet"
                OnCallback="cbEncFiscSet_Callback">
                <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != &quot;error&quot;)
		gvListaFiscalSet.PerformCallback();
	
	if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
	
}" />
            </dx:ASPxCallback>
            <br />
            <dx:ASPxGridView ID="gvListaFiscalSet" runat="server" AutoGenerateColumns="False"
                ClientInstanceName="gvListaFiscalSet" CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css"
                CssPostfix="MetropolisBlue" OnCustomCallback="gvListaFiscalSet_CustomCallback"
                Width="100%" DataSourceID="odsFiscProc" KeyFieldName="Id" Theme="MetropolisBlue">
                <Columns>
                    <dx:GridViewDataTextColumn Caption="Fiscal.Id" FieldName="Fiscal.Id" Name="Fiscal.Id"
                        Visible="False" VisibleIndex="0">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewCommandColumn ShowDeleteButton="true" VisibleIndex="1" Width="60px">
                        <%--<DeleteButton Visible="True">
                                </DeleteButton>--%>
                    </dx:GridViewCommandColumn>
                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="Fiscal.Usuario.Nome" VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                </Columns>
                <Images SpriteCssFilePath="~/App_Themes/MetropolisBlue/{0}/sprite.css">
                    <LoadingPanelOnStatusBar Url="~/App_Themes/MetropolisBlue/GridView/Loading.gif">
                    </LoadingPanelOnStatusBar>
                    <LoadingPanel Url="~/App_Themes/MetropolisBlue/GridView/Loading.gif">
                    </LoadingPanel>
                </Images>
                <ImagesFilterControl>
                    <LoadingPanel Url="~/App_Themes/MetropolisBlue/GridView/Loading.gif">
                    </LoadingPanel>
                </ImagesFilterControl>
                <Styles CssFilePath="~/App_Themes/MetropolisBlue/{0}/styles.css" CssPostfix="MetropolisBlue">
                    <Header ImageSpacing="5px" SortingImageSpacing="5px">
                    </Header>
                    <LoadingPanel ImageSpacing="5px">
                    </LoadingPanel>
                </Styles>
                <StylesPager>
                    <PageNumber ForeColor="#3E4846">
                    </PageNumber>
                    <Summary ForeColor="#1E395B">
                    </Summary>
                </StylesPager>
                <StylesEditors ButtonEditCellSpacing="0">
                    <ProgressBar Height="21px">
                    </ProgressBar>
                </StylesEditors>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsFiscProc" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAnaliseDocFiscalCDL"
                OnSelecting="odsFiscProc_Selecting" SelectMethod="RetornaListaPorAnaliseSetor"
                DeleteMethod="Delete" TypeName="FEESC.Model.BLL.Visa.VsAnaliseDocFiscalBLL" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idAnaliseSetor" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </dx:PopupControlContentControl>
    </ContentCollection>
    <ClientSideEvents Closing="function(s, e) {
		gvAnaliseSetor.PerformCallback();
}" />
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
</dx:ASPxPopupControl>


<dx:ASPxPopupControl ID="popupEnviaOutroFisc" runat="server" HeaderText="Enviar para outro fiscal" Theme="MetropolisBlue" Width="400px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ClientInstanceName="popupEnviaOutroFisc">
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <table width="100%">
                <tr>
                    <td>
                        <dx:ASPxComboBox ID="cbEnvioFiscal" runat="server" Caption="Fiscal" Theme="MetropolisBlue" Width="100%" ClientInstanceName="cbEnvioFiscal" DataSourceID="odsEnvioFiscal" TextField="Fiscal.Usuario.Nome" ValueField="Fiscal.Id" SelectedIndex="0">
                            <ClearButton DisplayMode="Never">
                            </ClearButton>
                            <CaptionSettings VerticalAlign="Middle" />
                        </dx:ASPxComboBox>
                    </td>
                </tr>

                <tr align="center">
                    <td>
                        <dx:ASPxButton ID="btnEnviaParaOutroFisc" runat="server" Text="Enviar" AutoPostBack="False" Theme="MetropolisBlue" ClientInstanceName="btnEnviaParaOutroFisc" OnLoad="btnEnviaParaOutroFisc_Load"></dx:ASPxButton>
                        <asp:ObjectDataSource ID="odsEnvioFiscal" runat="server" DataObjectTypeName="FEESC.Model.CDL.Fluxo.SwFiscFiscalSetorCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsEnvioFiscal_Selecting" SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter Name="idSetor" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </td>
                </tr>
            </table>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>



<dx:ASPxPopupControl ID="popupFiscaisAnalise" runat="server" HeaderText="Fiscais" Theme="MetropolisBlue" Width="500px" ClientInstanceName="popupFiscaisAnalise" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
    <ClientSideEvents PopUp="function(s, e) {
	cbpAtulizaFiscais.PerformCallback();
}" />
    <ContentCollection>
        <dx:PopupControlContentControl runat="server">
            <dx:ASPxCallbackPanel ID="cbpAtulizaFiscais" runat="server" ClientInstanceName="cbpAtulizaFiscais" OnCallback="cbpAtulizaFiscais_Callback" Width="100%" Theme="MetropolisBlue">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxCheckBoxList ID="cblListaFiscais" runat="server" EnableTheming="True" RepeatColumns="3" Theme="MetropolisBlue" ValueType="System.Int32" Width="100%" ClientInstanceName="cblListaFiscais" DataSourceID="odsFiscaisAnalise" TextField="Fiscal.Usuario.Nome" ValueField="Fiscal.Id">
                            <ClientSideEvents SelectedIndexChanged="function(s, e) {
	btnSalvarFiscais.SetVisible(true);
}" />
                        </dx:ASPxCheckBoxList>
                        <div align="center">
                            <br />
                            <dx:ASPxButton ID="btnSalvarFiscais" runat="server" Text="Salvar" AutoPostBack="False" ClientVisible="False" EnableTheming="True" Theme="MetropolisBlue" ClientInstanceName="btnSalvarFiscais">
                                <ClientSideEvents Click="function(s, e) {
	cbSalvarFiscais.PerformCallback();
}" />
                            </dx:ASPxButton>
                            <dx:ASPxCallback ID="cbSalvarFiscais" runat="server" ClientInstanceName="cbSalvarFiscais" OnCallback="cbSalvarFiscais_Callback">
                                <ClientSideEvents CallbackComplete="function(s, e) {
          popupFiscaisAnalise.Hide();
          cbConteudoPag.PerformCallback();

          if(s.cpMensagemErro != null)
        ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',300,'erro');
          else if(s.cpMensagem != null)	
        ApresentarMensagemPopup(s.cpMensagem,'Mensagem',300,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;

}" />
                            </dx:ASPxCallback>
                            <asp:ObjectDataSource ID="odsFiscaisAnalise" runat="server" OnSelecting="odsFiscalSetor_Selecting" SelectMethod="RetornaFiscalSetor" TypeName="FEESC.Model.BLL.Fluxo.SwFiscFiscalSetorBLL">
                                <SelectParameters>
                                    <asp:Parameter Name="idSetor" Type="Int32" />
                                </SelectParameters>
                            </asp:ObjectDataSource>
                        </div>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxCallbackPanel>
        </dx:PopupControlContentControl>
    </ContentCollection>
</dx:ASPxPopupControl>




