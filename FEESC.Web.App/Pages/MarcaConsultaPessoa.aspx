<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="MarcaConsultaPessoa.aspx.cs" Inherits="Visa.Pages.MarcaConsultaPessoa" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
<asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
    <br /><hr />
    <asp:Label ID="lblPessoa" runat = "server" Text = "Digite o cpf: (somente números)" Font-Bold="true"/> 
    <br />    
    <asp:TextBox ID="txtCPF" runat ="server" Columns="15" MaxLength="11"  AutoCompleteType="Disabled"/>
    <asp:Button ID="btnPessoa" runat="server" Text="Localizar pessoa" OnClick="btnPessoa_Click" />
    <br/>
    <asp:Label ID="lblDescPessoa" runat = "server" Text = "" Font-Bold="true"/> 
    <br />
    <asp:Label ID="lblDesc" runat = "server" Text = "Selecione uma data para a consulta:" Font-Bold="true"/> 
    <br />
    <aquarium:DataViewLookup ID="lookupAgConsulta" DataTextField="DATA_AGENDA" DataValueField="ID" runat="server" DataController="AGENDA_MEDICO_CART_SAUDE" AllowCreateItems="false"/>       
    <br />
    <hr />
    <asp:Button ID="btnComfirma" runat="server" Text="Agendar" OnClick="btnComfirma_Click" />
</asp:Content>
