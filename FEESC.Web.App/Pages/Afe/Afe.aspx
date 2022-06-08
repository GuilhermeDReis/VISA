<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="Afe.aspx.cs" Inherits="Visa.Pages.Afe.Afe" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../UserControl/Siatu/Pesquisa/UcSelecaoPessoa.ascx" TagName="UcSelecaoPessoa"
    TagPrefix="uc1" %>
<%@ Register Src="../../UserControl/Siatu/Selecao/UcLookupProcesso.ascx" TagName="UcLookupProcesso"
    TagPrefix="uc2" %>




<%@ Register Src="../../UserControl/Visa/Selecao/UcSelecaoAto.ascx" TagName="UcSelecaoAto"
    TagPrefix="uc3" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        table.bordasimples
        {
            border-collapse: collapse;
        }
        table.bordasimples tr td
        {
            border: 1px solid #777;
        }
        .style1
        {
            height: 35px;
        }
    </style>
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel8" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="1. Identificação da Empresa" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent7" runat="server">
                <div>
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Empresa solicitante (CPF/CNPJ)">
                    </dx:ASPxLabel>
                    <br />
                    <uc1:UcSelecaoPessoa ID="UcSelecaoPessoa" runat="server" />
                </div>
                <br />
                <div>
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Processo do ERP">
                    </dx:ASPxLabel>
                    <br />
                    <uc2:UcLookupProcesso ID="UcLookupProcesso" runat="server" />
                </div>
                <br />
                <div>
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Nº Licença de Funcionamento">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Data">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Nº Autorização Especial">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Data">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxTextBox ID="tbxNroLicFunc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="170px">
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe nº licença de funcionamento" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                            <td>
                                <dx:ASPxDateEdit ID="deDataLicFunc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <CalendarProperties>
                                        <HeaderStyle Spacing="1px" />
                                    </CalendarProperties>
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe a data de funcionamento" />
                                    </ValidationSettings>
                                </dx:ASPxDateEdit>
                            </td>
                            <td>
                                <dx:ASPxTextBox ID="tbxNroAutEspecial" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="170px">
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe nº autorização especial" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                            <td>
                                <dx:ASPxDateEdit ID="deDataAutEspecial" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <CalendarProperties>
                                        <HeaderStyle Spacing="1px" />
                                    </CalendarProperties>
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe a data de autorização especial" />
                                    </ValidationSettings>
                                </dx:ASPxDateEdit>
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
                <div>
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Nº Aut. Funcionamento">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Data">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Tipo de Empresa">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Classe de Produto">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxTextBox ID="tbxNroAutFunc" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe nº autorização funcionamento" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                            <td>
                                <dx:ASPxDateEdit ID="deDataAutFunc" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <CalendarProperties>
                                        <HeaderStyle Spacing="1px" />
                                    </CalendarProperties>
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe a data de autorização funcionamento" />
                                    </ValidationSettings>
                                </dx:ASPxDateEdit>
                            </td>
                            <td>
                                <dx:ASPxTextBox ID="tbxTipoEmpresa" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe o tipo de empresa" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                            <td>
                                <dx:ASPxTextBox ID="tbxClasseProduto" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                        <RequiredField IsRequired="True" ErrorText="Informe a classe de produto" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
                <div>
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" Text="Selecionar Atividades Autorizadas"
                                    Cursor="hand">
                                    <ClientSideEvents Click="function(s,e){popupAtos.Show();}" />
                                </dx:ASPxHyperLink>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <dx:ASPxGridView ID="gvAtosSelecionadas" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" KeyFieldName="Id"
                        ClientInstanceName="gvAtosSelecionadas" OnCustomCallback="gvAtosSelecionadas_CustomCallback">
                        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                            <Header ImageSpacing="5px" SortingImageSpacing="5px">
                            </Header>
                            <LoadingPanel ImageSpacing="5px">
                            </LoadingPanel>
                        </Styles>
                        <Settings ShowTitlePanel="true" />
                        <SettingsBehavior ColumnResizeMode="NextColumn" />
                        <SettingsText Title="Atividades Selecionadas" />
                        <Columns>
                            <dx:GridViewCommandColumn VisibleIndex="0" Width="70px">
                                <CustomButtons>
                                    <dx:GridViewCommandColumnCustomButton Text="Remover" ID="remover">
                                    </dx:GridViewCommandColumnCustomButton>
                                </CustomButtons>
                            </dx:GridViewCommandColumn>
                            <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="1" Width="70px">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="3">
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
                        <ClientSideEvents CustomButtonClick="function(s,e){
                            var ids = hfAtosSelecionados.Get('ids');
                            if (ids != null) {
                                ids.splice(e.visibleIndex, 1);
                            }
                            gvAtosSelecionadas.PerformCallback();
                        }" />
                    </dx:ASPxGridView>
                    <dx:ASPxHiddenField ID="hfAtosSelecionados" runat="server" ClientInstanceName="hfAtosSelecionados">
                    </dx:ASPxHiddenField>
                </div>
                <br />
                <div>
                    <dx:ASPxHyperLink Cursor="hand" ID="ASPxHyperLink3" runat="server" Text="Selecionar Responsáveis Técnicos">
                        <ClientSideEvents Click="function(s,e){popupRespTec.Show();}" />
                    </dx:ASPxHyperLink>
                    <br />
                    <br />
                    <dx:ASPxGridView ID="gvRespTecnicos" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False">
                        <Columns>
                            <dx:GridViewDataTextColumn Caption="Nome" FieldName="Pessoa.Nome" VisibleIndex="0">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Conselho Técnico" FieldName="ConselhoTecnico.Sigla"
                                VisibleIndex="1">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Nº Conselho" FieldName="NroConselho" VisibleIndex="2">
                            </dx:GridViewDataTextColumn>
                            <dx:GridViewDataTextColumn Caption="Profissão" FieldName="Profissao" VisibleIndex="3">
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
                            <ProgressBar Height="21px">
                            </ProgressBar>
                        </StylesEditors>
                    </dx:ASPxGridView>
                    <dx:ASPxHiddenField ID="hfRespTecnico" runat="server">
                    </dx:ASPxHiddenField>
                </div>
                <br />
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel7" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="2. Caracterização da Inspeção" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent6" runat="server">
                <table>
                    <tr>
                        <td colspan="4">
                            <dx:ASPxLabel ID="ASPxLabel10" runat="server" Text="Inspeção">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <dx:ASPxRadioButtonList ID="rbTipoInspecao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                ItemSpacing="10px" RepeatDirection="Horizontal" Width="100%" BackColor="White">
                                <Items>
                                    <dx:ListEditItem Text="Inicial" Value="0" />
                                    <dx:ListEditItem Text="Alterações" Value="1" />
                                    <dx:ListEditItem Text="Sistemática" Value="2" />
                                    <dx:ListEditItem Text="Emergencial" Value="3" />
                                </Items>
                                <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                    <RequiredField IsRequired="True" ErrorText="Escolha um tipo de inspeção" />
                                </ValidationSettings>
                            </dx:ASPxRadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Nº Relatório / Ano">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel12" runat="server" Text="Período">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Data do Relatório">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel14" runat="server" Text="Classe do Produto">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxTextBox ID="tbxNroRelatAno" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="170px">
                                <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                    <RequiredField IsRequired="True" ErrorText="Informe o nº do relatório e ano" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbxPeriodo" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="170px">
                                <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                    <RequiredField IsRequired="True" ErrorText="Informe o período" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="deDataRelatorio" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                <CalendarProperties>
                                    <HeaderStyle Spacing="1px" />
                                </CalendarProperties>
                                <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                    <RequiredField IsRequired="True" ErrorText="Informe a data do relatório" />
                                </ValidationSettings>
                            </dx:ASPxDateEdit>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbxClasseProdutoInsp" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Width="170px">
                                <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                                    <RequiredField IsRequired="True" ErrorText="Informe a classe de produto da inspeção" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                </table>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="3. Objetivo" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxMemo ID="memoObjetivo" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Height="100px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    Width="100%">
                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                        <RequiredField IsRequired="True" ErrorText="Informe um objetivo" />
                    </ValidationSettings>
                </dx:ASPxMemo>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="4. Pessoas Contactadas (Nome e Função)"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%" View="GroupBox">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent1" runat="server">
                <dx:ASPxMemo ID="memoPessoasContactadas" runat="server" Height="100px" Width="100%">
                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                        <RequiredField IsRequired="True" ErrorText="Informe as pessoas contactadas" />
                    </ValidationSettings>
                </dx:ASPxMemo>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel3" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="5. Relato da Situação" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent2" runat="server">
                <dx:ASPxMemo ID="memoRelatoSit" runat="server" Height="300px" Width="100%">
                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                        <RequiredField IsRequired="True" ErrorText="Informe um relato da situação" />
                    </ValidationSettings>
                </dx:ASPxMemo>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel4" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="6. Providências Tomadas" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent3" runat="server">
                <dx:ASPxMemo ID="memoProvidencias" runat="server" Height="100px" Width="100%">
                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                        <RequiredField IsRequired="True" ErrorText="Informe as providências tomadas" />
                    </ValidationSettings>
                </dx:ASPxMemo>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel5" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="7. Considerações Finais" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent4" runat="server">
                <dx:ASPxMemo ID="memoConsidFinais" runat="server" Height="100px" Width="100%">
                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                        <RequiredField IsRequired="True" ErrorText="Informe as considerações finais" />
                    </ValidationSettings>
                </dx:ASPxMemo>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel6" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="8. Conclusão da Inspeção" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox" EnableClientSideAPI="True">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent5" runat="server">
                <dx:ASPxMemo ID="memoConclusao" runat="server" Height="100px" Width="100%">
                    <ValidationSettings ValidationGroup="obrigatorios" Display="Dynamic">
                        <RequiredField IsRequired="True" ErrorText="Informe a conclusão da inspeção" />
                    </ValidationSettings>
                </dx:ASPxMemo>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <br />
    <dx:ASPxRoundPanel ID="ASPxRoundPanel9" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
        GroupBoxCaptionOffsetY="0px" HeaderText="9. Equipe" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="100%" View="GroupBox" EnableClientSideAPI="True">
        <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
        </HeaderStyle>
        <PanelCollection>
            <dx:PanelContent ID="PanelContent8" runat="server">
                <dx:ASPxHyperLink ID="ASPxHyperLink2" runat="server" Text="Selecionar fiscais" Cursor="hand">
                    <ClientSideEvents Click="function(s,e){popupFiscais.Show();}" />
                </dx:ASPxHyperLink>
                <br />
                <br />
                <dx:ASPxGridView ID="gvFiscaisSelecionados" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvFiscaisSelecionados"
                    OnCustomCallback="gvFiscaisSelecionados_CustomCallback">
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <Columns>
                        <dx:GridViewCommandColumn VisibleIndex="0" Width="70px">
                            <CustomButtons>
                                <dx:GridViewCommandColumnCustomButton Text="Remover" ID="removerFiscal">
                                </dx:GridViewCommandColumnCustomButton>
                            </CustomButtons>
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="1">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <Settings ShowTitlePanel="true" />
                    <SettingsText Title="Equipe" />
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
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <StylesEditors ButtonEditCellSpacing="0">
                    </StylesEditors>
                    <ClientSideEvents CustomButtonClick="function(s,e){
                            var ids = hfFiscaisSelecionados.Get('ids');
                            if (ids != null) {
                                ids.splice(e.visibleIndex, 1);
                            }
                            gvFiscaisSelecionados.PerformCallback();
                        }" />
                </dx:ASPxGridView>
                <dx:ASPxHiddenField ID="hfFiscaisSelecionados" runat="server" ClientInstanceName="hfFiscaisSelecionados">
                </dx:ASPxHiddenField>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <br />
    <dx:ASPxValidationSummary ID="ASPxValidationSummary1" runat="server" ValidationGroup="obrigatorios"
        HeaderText="Validações" Font-Overline="False">
    </dx:ASPxValidationSummary>
    <br />
    <div>
        <table>
            <tr>
                <td>
                    <dx:ASPxButton ID="btGravar" runat="server" Text="Gravar Autorização de Funcionamento"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" OnClick="btGravar_Click"
                        ValidationGroup="obrigatorios">
                    </dx:ASPxButton>
                </td>
                <td>
                    <dx:ASPxButton ID="btImprimir" runat="server" Text="Imprimir Relatório de Inspeção"
                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" OnClick="btImprimir_Click"
                        Visible="False">
                    </dx:ASPxButton>
                </td>
            </tr>
        </table>
        <dx:ASPxHiddenField ID="hfIdAut" runat="server">
        </dx:ASPxHiddenField>
    </div>
    <dx:ASPxPopupControl ID="popupAtos" runat="server" ClientInstanceName="popupAtos"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        HeaderText="Atividades" Width="800px" Modal="True" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server">
                <dx:ASPxGridView ID="gvAtosSelecionar" runat="server" AutoGenerateColumns="False"
                    CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                    DataSourceID="odsAtos2" Width="100%" KeyFieldName="Id" ClientInstanceName="gvAtosSelecionar">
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
                    <Columns>
                        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="50px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="8" Width="50px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="9">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="15">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    <StylesPager>
                        <PageNumber ForeColor="#3E4846">
                        </PageNumber>
                        <Summary ForeColor="#1E395B">
                        </Summary>
                    </StylesPager>
                    <Settings ShowFilterRow="True" />
                    <StylesEditors ButtonEditCellSpacing="0">
                        <ProgressBar Height="21px">
                        </ProgressBar>
                    </StylesEditors>
                </dx:ASPxGridView>
                <asp:ObjectDataSource ID="odsAtos2" runat="server" SelectMethod="RetornaAtosDeAlvaraEAtivos"
                    TypeName="FEESC.Model.BLL.Visa.AtoBLL"></asp:ObjectDataSource>
                <br />
                <table width="100%">
                    <tr>
                        <td>
                            <table>
                                <tr>
                                    <td>
                                        <dx:ASPxButton ID="btAddAtividades" runat="server" Text="Adicionar atividade(s)"
                                            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                                            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="180px"
                                            OnClick="btAddAtividades_Click">
                                        </dx:ASPxButton>
                                    </td>
                                    <td>
                                        <dx:ASPxButton ID="btFecharAtosSelecionar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                            CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                            Text="Fechar" AutoPostBack="False" UseSubmitBehavior="False" Width="150px">
                                            <ClientSideEvents Click="function(s,e){popupAtos.Hide(); gvAtosSelecionar.UnselectAllRowsOnPage();}" />
                                        </dx:ASPxButton>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupFiscais" runat="server" ClientInstanceName="popupFiscais"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" HeaderText="Fiscais" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
        Width="800px" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server">
                <dx:ASPxGridView ID="gvFiscaisSelecionar" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsFiscais"
                    KeyFieldName="Id">
                    <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                        <Header ImageSpacing="5px" SortingImageSpacing="5px">
                        </Header>
                        <LoadingPanel ImageSpacing="5px">
                        </LoadingPanel>
                    </Styles>
                    <Columns>
                        <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" Width="50px">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="Nome" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Visible="false" FieldName="Id" VisibleIndex="12">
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
                    <Settings ShowFilterRow="true" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                </dx:ASPxGridView>
                <br />
                <asp:ObjectDataSource ID="odsFiscais" runat="server" SelectMethod="RetornaFiscaisVisa"
                    TypeName="FEESC.Model.BLL.Visa.FiscalBLL"></asp:ObjectDataSource>
                <table>
                    <tr>
                        <td>
                            <dx:ASPxButton ID="btAddFiscal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                Text="Adicionar fiscal(is)" Width="170px" OnClick="btAddFiscal_Click">
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="popupRespTec" runat="server" ClientInstanceName="popupRespTec"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        EnableHotTrack="False" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter"
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="500px"
        HeaderText="Pesquisa de Responsável Técnico">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl4" runat="server">
                <div>
                    <table>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel16" runat="server" Text="CPF do Responsável Técnico" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxTextBox MaxLength="11" ID="tbxcpfresp" runat="server" Width="170px">
                                    <MaskSettings Mask="000\.000\.000-00" />
                                </dx:ASPxTextBox>
                            </td>
                            <td>
                                <dx:ASPxButton ID="btPesqRespTec" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Pesquisar" OnClick="btPesqRespTec_Click">
                                </dx:ASPxButton>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Nome" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td colspan="2">
                                <dx:ASPxLabel ID="lbNomeRespTecnico" runat="server" Text="" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel18" runat="server" Text="Conselho" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td colspan="2">
                                <dx:ASPxComboBox ID="cbxConselho" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    DataSourceID="odsConselhoTecnico" TextField="Sigla" ValueField="Id" ValueType="System.Int32">
                                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                                    </LoadingPanelImage>
                                    <LoadingPanelStyle ImageSpacing="5px">
                                    </LoadingPanelStyle>
                                    <ButtonStyle Width="13px">
                                    </ButtonStyle>
                                    <ValidationSettings ValidationGroup="val_profissao">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxComboBox>
                                <asp:ObjectDataSource ID="odsConselhoTecnico" runat="server" SelectMethod="Select"
                                    TypeName="FEESC.Model.BLL.Visa.ConselhoTecnicoBLL">
                                    <SelectParameters>
                                        <asp:Parameter DefaultValue="Sigla" Name="ASort" Type="String" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel20" runat="server" Text="Nº Conselho" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td>
                                <dx:ASPxTextBox ID="tbxNrConselho" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="100px">
                                    <ValidationSettings ValidationGroup="val_profissao">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <dx:ASPxLabel ID="ASPxLabel21" runat="server" Text="Profissão" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue">
                                </dx:ASPxLabel>
                            </td>
                            <td colspan="2">
                                <dx:ASPxTextBox ID="tbxProfissao" runat="server" Width="100%" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    NullText="Digite a profissão">
                                    <ValidationSettings ValidationGroup="val_profissao">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3" class="style1">
                                <dx:ASPxButton ID="btAddRespTec" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Text="Adicionar Responsável Técnico" Enabled="False" OnClick="btAddRespTec_Click"
                                    ValidationGroup="val_profissao">
                                </dx:ASPxButton>
                            </td>
                        </tr>
                    </table>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server">
                Sem esse controle, o DevExpressMessage aparece sem o CSS. Não Remover!
            </dx:PopupControlContentControl>
        </ContentCollection>
        <LoadingPanelStyle ImageSpacing="5px">
        </LoadingPanelStyle>
    </dx:ASPxPopupControl>
</asp:Content>
