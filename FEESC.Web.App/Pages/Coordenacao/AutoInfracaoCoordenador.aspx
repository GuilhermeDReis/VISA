<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AutoInfracaoCoordenador.aspx.cs" Inherits="Visa.Pages.Coordenacao.AutoInfracaoCoodenador" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>






<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        a {
            cursor: pointer;
        }

        .rounPanel {
            margin-bottom: 15px;
        }

        #container-filtro {
            float: left;
            margin-right: 15px;
        }
    </style>
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" CssClass="rounPanel" runat="server" Width="100%" HeaderText="Filtro" Theme="Office2010Blue">
        <PanelCollection>
            <dx:PanelContent>
                <table id="container-filtro">
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="CPF/CNPJ:"></dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="txtCpfCnpj" runat="server" Width="170px"></dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Data de emissão:"></dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="txtEmissaoInicio" runat="server"></dx:ASPxDateEdit>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Até:"></dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="txtEmissaoAte" runat="server"></dx:ASPxDateEdit>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Número do auto de infração:"></dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="txtNumeroInfracao" runat="server" Width="170px"></dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxCheckBox ID="cbSemPenalidade" runat="server" CheckState="Unchecked" ClientInstanceName="cbSemPenalidade" Text="Sem auto de penalidade">
                            </dx:ASPxCheckBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <cc1:FButton ID="btPesquisar" runat="server" AutoPostBack="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Text="Pesquisar">
                                <ClientSideEvents Click="function(s, e) {
	gridAutoInfracao.PerformCallback();
}" />
                            </cc1:FButton>
                        </td>
                    </tr>
                    <%--<tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Situação:"></dx:ASPxLabel>
                        </td>
                        <td colspan="6">
                            <dx:ASPxRadioButtonList ID="rblSituacao" runat="server" RepeatColumns="3">
                                <Items>
                                    <dx:ListEditItem Text="Todos" Value="0"></dx:ListEditItem>
                                    <dx:ListEditItem Text="Em aberto" Value="1"></dx:ListEditItem>
                                    <dx:ListEditItem Text="Conclu&#237;dos" Value="2"></dx:ListEditItem>
                                </Items>
                                <Border BorderStyle="None" />
                            </dx:ASPxRadioButtonList>
                        </td>
                    </tr>--%>
                </table>
                <dx:ASPxCheckBoxList ID="chkStatus" runat="server" Height="45px" Width="101px">
                    <Items>
                        <dx:ListEditItem Text="Em aberto" Value="Em aberto" />
                        <dx:ListEditItem Text="Concluído" Value="Concluído" />
                    </Items>
                    <Border BorderStyle="None" />
                    <BorderLeft BorderStyle="Solid" />
                </dx:ASPxCheckBoxList>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>

    <dx:ASPxGridView ID="gridAutoInfracao" runat="server" AutoGenerateColumns="False"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        DataSourceID="odsAutoInfracao" Width="100%" KeyFieldName="Id"
        OnDetailRowExpandedChanged="gridAutoInfracao_DetailRowExpandedChanged"
        ClientInstanceName="gridAutoInfracao"
        OnCustomButtonCallback="gridAutoInfracao_CustomButtonCallback">
        <Templates>
            <DetailRow>
                <dx:ASPxLabel ID="obsLabel" runat="server" Text="Observação" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxMemo ID="memoObs" runat="server" Height="140px" Width="100%" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" ReadOnly="True" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                </dx:ASPxMemo>
                <br />
                <dx:ASPxLabel ID="labelEnquadra" runat="server" Text="Enquadramento Legal" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue">
                </dx:ASPxLabel>
                <dx:ASPxMemo ID="memoEnqLegal" runat="server" Height="140px" Width="100%" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" ReadOnly="True" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                </dx:ASPxMemo>
                <br />
                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Fiscal:" Theme="Office2010Blue">
                </dx:ASPxLabel>
                <dx:ASPxLabel ID="lbFiscal" runat="server" Theme="Office2010Blue">
                </dx:ASPxLabel>
                <br />
                <br />
                <dx:ASPxLabel ID="ASPxLabel8" runat="server" Font-Bold="True" Text="Ações disponíveis para este auto de infração:">
                </dx:ASPxLabel>
                <br />
                <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" EnableTheming="True" NavigateUrl="#" Text="Gerar auto de penalidade" Theme="Office2010Blue">
                    <ClientSideEvents Click="function(s, e) {
	cbAutoPenalidade.PerformCallback();
}" />
                </dx:ASPxHyperLink>
                <dx:ASPxCallback ID="cbAutoPenalidade" runat="server" ClientInstanceName="cbAutoPenalidade" OnCallback="cbAutoPenalidade_Callback">
                    <ClientSideEvents CallbackComplete="function(s, e) {
	if(e.result != '')
		window.open('../AutoPenalidadeNovo.aspx?' + e.result);
}" />
                </dx:ASPxCallback>
            </DetailRow>
        </Templates>
        <SettingsBehavior ColumnResizeMode="NextColumn" />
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
        <SettingsText Title="Conferência de Auto de Infração" />
        <ClientSideEvents DetailRowExpanding="function(s, e) {

}" />
        <Columns>
            <dx:GridViewDataTextColumn Caption="Número da infração" FieldName="NumeroInfracao"
                VisibleIndex="1" Width="135px">
                <CellStyle Wrap="True">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Origem" FieldName="Origem" VisibleIndex="4"
                Visible="False">
                <CellStyle Wrap="True">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Observação" FieldName="Observacao"
                VisibleIndex="5" Visible="False">
                <CellStyle Wrap="False">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Enquadramento" VisibleIndex="6"
                Caption="Enquadramento">
                <CellStyle Wrap="False">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn Caption="Data da infração" FieldName="DataInfracao" VisibleIndex="7"
                Width="110px">
                <PropertiesDateEdit Spacing="0">
                </PropertiesDateEdit>
                <CellStyle Wrap="True">
                </CellStyle>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="8" Visible="False">
            </dx:GridViewDataTextColumn>
            <dx:GridViewCommandColumn ShowClearFilterButton="true" Caption="Ações" VisibleIndex="0" Width="90px">
                <CustomButtons>
                    <dx:GridViewCommandColumnCustomButton ID="Concluir" Text="Concluir">
                    </dx:GridViewCommandColumnCustomButton>
                </CustomButtons>
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn Caption="Nome" FieldName="Pessoa.Nome" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="Pessoa.CpfCnpj" VisibleIndex="3" Width="135px">
            </dx:GridViewDataTextColumn>
        </Columns>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowFilterRow="True" ShowTitlePanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
    </dx:ASPxGridView>
    <asp:ObjectDataSource ID="odsAutoInfracao" runat="server" SelectMethod="RetornaAutoInfracaoPorIdFiscal"
        TypeName="FEESC.Model.BLL.Visa.AutoInfracaoBLL" OnSelecting="odsAutoInfracao_Selecting" DataObjectTypeName="FEESC.Model.CDL.Visa.AutoInfracaoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" UpdateMethod="Update">
        <SelectParameters>
            <asp:Parameter Name="idFiscal" Type="Int32" />
            <asp:Parameter Name="cpfCnpj" Type="String" />
            <asp:Parameter Name="numero" Type="Int32" />
            <asp:Parameter Name="inicio" Type="DateTime" />
            <asp:Parameter Name="fim" Type="DateTime" />
            <asp:Parameter Name="concluido" Type="Boolean" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <dx:ASPxLoadingPanel ID="loadingPanelConcluir" runat="server"
        ClientInstanceName="loadingPanelConcluir"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" ImageSpacing="5px" Modal="True">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>

