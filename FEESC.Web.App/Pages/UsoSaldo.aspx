<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="UsoSaldo.aspx.cs" Inherits="Visa.Pages.UsoSaldo" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        ul
        {
            padding-top: 15px;
        }
        li
        {
            padding-bottom: 10px;
        }
    </style>
    <asp:MultiView ID="MultiView1" ActiveViewIndex="0" runat="server">
        <asp:View ID="ViewOperacao" runat="server">
            <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="O requerente fez uma solicitação para utilizar o saldo para reduzir o valor da taxa
        do alvará.">
            </dx:ASPxLabel>
            <ul>
                <li>
                    <dx:ASPxLabel ID="ASPxLabelx" runat="server" Text="Saldo do requerente: ">
                    </dx:ASPxLabel>
                    <dx:ASPxLabel ID="lblSaldo" runat="server" Text="R$99999">
                    </dx:ASPxLabel>
                </li>
                <li>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Situação">
                    </dx:ASPxLabel>
                    <dx:ASPxComboBox ID="comboSituacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                        <Items>
                            <dx:ListEditItem Text="Pendente" Value="0" />
                            <dx:ListEditItem Text="Aprovado" Value="1" />
                            <dx:ListEditItem Text="Reprovado" Value="2" />
                        </Items>
                        <ButtonStyle Width="13px">
                        </ButtonStyle>
                        <LoadingPanelStyle ImageSpacing="5px">
                        </LoadingPanelStyle>
                        <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                        </LoadingPanelImage>
                    </dx:ASPxComboBox>
                </li>
                <li>
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Parecer">
                    </dx:ASPxLabel>
                    <dx:ASPxMemo ID="memoParecer" runat="server" Height="71px" Width="500px">
                    </dx:ASPxMemo>
                </li>
                <li>
                    <dx:ASPxButton ID="btGalvar" runat="server" Text="Gravar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                        OnClick="btGalvar_Click">
                    </dx:ASPxButton>
                </li>
            </ul>
        </asp:View>
        <asp:View ID="ViewResultado" runat="server">
            <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Processo concluído." Font-Size="Medium" Font-Bold="true">
            </dx:ASPxLabel>
            <br />
            <dx:ASPxLabel ID="lblResultado" runat="server" Text="ASPxLabel" 
                Font-Size="Medium">
            </dx:ASPxLabel>
        </asp:View>
    </asp:MultiView>
</asp:Content>
