<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Visa.Default" %>

<%@ Register Src="UserControl/Generico/Menu/Menu.ascx" TagName="Menu" TagPrefix="uc1" %>
<%@ Register assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<html id="html-desktop" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>VISA - Vigilância Sanitária</title>
    <!--versão 1.1.1 -->
    <link rel="stylesheet" type="text/css" href="Scripts/Ext/resources/css/ext-all.css" />
</head>

<script type="text/javascript" src="Scripts/Ext/adapter/ext/ext-base.js"></script>

<script type="text/javascript" src="Scripts/Ext/ext-all.js"></script>

<script type="text/javascript" src="Scripts/Framework/StartMenu.js"></script>

<script type="text/javascript" src="Scripts/Framework/TaskBar.js"></script>

<script type="text/javascript" src="Scripts/Framework/Desktop.js"></script>

<script type="text/javascript" src="Scripts/Framework/App.js"></script>

<script type="text/javascript" src="Scripts/Framework/Module.js"></script>

<script type="text/javascript" src="Scripts/Framework/Web.Ext.js"></script>

<body id="body-desktop">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div id="x-desktop">
        <div id="x-desktop-top">
            <div style="float: left">
                <asp:Label ID="lblLogin" runat="server" ForeColor="White" />
                <asp:HyperLink ID="linkAlterarSenha" ForeColor="NavajoWhite" runat="server" NavigateUrl="~/AlterarSenha.aspx">Alterar Senha</asp:HyperLink>
                <asp:LoginStatus ID="LoginStatus1" runat="server" ForeColor="NavajoWhite" OnLoggedOut="LoginStatus1_LoggedOut" />
                <br />
                <asp:Label ID="lblUsuOnLine" runat="server" ForeColor="White" Text=""></asp:Label>
            </div>
            <div style="float: right">
                <asp:Label ID="lblTheme" runat="server" ForeColor="White" Text="Tema:" />
                <asp:DropDownList ID="ddlThemes" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlThemes_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
            <%--<div style="float: right;">
                <dx:ASPxHyperLink ID="ASPxHyperLink1" runat="server" 
                    Text="Sistema de Ocorrências" NavigateUrl="~/AutenticarOcorrencia.aspx" 
                    Target="_blank" ForeColor="NavajoWhite" />
                    &nbsp;
            </div>--%>
            <div style="clear: both">
            </div>
        </div>
        <div style="width: 220px; padding: 5px;">
            <uc1:Menu ID="Menu1" runat="server" />
        </div>
        <div id="x-desktop-tree" style="display: none;">
            <asp:TreeView ID="TreeViewMenu" runat="server" ForeColor="black" ExpandDepth="0">
                <HoverNodeStyle Font-Underline="True" ForeColor="White" />
                <SelectedNodeStyle Font-Underline="True" HorizontalPadding="0px" VerticalPadding="0px"
                    ForeColor="White" />
                <NodeStyle ForeColor="White" HorizontalPadding="0px" NodeSpacing="0px" VerticalPadding="0px"
                    Font-Names="Tahoma" Font-Size="12px" />
            </asp:TreeView>
        </div>
        <div style="position: absolute; bottom: 10px; right: 10px">
            <img alt="" src="Images/logo.png" />
        </div>
    </div>
    <div id="ux-taskbar">
        <div id="ux-taskbar-start">
        </div>
        <div id="ux-taskbuttons-panel">
        </div>
        <div class="x-clear">
        </div>
    </div>
    </form>
</body>
</html>
