<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" Codebehind="PageLogin.aspx.cs"
    Inherits="Visa.PageLogin" Title="Autenticação" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <center>        
        <asp:Login ID="Login" runat="server" FailureText="Login ou Senha incorretos" LoginButtonText="Entrar"
            PasswordLabelText="Senha:" PasswordRequiredErrorMessage="O campo senha é obrigatório"
            RememberMeText="Permanecer logado" TitleText="Autenticação de Usuários" UserNameLabelText="Usuário:"
            UserNameRequiredErrorMessage="O campo usuario é obrigatorio" BackColor="#EFF3FB"
            BorderColor="#B5C7DE" BorderPadding="4" BorderStyle="Solid" BorderWidth="1px"
            Font-Names="Verdana" Font-Size="0.8em" ForeColor="#333333" OnLoggedIn="Login_LoggedIn">
            <TitleTextStyle BackColor="#507CD1" Font-Bold="True" Font-Size="0.9em" ForeColor="White" />
            <InstructionTextStyle Font-Italic="True" ForeColor="Black" />
            <TextBoxStyle Font-Size="0.8em" Width="120px" />
            <LoginButtonStyle BackColor="White" BorderColor="#507CD1" BorderStyle="Solid" BorderWidth="1px"
                Font-Names="Verdana" Font-Size="0.8em" ForeColor="#284E98" />
        </asp:Login>
        <dx:ASPxLabel ID="lblAviso" runat="server" Text="ATENÇÃO: recomendamos o uso do navegador Mozilla Firefox ou Microsoft Edge/Internet Explorer."></dx:ASPxLabel>
     </center>
</asp:Content>
