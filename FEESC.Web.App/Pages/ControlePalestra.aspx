<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" Codebehind="ControlePalestra.aspx.cs"
    Inherits="Visa.Pages.ControlePalestra" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblDescricao" runat="server" Text="Digite ou selecione uma data:"
        Font-Bold="true" />
    <asp:TextBox ID="TextBox1" runat="server" Width="89px"></asp:TextBox>
    <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" MaskType="Date"
        TargetControlID="TextBox1" Mask="99/99/9999">
    </ajax:MaskedEditExtender>
    <asp:Image ID="Image" runat="server" ImageUrl="../Images/Calendar.gif" Visible="false"/>
    <asp:Button ID="btnFiltrar" runat="server" OnClick="btnFiltrar_Click" Text="Filtrar"
           Font-Underline="true" />            
     <ajax:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TextBox1"
        PopupButtonID="Image">
    </ajax:CalendarExtender>        
    <hr />    
    <div id="div1" runat="server" />
    <aquarium:DataViewExtender ID="DataViewAgenda" runat="server" Controller="PALESTRA_AGENDA"
        TargetControlID="div1" />
    <div id="divColaborador" runat="server" />
    <aquarium:DataViewExtender ID="DataViewColaborador" runat="server" Controller="PALESTRA_COLAB_PESQUISA"
        TargetControlID="divColaborador" FilterSource="DataViewAgenda" FilterFields="ID_PALESTRA_AGENDA" />
    <hr />
      <div id="divConsultaMed" runat="server" />
    <aquarium:DataViewExtender ID="DataViewConsultaMed" runat="server" Controller="CONSULTA_MED_COLABORADOR"
        TargetControlID="divConsultaMed" FilterSource="DataViewColaborador" FilterFields="ID_PALESTRA_COLABORADOR" />
    <hr />
    <asp:Label ID="lblImpressao" runat="server" Text="Para imprimir os certificados aplique os filtros necessário e exporte o relatorio para pdf."
        Font-Bold="true" />    
</asp:Content>
