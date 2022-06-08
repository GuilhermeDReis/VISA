<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ConferenciaAutoIntimacao.aspx.cs" Inherits="Visa.Pages.Fiscalizacao.ConferenciaAutoIntimacao" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>










<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .linhahorizontal
        {
            margin: 0;
            padding: 0;
            height: 38px;
        }
        .linhahorizontal ul
        {
            list-style: none;
        }
        .linhahorizontal li
        {
            display: inline;
            padding: 0px;
            margin: 0;
            width: 215px;
            height: 20px;
        }
        .linha
        {
            float: left;
            width: 66px;
            height: 20px;
        }
        .botaoPesquisar
        {
            margin-top: 5px;
        }
            
        a
        {
            cursor: pointer;
        }
    </style>
    
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" 
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%" 
        HeaderText="Filtros">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
            <dx:ASPxCheckBox ID="checkAtrasados" runat="server" Text="Somente atrasados" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            </dx:ASPxCheckBox>
            <br />
                <div class="botaoPesquisar">
                    <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Pesquisar" OnClick="btPesquisar_Click">
                        <ClientSideEvents Click="function(s, e) {
	loading.Show();
}" />
                    </cc1:FButton>
                </div>
                <dx:ASPxLoadingPanel ID="loading" runat="server" ClientInstanceName="loading" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" HorizontalAlign="Center" ImageSpacing="5px" Modal="True"
                    VerticalAlign="Middle">
                    <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                    </Image>
                </dx:ASPxLoadingPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <div>
        <dx:ASPxGridView ID="gridPrincipal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsPrincipal"
            KeyFieldName="Id" ClientInstanceName="gridPrincipal" 
            OnDetailRowExpandedChanged="gridPrincipal_DetailRowExpandedChanged" 
            oncustomcallback="gridPrincipal_CustomCallback">
            <Templates>
                <DetailRow>
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Observação" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxMemo ID="memoObs" runat="server" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue" Height="140px" ReadOnly="True" 
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%">
                    </dx:ASPxMemo>
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Autuado: " 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                    <dx:ASPxLabel ID="lbNomePessoa" runat="server" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="CPF/CNPJ: " 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                    <dx:ASPxLabel ID="lbCpf" runat="server" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
                    </dx:ASPxLabel>
                    <br />
                    <br />
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue" Font-Bold="True" 
                        Text="Ações disponíveis para este auto de intimação">
                    </dx:ASPxLabel>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="acaoExigencias" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" 
                        Text="Visualizar exigências" ClientInstanceName="acaoExigencias">
                        <ClientSideEvents Click="function(s, e) {
	GridExigencias.PerformCallback();	
	PopupExigencias.Show();	
}" />
                    </cc1:FHyperLink>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="acaoIrregularidades" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" 
                        Text="Visualizar irregularidades" 
                        ClientInstanceName="acaoIrregularidades">
                        <ClientSideEvents Click="function(s, e) {
	GridIrregularidades.PerformCallback();
	PopupIrregularidades.Show();
}" />
                    </cc1:FHyperLink>
                    <br />
                    <dx:ASPxHyperLink ID="acaoConcluir" runat="server" Text="Concluir" 
                        ClientInstanceName="acaoConcluir" 
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue" Cursor="hand" ForeColor="#3390E1" >
                        <ClientSideEvents Click="function(s, e) {
	callback1.PerformCallback();
}" />
                    </dx:ASPxHyperLink>
                    <br />
                </DetailRow>
                <TitlePanel>
                    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" EnableHotTrack="False" HeaderText="Aviso" Modal="True"
                        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Width="302px">
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                        </LoadingPanelImage>
                        <ContentCollection>
                            <dx:PopupControlContentControl runat="server">
                                <dx:ASPxLabel ID="ASPxLabelAviso" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Text="ASPxLabel">
                                </dx:ASPxLabel>
                            </dx:PopupControlContentControl>
                        </ContentCollection>
                        <LoadingPanelStyle ImageSpacing="5px">
                        </LoadingPanelStyle>
                    </dx:ASPxPopupControl>
                    <dx:ASPxLabel ID="lbTitulo" runat="server" Text="Título" OnInit="lbTitulo_Init">
                    </dx:ASPxLabel>
                </TitlePanel>
            </Templates>
            <SettingsBehavior AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" ColumnResizeMode="NextColumn" />
            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                </Header>
                <LoadingPanel ImageSpacing="5px">
                </LoadingPanel>
            </Styles>
            <ImagesFilterControl>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </ImagesFilterControl>
            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanelOnStatusBar>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </Images>
            <SettingsText Title="Conferência de Autos de Intimação" />
            <ClientSideEvents DetailRowExpanding="function(s,e){hfId.Set('visibleIndex', e.visibleIndex);}" />
            <Columns>
                <dx:GridViewDataTextColumn FieldName="NumeroIntimacao" VisibleIndex="0" 
                    Caption="Número da intimação" Width="140px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Origem" VisibleIndex="1" Caption="Origem" 
                    Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataDateColumn Caption="Data da intimação" 
                    FieldName="DataIntimacao" VisibleIndex="2" Width="120px">
                    <PropertiesDateEdit Spacing="0">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataDateColumn Caption="Data de retorno" FieldName="DataRetorno" 
                    VisibleIndex="3" Width="120px">
                    <PropertiesDateEdit Spacing="0">
                    </PropertiesDateEdit>
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao" 
                    VisibleIndex="4">
                    <CellStyle Wrap="False">
                    </CellStyle>
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="5">
                </dx:GridViewDataTextColumn>
            </Columns>
            <StylesPager>
                <PageNumber ForeColor="#3E4846">
                </PageNumber>
                <Summary ForeColor="#1E395B">
                </Summary>
            </StylesPager>
            <Settings ShowTitlePanel="True" ShowFilterRow="True" />
            <StylesEditors ButtonEditCellSpacing="0">
                <ProgressBar Height="21px">
                </ProgressBar>
            </StylesEditors>
            <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="odsPrincipal" runat="server" 
            SelectMethod="RetornaAutoIntimacaoPorIdFiscal" TypeName="FEESC.Model.BLL.Visa.AutoIntimacaoBLL"
            OnSelecting="odsPrincipal_Selecting">
            <SelectParameters>
                <asp:Parameter Name="idFiscal" Type="Int32" />
                <asp:Parameter Name="somenteAtrasados" Type="Boolean" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <dx:ASPxHiddenField ID="hfId" runat="server" ClientInstanceName="hfId">
        </dx:ASPxHiddenField>
        <dx:ASPxCallback ID="callback1" runat="server" ClientInstanceName="callback1" 
            oncallback="callback1_Callback">
            <ClientSideEvents CallbackComplete="function(s, e) {
	gridPrincipal.PerformCallback();
}" />
        </dx:ASPxCallback>
        <dx:ASPxPopupControl ID="popupExigencias" runat="server" 
            ClientInstanceName="PopupExigencias" 
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue" EnableHotTrack="False" 
            PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" 
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
            HeaderText="Exigências" Modal="True" Width="600px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentCollection>
