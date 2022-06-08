<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="ReceitaLiberacaoMedicoRede2.aspx.cs" Inherits="Visa.Pages.ReceitaLiberacaoMedicoRede2" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Src="../UserControl/Visa/Selecao/UcLookupPostoSaude.ascx" TagName="UcLookupPostoSaude"
    TagPrefix="uc1" %>
<%@ Register Src="../UserControl/Visa/Selecao/UcLookupPostoSaudeColaborador.ascx"
    TagName="UcLookupPostoSaudeColaborador" TagPrefix="uc2" %>
<%@ Register Src="../UserControl/Visa/Selecao/UcLookupReceitaTipo.ascx" TagName="UcLookupReceitaTipo"
    TagPrefix="uc3" %>
<%@ Register Src="../UserControl/Visa/Selecao/UcSelecaoLiberacaoReceitaTipo.ascx"
    TagName="UcSelecaoLiberacaoReceitaTipo" TagPrefix="uc4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        li
        {
            padding-bottom: 10px;
        }
        #comandos li
        {
            float: left;
            padding-right: 10px;
        }
    </style>
    <div style="max-width: 800px;">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
            GroupBoxCaptionOffsetY="-19px" HeaderText="Identificação da unidade de saúde"
            SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" Width="100%">
            <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
            <HeaderStyle>
                <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
            </HeaderStyle>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <ul>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Unidade de Saúde">
                            </dx:ASPxLabel>
                            <br />
                            <uc1:UcLookupPostoSaude ID="UcLookupPostoSaude" runat="server" />
                        </li>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Médico">
                            </dx:ASPxLabel>
                            <br />
                            <uc2:UcLookupPostoSaudeColaborador ID="UcLookupPostoSaudeColaboradorMedico" runat="server" />
                        </li>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Responsável que está retirando a autorização">
                            </dx:ASPxLabel>
                            <br />
                            <uc2:UcLookupPostoSaudeColaborador ID="UcLookupPostoSaudeColaboradorResponsavel"
                                runat="server" />
                            <br />
                        </li>
                    </ul>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
        <br />
        <dx:ASPxRoundPanel ID="ASPxRoundPanel2" runat="server" Width="100%" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
            CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
            GroupBoxCaptionOffsetY="-19px" HeaderText="Dados da emissão" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
            <HeaderStyle>
                <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
            </HeaderStyle>
            <PanelCollection>
                <dx:PanelContent runat="server">
                    <ul>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Tipo da receita">
                            </dx:ASPxLabel>
                            <br />
                            <uc3:UcLookupReceitaTipo ID="UcLookupReceitaTipo" runat="server" />
                        </li>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Numeração inicial">
                            </dx:ASPxLabel>
                            <dx:ASPxTextBox ID="txtNumeracaoInicial" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                <MaskSettings Mask="&lt;0..9999999&gt;" IncludeLiterals="None" />
                            </dx:ASPxTextBox>
                        </li>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Quantidade de folhas">
                            </dx:ASPxLabel>
                            <dx:ASPxTextBox ID="txtQtdFolhas" runat="server" Width="170px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                <MaskSettings Mask="&lt;0..9999999&gt;" />
                            </dx:ASPxTextBox>
                        </li>
                        <li>
                            <dx:ASPxButton ID="btAdicionar" runat="server" Text="Adicionar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                OnClick="btAdicionar_Click">
                            </dx:ASPxButton>
                        </li>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Tipos de Receita Adicionados">
                            </dx:ASPxLabel>
                            <uc4:UcSelecaoLiberacaoReceitaTipo ID="UcSelecaoLiberacaoReceitaTipo" runat="server" />
                        </li>
                        <li>
                            <dx:ASPxButton ID="btRemover" runat="server" Text="Remover tipo selecionado..." CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                OnClick="btRemover_Click" Width="205px">
                            </dx:ASPxButton>
                        </li>
                        <li>
                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Observações">
                            </dx:ASPxLabel>
                            <dx:ASPxMemo ID="memoObservacoes" runat="server" Height="100px" Width="100%">
                            </dx:ASPxMemo>
                        </li>
                        <li>
                            <ul id="comandos">
                                <li>
                                    <dx:ASPxButton ID="btSalvar" runat="server" Text="Salvar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                        CssPostfix="Office2010Blue" OnClick="btSalvar_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                    </dx:ASPxButton>
                                </li>
                                <li>
                                    <dx:ASPxButton ID="btImprimir" runat="server" Text="Imprimir" 
                                        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
                                        CssPostfix="Office2010Blue" 
                                        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
                                        OnClick="btImprimir_Click">
                                    </dx:ASPxButton>
                                </li>
                            </ul>
                        </li>
                    </ul>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
    </div>
</asp:Content>
