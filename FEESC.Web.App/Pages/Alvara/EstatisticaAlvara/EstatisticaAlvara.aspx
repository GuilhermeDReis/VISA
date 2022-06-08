<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="EstatisticaAlvara.aspx.cs" Inherits="Visa.Pages.Alvara.EstatisticaAlvara.EstatisticaAlvara" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>





<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        function customButtonAtosSelecionados(s, e) {
            if (e.buttonID == 'removerAto') {
                var idsAtos = hfAtos.Get("ids");
                var array = idsAtos.split(";");
                array.splice(e.visibleIndex, 1);

                if (array.length > 0) {
                    hfAtos.Set("ids", array.join(";"));
                } else {
                    hfAtos.Set("ids", null);
                }
                gvAtosSelecionados.PerformCallback();
            }
        }
        function customButtonPessoasSelecionadas(s, e) {
            if (e.buttonID == 'removerPessoa') {
                var idsPessoas = hfPessoas.Get("ids");
                var array = idsPessoas.split(";");
                array.splice(e.visibleIndex, 1);

                if (array.length > 0) {
                    hfPessoas.Set("ids", array.join(";"));
                } else {
                    hfPessoas.Set("ids", null);
                }
                gvPessoasPesquisadas.PerformCallback();
            }
        }
    </script>

    <dx:ASPxNavBar ID="ASPxNavBar1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%">
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <Groups>
            <dx:NavBarGroup Text="Filtros">
                <Items>
                    <dx:NavBarItem>
                        <Template>
                            <div style="background: #FAFAFA; border: solid 1px #F0F0F0;">
                                <table>
                                    <tr>
                                        <td colspan="4">
                                            <cc1:FLabel ID="FLabel3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Data de Petição">
                                            </cc1:FLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FLabel ID="FLabel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Início">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FDateEdit ID="dtPeticaoInicio" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="110px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </cc1:FDateEdit>
                                        </td>
                                        <td>
                                            &nbsp;
                                            <cc1:FLabel ID="FLabel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Fim">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FDateEdit ID="dtPeticaoFim" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="110px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </cc1:FDateEdit>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <cc1:FLabel ID="FLabel4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Data de Validade">
                                            </cc1:FLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FLabel ID="FLabel5" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Início">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FDateEdit ID="dtValidadeInicio" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="110px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </cc1:FDateEdit>
                                        </td>
                                        <td>
                                            &nbsp;
                                            <cc1:FLabel ID="FLabel6" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Fim">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FDateEdit ID="dtValidadeFim" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="110px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </cc1:FDateEdit>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <cc1:FLabel ID="FLabel7" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Data de Emissão">
                                            </cc1:FLabel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FLabel ID="FLabel8" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Início">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FDateEdit ID="dtEmissaoInicio" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="110px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </cc1:FDateEdit>
                                        </td>
                                        <td>
                                            &nbsp;
                                            <cc1:FLabel ID="FLabel9" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Fim">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FDateEdit ID="dtEmissaoFim" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Width="110px">
                                                <CalendarProperties>
                                                    <HeaderStyle Spacing="1px" />
                                                </CalendarProperties>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </cc1:FDateEdit>
                                        </td>
                                        <td>
                                            <cc1:FCheckBox ID="cbDtEmissaoNull" runat="server" CheckState="Unchecked" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Text="Apresentar alvarás sem data de emissão">
                                            </cc1:FCheckBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">
                                            <cc1:FCheckBox ID="cbVencidosSemRenov" runat="server" CheckState="Unchecked" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Text="Apresentar alvarás vencidos sem renovação">
                                            </cc1:FCheckBox>
                                        </td>
                                    </tr>
                                </table>
                                <table>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FLabel ID="FLabel10" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Bairro">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FComboBox ID="cbxBairro" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                DataSourceID="odsBairro" IncrementalFilteringMode="Contains" TextField="Descricao"
                                                ValueField="Id" ValueType="System.Int32" ClientInstanceName="cbxBairro">
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                                <LoadingPanelStyle ImageSpacing="5px">
                                                </LoadingPanelStyle>
                                                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                                </LoadingPanelImage>
                                            </cc1:FComboBox>
                                        </td>
                                        <td>
                                            <cc1:FButton ID="FButton1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Text="Limpar" AutoPostBack="False" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s,e){cbxBairro.SetSelectedIndex(-1);}" />
                                            </cc1:FButton>
                                        </td>
                                        <td>
                                            &nbsp;
                                            <cc1:FLabel ID="FLabel13" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Tipo de Processo">
                                            </cc1:FLabel>
                                        </td>
                                        <td>
                                            <cc1:FComboBox ID="cbxTipoProcesso" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                DataSourceID="odsTipoProcesso" TextField="Nome" ValueField="Id" ValueType="System.Int32"
                                                ClientInstanceName="cbxTipoProcesso">
                                                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                                </LoadingPanelImage>
                                                <LoadingPanelStyle ImageSpacing="5px">
                                                </LoadingPanelStyle>
                                                <ButtonStyle Width="13px">
                                                </ButtonStyle>
                                            </cc1:FComboBox>
                                        </td>
                                        <td>
                                            <cc1:FButton ID="FButton2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Text="Limpar" AutoPostBack="False" UseSubmitBehavior="False">
                                                <ClientSideEvents Click="function(s,e){cbxTipoProcesso.SetSelectedIndex(-1);}" />
                                            </cc1:FButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                </table>
                                <table>
                                    <tr>
                                        <td style="height: 15px">
                                            <cc1:FHyperLink ID="FHyperLink1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Selecionar Atos" Cursor="hand">
                                                <ClientSideEvents Click="function(s,e){popupAtos.Show();}" />
                                            </cc1:FHyperLink>
                                            &nbsp;&nbsp;
                                            <cc1:FHyperLink ID="FHyperLink2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Remover todos os atos" Cursor="hand">
                                                <ClientSideEvents Click="function(s,e){hfAtos.Set('ids', null); gvAtosSelecionados.PerformCallback('limpar')}" />
                                            </cc1:FHyperLink>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FHiddenField ID="hfAtos" runat="server" ClientInstanceName="hfAtos">
                                            </cc1:FHiddenField>
                                            <cc1:FGridView ID="gvAtosSelecionados" runat="server" AutoGenerateColumns="False"
                                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                                KeyFieldName="Id" Width="630px" ClientInstanceName="gvAtosSelecionados" OnCustomCallback="gvAtosSelecionados_CustomCallback">
                                                <Columns>
                                                    <dx:GridViewCommandColumn VisibleIndex="0" Width="70px" Visible="true">
                                                        <CustomButtons>
                                                            <dx:GridViewCommandColumnCustomButton Text="Remover" ID="removerAto">
                                                            </dx:GridViewCommandColumnCustomButton>
                                                        </CustomButtons>
                                                    </dx:GridViewCommandColumn>
                                                    <dx:GridViewDataTextColumn Width="70px" Caption="Código" FieldName="Codigo" VisibleIndex="1">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                                                    </dx:GridViewDataTextColumn>
                                                </Columns>
                                                <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                                                <Settings ShowTitlePanel="True" />
                                                <SettingsText Title="Atos Selecionados" />
                                                <ClientSideEvents CustomButtonClick="function(s,e){customButtonAtosSelecionados(s,e);}" />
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
                                                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                                            </cc1:FGridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FHyperLink ID="FHyperLink3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Selecionar Pessoas" Cursor="hand">
                                                <ClientSideEvents Click="function(s,e){popupPessoas.Show();}" />
                                            </cc1:FHyperLink>
                                            &nbsp;&nbsp;
                                            <cc1:FHyperLink ID="FHyperLink4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" Text="Remover todas as pessoas" Cursor="hand">
                                                <ClientSideEvents Click="function(s,e){hfPessoas.Set('ids', null); gvPessoasPesquisadas.PerformCallback('limpar');}" />
                                            </cc1:FHyperLink>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FHiddenField ID="hfPessoas" runat="server" ClientInstanceName="hfPessoas">
                                            </cc1:FHiddenField>
                                            <cc1:FGridView ID="gvPessoasPesquisadas" runat="server" AutoGenerateColumns="False"
                                                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                                KeyFieldName="Id" Width="630px" ClientInstanceName="gvPessoasPesquisadas" OnCustomCallback="gvPessoasPesquisadas_CustomCallback">
                                                <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                                                <Settings ShowTitlePanel="True" />
                                                <SettingsText Title="Pessoas" />
                                                <ClientSideEvents CustomButtonClick="function(s,e){customButtonPessoasSelecionadas(s,e);}" />
                                                <Columns>
                                                    <dx:GridViewCommandColumn Width="70px" VisibleIndex="0" Visible="true">
                                                        <CustomButtons>
                                                            <dx:GridViewCommandColumnCustomButton ID="removerPessoa" Text="Remover">
                                                            </dx:GridViewCommandColumnCustomButton>
                                                        </CustomButtons>
                                                    </dx:GridViewCommandColumn>
                                                    <dx:GridViewDataTextColumn FieldName="Nome" Caption="Pessoa" VisibleIndex="1">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Width="130px" FieldName="CpfCnpjFormatado" Caption="CPF/CNPJ"
                                                        VisibleIndex="2">
                                                    </dx:GridViewDataTextColumn>
                                                    <dx:GridViewDataTextColumn Width="100px" FieldName="Cmc" Caption="CMC" VisibleIndex="3">
                                                    </dx:GridViewDataTextColumn>
                                                </Columns>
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
                                                <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                                            </cc1:FGridView>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <cc1:FButton ID="btPesquisar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                Text="Pesquisar" OnClick="btPesquisar_Click">
                                                <ClientSideEvents Click="function(s,e){loading.Show();}" />
                                            </cc1:FButton>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </Template>
                    </dx:NavBarItem>
                </Items>
            </dx:NavBarGroup>
        </Groups>
    </dx:ASPxNavBar>
    <asp:ObjectDataSource ID="odsBairro" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.BairroBLL">
        <SelectParameters>
            <asp:Parameter DefaultValue="Descricao" Name="ASort" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="odsTipoProcesso" runat="server" SelectMethod="RetornaTiposProcessoAlvara"
        TypeName="FEESC.Model.BLL.Visa.TipoProcessoBLL"></asp:ObjectDataSource>
    <cc1:FSqlDataSource ID="sqlDataSource" runat="server">
    </cc1:FSqlDataSource>
    <br />
    <div>
        <dx:ASPxLabel ID="lbResultado" runat="server" Text="" Font-Bold="True" Font-Size="Large">
        </dx:ASPxLabel>
    </div>
    <br />
    <cc1:FButton ID="btExportExcel" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Text="Exportar para Excel" OnClick="btExportExcel_Click">
    </cc1:FButton>
    <br />
    <div>
        <cc1:FGridView ID="gvAlvaras" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" KeyFieldName="Id" Width="100%" OnCustomUnboundColumnData="gvAlvaras_CustomUnboundColumnData">
            <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                </Header>
                <LoadingPanel ImageSpacing="5px">
                </LoadingPanel>
            </Styles>
            <Columns>
                <dx:GridViewCommandColumn ShowClearFilterButton="True" VisibleIndex="0">
                </dx:GridViewCommandColumn>
                <dx:GridViewDataTextColumn VisibleIndex="1" Caption="Nrº Alvará" Width="90px" FieldName="NUMERO_EXERCICIO">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn VisibleIndex="2" Caption="CPF/CNPJ" Width="140px" FieldName="[CPF_CNPJ]"
                    UnboundType="String">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn VisibleIndex="3" Caption="CMC" Width="70px" FieldName="CMC">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn VisibleIndex="4" Caption="Nome" FieldName="NOME">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn VisibleIndex="5" Caption="Processo" Width="90px" FieldName="PROCESSO">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn VisibleIndex="6" Caption="Tipo de Processo" FieldName="TIPO_PROCESSO">
                </dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn VisibleIndex="7" Caption="Email" FieldName="EMAIL">
                </dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn VisibleIndex="7" Caption="Endereco" FieldName="ENDERECO">
                </dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn VisibleIndex="7" Caption="Telefone" FieldName="TELEFONE">
                </dx:GridViewDataTextColumn>

            </Columns>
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
            <SettingsText Title="Alvarás Sanitários" />
            <StylesPager>
                <PageNumber ForeColor="#3E4846">
                </PageNumber>
                <Summary ForeColor="#1E395B">
                </Summary>
            </StylesPager>
            <Settings ShowTitlePanel="True" ShowFilterRow="True" />
            <StylesEditors ButtonEditCellSpacing="0">
            </StylesEditors>
        </cc1:FGridView>
    </div>
    <cc1:FLoadingPanel ID="FLoadingPanel1" runat="server" ClientInstanceName="loading"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        HorizontalAlign="Center" ImageSpacing="5px" Modal="True" VerticalAlign="Middle">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </cc1:FLoadingPanel>
    <dx:ASPxGridViewExporter ID="gridViewExporter" runat="server" GridViewID="gvAlvaras">
    </dx:ASPxGridViewExporter>
    <cc1:FPopupControl ID="popupAtos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="600px" HeaderText="Selecionar Atos" ClientInstanceName="popupAtos" Modal="True"
        PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <cc1:FObjectDataSource ID="odsAtos" runat="server" SelectMethod="RetornaAtosDeAlvaraEAtivos"
                    TypeName="FEESC.Model.BLL.Visa.AtoBLL">
                </cc1:FObjectDataSource>
                <cc1:FGridView ID="gvAtosSelecionar" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Width="100%" KeyFieldName="Id" DataSourceID="odsAtos">
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                    <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                    <SettingsText Title="Atos" />
                    <Columns>
                        <dx:GridViewCommandColumn Width="50px" VisibleIndex="0" ShowSelectCheckbox="true" ShowClearFilterButton="True">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Width="100px" FieldName="Codigo" Caption="Código" Visible="true"
                            VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Descricao" Caption="Descrição" Visible="true"
                            VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                    </Columns>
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
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                </cc1:FGridView>
                <br />
                <cc1:FButton ID="btSelecAtos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Selecionar" OnClick="btSelecAtos_Click">
                </cc1:FButton>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </cc1:FPopupControl>
    <cc1:FPopupControl ID="popupPessoas" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        HeaderText="Pesquisa de Pessoas" Width="800px" ClientInstanceName="popupPessoas"
        Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                <cc1:FPanel ID="FPanel1" runat="server" Width="100%" DefaultButton="btPesquisarPessoa">
                    <PanelCollection>
                        <dx:PanelContent ID="PanelContent1" runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <cc1:FLabel ID="FLabel11" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="Nome">
                                        </cc1:FLabel>
                                    </td>
                                    <td>
                                        <cc1:FTextBox ID="tbxPesqNome" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Width="170px">
                                        </cc1:FTextBox>
                                    </td>
                                    <td>
                                        <cc1:FLabel ID="FLabel12" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="CPF/CNPJ">
                                        </cc1:FLabel>
                                    </td>
                                    <td>
                                        <cc1:FTextBox ID="tbxPesqCpfCnpj" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Width="170px">
                                        </cc1:FTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <cc1:FLabel ID="FLabel14" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" Text="CMC">
                                        </cc1:FLabel>
                                    </td>
                                    <td>
                                        <cc1:FTextBox ID="tbxPesqCmc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Width="170px">
                                        </cc1:FTextBox>
                                    </td>
                                    <td colspan="2">
                                        <cc1:FButton ID="btPesquisarPessoa" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Text="Pesquisar" OnClick="btPesquisarPessoa_Click">
                                            <ClientSideEvents Click="function(s,e){loadingPessoas.Show();}" />
                                        </cc1:FButton>
                                    </td>
                                </tr>
                            </table>
                            <cc1:FLoadingPanel ID="FLoadingPanel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" ImageSpacing="5px" HorizontalAlign="Center" ClientInstanceName="loadingPessoas"
                                Modal="True" VerticalAlign="Bottom">
                                <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                                </Image>
                            </cc1:FLoadingPanel>
                        </dx:PanelContent>
                    </PanelCollection>
                </cc1:FPanel>
                <br />
                <cc1:FGridView ID="gvPessoasPesquisar" runat="server" AutoGenerateColumns="False"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    KeyFieldName="Id" Width="100%">
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                    <Settings ShowTitlePanel="True" ShowFilterRow="True" />
                    <SettingsText Title="Pessoas" />
                    <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanelOnStatusBar>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </Images>
                    <Columns>
                        <dx:GridViewCommandColumn VisibleIndex="0" Visible="true" ShowSelectCheckbox="true"
                            Width="50px" ShowClearFilterButton="True">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Visible="true" VisibleIndex="1" FieldName="Nome" Caption="Nome">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Width="130px" Visible="true" VisibleIndex="2" FieldName="CpfCnpjFormatado"
                            Caption="CPF/CNPJ">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Width="50px" Visible="true" VisibleIndex="3" FieldName="Cmc"
                            Caption="CMC">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <ImagesFilterControl>
                        <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                        </LoadingPanel>
                    </ImagesFilterControl>
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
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
                </cc1:FGridView>
                <br />
                <cc1:FButton ID="btSelecPessoas" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Text="Selecionar" OnClick="btSelecPessoas_Click">
                </cc1:FButton>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </cc1:FPopupControl>
</asp:Content>