<dx:PopupControlContentControl runat="server">
                <dx:ASPxGridView ID="gridExigencias" runat="server" AutoGenerateColumns="False" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" DataSourceID="odsExigencias" KeyFieldName="Id" 
                    Width="100%" ClientInstanceName="GridExigencias" 
                    OnCustomCallback="gridExigencias_CustomCallback">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Ordem" VisibleIndex="0" Visible="False">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Descricao" VisibleIndex="3" 
                            Caption="Descrição">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn FieldName="PrazoImediato" VisibleIndex="1" 
                            Caption="Prazo imediato" Width="70px">
                        </dx:GridViewDataCheckColumn>
                        <dx:GridViewDataTextColumn FieldName="PrazoDias" VisibleIndex="2" 
                            Caption="Prazo de dias" Width="70px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="4" Visible="False">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Exigências" />
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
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
                    </StylesEditors>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsExigencias" runat="server" SelectMethod="SelectByIdIntimacao" 
                    TypeName="FEESC.Model.BLL.Visa.AutoIntimacaoExigenciaBLL" 
                    OnSelecting="odsExigencias_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="idIntimacao" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
                </dx:PopupControlContentControl>
</ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
        </dx:ASPxPopupControl>
        <dx:ASPxPopupControl ID="popupIrregularidades" runat="server" 
            ClientInstanceName="PopupIrregularidades" 
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
            CssPostfix="Office2010Blue" EnableHotTrack="False" 
            PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" 
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
            HeaderText="Irregularidades" Modal="True" Width="600px">
            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
            </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                <dx:ASPxGridView ID="gridIrregularidades" runat="server" AutoGenerateColumns="False" 
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                    CssPostfix="Office2010Blue" DataSourceID="odsIrregularidades" 
                    KeyFieldName="Id" Width="100%" ClientInstanceName="GridIrregularidades" 
                    OnCustomCallback="gridIrregularidades_CustomCallback">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Descricao" VisibleIndex="0" 
                            Caption="Descrição">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="1" Visible="False">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Settings ShowTitlePanel="True" />
                    <SettingsText Title="Irregularidades" />
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                        CssPostfix="Office2010Blue">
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
                    </StylesEditors>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsIrregularidades" runat="server" 
                    SelectMethod="SelectIrregularidadeByIdIntimacao" 
                    TypeName="FEESC.Model.BLL.Visa.AutoIntimacaoIrregularidadeBLL" 
                    OnSelecting="odsIrregularidades_Selecting">
                    <SelectParameters>
                        <asp:Parameter Name="idIntimacao" Type="Int32" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </dx:PopupControlContentControl>
        </ContentCollection>
            <LoadingPanelStyle ImageSpacing="5px">
            </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    </div>
</asp:Content>
