<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="CriaFiscalizacaoProcessoLegado.aspx.cs" Inherits="Visa.Pages.Coordenacao.CriaFiscalizacaoProcessoLegado" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>










<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .linhahorizontal {
            margin: 0;
            padding: 0;
            height: 38px;
        }

            .linhahorizontal ul {
                list-style: none;
            }

            .linhahorizontal li {
                display: inline;
                padding: 0px;
                margin: 0;
                width: 215px;
                height: 20px;
            }

        .linha {
            float: left;
            width: 66px;
            height: 20px;
        }

        .botaoPesquisar {
            margin-top: 5px;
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
                <ul class="linhahorizontal">
                    <li>
                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Processo">
                        </dx:ASPxLabel>
                    </li>
                    <li>
                        <dx:ASPxTextBox ID="tbProcesso" runat="server" Height="22px" Width="215px" ClientInstanceName="tbProcesso">
                        </dx:ASPxTextBox>
                    </li>
                    <li></li>
                </ul>
                <div class="botaoPesquisar">
                    <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        Text="Pesquisar" AutoPostBack="False">
                        <ClientSideEvents Click="function(s, e) {
	gridPrincipal.PerformCallback();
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
            CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="FSqlDataSource1"
            KeyFieldName="ID" ClientInstanceName="gridPrincipal" OnDetailRowExpandedChanged="gridPrincipal_DetailRowExpandedChanged" OnCustomCallback="gridPrincipal_CustomCallback">
            <Templates>
                <DetailRow>
                    <div>
                        <table>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="lbProcFisc" runat="server" ClientInstanceName="lbProcFisc">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="lbTpProc" runat="server" ClientInstanceName="lbTpProc">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="lbAlvStatus" runat="server" ClientInstanceName="lbAlvStatus">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <dx:ASPxLabel ID="lbSitDocs" runat="server" ClientInstanceName="lbSitDocs">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />
                    <dx:ASPxLabel ID="lbAcaoDisp" runat="server" Text="Ações disponíveis para este processo"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        Font-Bold="True" ClientInstanceName="lbAcaoDisp">
                    </dx:ASPxLabel>
                    <br />
                    <cc1:FHyperLink Cursor="hand" ID="hlCriaFisc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" ForeColor="#3390E1" Text="Criar fiscalizações" ClientInstanceName="hlCriaFisc" ClientEnabled="False">
                        <ClientSideEvents Click="function(s, e) {
	cbCriaFisc.PerformCallback();
}" />
                    </cc1:FHyperLink>
                    <dx:ASPxCallback ID="cbCriaFisc" runat="server" ClientInstanceName="cbCriaFisc" OnCallback="cbCriaFisc_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	gridPrincipal.CollapseAll();
}" />
                    </dx:ASPxCallback>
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
            <SettingsText Title="Título" />
            <ClientSideEvents DetailRowExpanding="function(s,e){hfId.Set('visibleIndex', e.visibleIndex);}" EndCallback="function(s, e) {
	loading.Hide();
}" />
            <Columns>
                <dx:GridViewDataTextColumn FieldName="ID" VisibleIndex="0" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="NUMERO_ALVARA" VisibleIndex="1" Caption="Numero do Alvará" Width="120px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="TIPO_PROCESSO" VisibleIndex="2" Caption="Tipo do Processo" Width="110px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="CPF_CNPJ" VisibleIndex="3" Caption="CPF/CNPJ" Width="120px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="CMC" VisibleIndex="4" Caption="CMC" Width="55px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="NOME" VisibleIndex="5" Caption="Nome">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="PROCESSO" VisibleIndex="6" Caption="Processo" Width="100px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="DATA_VALIDADE" VisibleIndex="8" Caption="Data de Validade" Width="140px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="DATA_PETICAO" VisibleIndex="7" Caption="Data de Petição" Width="140px">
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
        <asp:ObjectDataSource ID="odsPrincipal" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL."
            OnSelecting="odsPrincipal_Selecting"></asp:ObjectDataSource>
        <cc1:FSqlDataSource ID="FSqlDataSource1" runat="server">
        </cc1:FSqlDataSource>
        <dx:ASPxHiddenField ID="hfId" runat="server" ClientInstanceName="hfId">
        </dx:ASPxHiddenField>
    </div>
</asp:Content>
