<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" Codebehind="ControleAgendaMedico.aspx.cs"
    Inherits="Visa.Pages.ControleAgendaMedico" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblDescricao" runat="server" Text="Digite ou selecione uma data:"
        Font-Bold="true" />
    <asp:TextBox ID="TextBox1" runat="server" Width="89px"></asp:TextBox>
    <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" MaskType="Date"
        TargetControlID="TextBox1" Mask="99/99/9999">
    </ajax:MaskedEditExtender>
    <asp:Image ID="Image" runat="server" ImageUrl="../Images/Calendar.gif" Visible="false" />
    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" Font-Underline="true" OnClick="btnFiltrar_Click" />
    <ajax:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TextBox1"
        PopupButtonID="Image">
    </ajax:CalendarExtender>
    <hr />
    <div id="divAgenda" runat="server" />
    <aquarium:DataViewExtender ID="DataViewAgenda" runat="server" Controller="AGENDA_MEDICO_CART_SAUDE"
        TargetControlID="divAgenda" />
    <div id="divAgColaborador" runat="server" />
    <aquarium:DataViewExtender ID="DataViewAgColaborador" runat="server" Controller="CONSULTA_MED_COLABORADOR"
        View="grid" TargetControlID="divAgColaborador" FilterSource="DataViewAgenda"
        FilterFields="ID_AG_MED_CART_SAUDE" />
    <hr />
</asp:Content>
