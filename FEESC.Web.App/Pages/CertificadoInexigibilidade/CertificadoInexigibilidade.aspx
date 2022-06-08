<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="CertificadoInexigibilidade.aspx.cs" Inherits="Visa.Pages.CertificadoInexigibilidade.CertificadoInexigibilidade" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ Register Src="../../UserControl/Siatu/Pesquisa/UcSelecaoPessoa.ascx" TagName="UcSelecaoPessoa"
    TagPrefix="uc1" %>
<%@ Register Src="../../UserControl/Siatu/Selecao/UcLookupProcesso.ascx" TagName="UcLookupProcesso"
    TagPrefix="uc2" %>
<%@ Register Src="../../UserControl/Visa/Selecao/UcLookupSelecaoAlvara.ascx" TagName="UcLookupSelecaoAlvara"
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
            <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Tipo do Certificado de Inexigibilidade">
            </dx:ASPxLabel>
            <dx:ASPxRadioButtonList ID="rbTipoCertificado" runat="server" RepeatColumns="2" SelectedIndex="0"
                AutoPostBack="True" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                CssPostfix="Office2010Blue" OnValueChanged="rbTipoCertificado_ValueChanged" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <Items>
                    <dx:ListEditItem Text="Empresa não possui CNAE relacionado a Vigilância Sanitária"
                        Value="0" Selected="True" />
                    <dx:ListEditItem Text="Empresa trabalha em local já licenciado" Value="1" />
                </Items>
            </dx:ASPxRadioButtonList>
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Empresa solicitante (CPF/CNPJ)">
            </dx:ASPxLabel>
            <br />
            <uc1:UcSelecaoPessoa ID="UcSelecaoPessoa1" runat="server" />
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Processo do ERP">
            </dx:ASPxLabel>
            <br />
            <uc2:UcLookupProcesso ID="UcLookupProcesso1" runat="server" Visible="True" />
        </li>
        <li>
            <dx:ASPxLabel ID="ASPxLabelEmpAt" runat="server" Text="Empresa atuante" Visible="False">
            </dx:ASPxLabel>
            <br />
            <uc1:UcSelecaoPessoa ID="UcSelecaoPessoaAtuante" runat="server" Visible="False" />
            <br />
            <br />
            <dx:ASPxLabel ID="ASPxLabelAlvara" runat="server" Text="Alvará da empresa atuante" Visible="False">
            </dx:ASPxLabel>
            <br />
            <uc4:UcLookupSelecaoAlvara ID="UcLookupSelecaoAlvara1" runat="server" Visible="False" />
        </li>
        <li>
            <ul id="comandos">
                <li>
                    <dx:ASPxButton ID="btGravar" runat="server" Text="Gravar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        OnClick="btGravar_Click">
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
