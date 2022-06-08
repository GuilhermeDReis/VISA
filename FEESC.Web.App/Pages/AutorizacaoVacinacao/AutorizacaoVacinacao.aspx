<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AutorizacaoVacinacao.aspx.cs" Inherits="Visa.Pages.AutorizacaoVacinacao.AutorizacaoVacinacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="../../UserControl/Siatu/Pesquisa/UcPesquisaPessoa.ascx" TagName="UcPesquisaPessoa"
    TagPrefix="uc1" %>
<%@ Register Src="../../UserControl/Siatu/Pesquisa/UcSelecaoPessoa.ascx" TagName="UcSelecaoPessoa"
    TagPrefix="uc2" %>

<%@ Register Src="../../UserControl/Generico/Download/UcReportToPDF.ascx" TagName="UcReportToPDF"
    TagPrefix="uc3" %>
<%@ Register Src="../../UserControl/Siatu/Selecao/UcLookupProcesso.ascx" TagName="UcLookupProcesso"
    TagPrefix="uc4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        #form
        {
            padding-top: 15px;
        }
        #form li
        {
            padding-bottom: 15px;
        }
        #comandos li
        {
            float: left;
            padding-right: 15px;
        }
    </style>
    <ul id="form">
        <li>
            <dx:ASPxCheckBox ID="chkRequerenteOutraCidade" runat="server" 
                Text="O requerente é de outra cidade" AutoPostBack="True" 
                oncheckedchanged="chkRequerenteOutraCidade_CheckedChanged">
            </dx:ASPxCheckBox>
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Empresa que irá realizar a vacinação (CPF/CNPJ)">
            </dx:ASPxLabel>
            <br />
            <uc2:UcSelecaoPessoa ID="UcSelecaoPessoa" runat="server" />
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Processo do ERP">
            </dx:ASPxLabel>
            <br />
            <uc4:UcLookupProcesso ID="UcLookupProcesso1" runat="server" />
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Endereço onde será realizada a vacinação">
            </dx:ASPxLabel>
            <dx:ASPxTextBox ID="txtEnderecoVacinacao" runat="server" Width="600px" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            </dx:ASPxTextBox>
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Data da vacinação (mantenha a tecla CTRL pressionada para selecionar mais de uma data)">
            </dx:ASPxLabel>
            <div id="calendario" style="padding: 10px;">
                <dx:ASPxCalendar ID="dtVacinacao" runat="server" ClearButtonText="Limpar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" EnableMultiSelect="True" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    TodayButtonText="Hoje">
                    <LoadingPanelStyle ImageSpacing="5px">
                    </LoadingPanelStyle>
                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                    </LoadingPanelImage>
                    <HeaderStyle Spacing="1px" />
                </dx:ASPxCalendar>
            </div>
        </li>
        <li id="listaResponsaveisTecnicos" runat="server" visible="false">
            <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Relação dos responsáveis técnicos do alvará do requerente">
            </dx:ASPxLabel>
            <dx:ASPxMemo ID="memoRelacaoResponsaveisTecnicos" runat="server" Height="71px" Width="600px"
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            </dx:ASPxMemo>
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Relação dos funcionários que realizarão a vacinação">
            </dx:ASPxLabel>
            <dx:ASPxMemo ID="memoRelacaoFuncionarios" runat="server" Height="71px" Width="600px"
                CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
                SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            </dx:ASPxMemo>
        </li>
        <li>
            <ul id="comandos">
                <li>
                    <dx:ASPxButton ID="btGravar" runat="server" Text="Gravar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        OnClick="btGravar_Click">
                    </dx:ASPxButton>
                </li>
                <li>
                    <dx:ASPxButton ID="btImprimir" runat="server" Text="Imprimir" Enabled="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" OnClick="btImprimir_Click" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                    </dx:ASPxButton>
                </li>
            </ul>
            <dx:ASPxPopupControl ID="ASPxPopupControl1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" EnableHotTrack="False" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                </LoadingPanelImage>
                <ContentCollection>
                    <dx:PopupControlContentControl runat="server">
                        Sem esse controle, o DevExpressMessage aparece sem o CSS. Não Remover!</dx:PopupControlContentControl>
                </ContentCollection>
                <LoadingPanelStyle ImageSpacing="5px">
                </LoadingPanelStyle>
            </dx:ASPxPopupControl>
        </li>
    </ul>
</asp:Content>
