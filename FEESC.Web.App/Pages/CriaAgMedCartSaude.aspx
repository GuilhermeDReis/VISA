<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" 
    CodeBehind="CriaAgMedCartSaude.aspx.cs" Inherits="Visa.Pages.CriaAgMedCartSaude" Title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="CornflowerBlue"></asp:Label>
    <br />
    <asp:Label ID="lblDesc" runat = "server" Text = "Selecione um(a) médico(a):" Font-Bold="true"/> 
    <hr />
    <aquarium:DataViewLookup ID="lookupAgenda" DataTextField="RAZAO_SOCIAL" DataValueField="ID" runat="server" DataController="MEDICO_CARTEIRA_SAUDE" AllowCreateItems="false"/>       
    <hr />
    <asp:Label ID="ldlDesData" runat="server" Text="Selecione a data inicial e final:" Font-Bold="true"/>
    <br />
    <asp:Label ID="LblDataInicio" runat = "server" Text = "Início:"/>
    <asp:TextBox ID="txtDataInicio" runat="server" Width="89px"></asp:TextBox>
    <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" MaskType="Date"
        TargetControlID="txtDataInicio" Mask="99/99/9999">
    </ajax:MaskedEditExtender>
    <asp:Image ID="Image" runat="server" ImageUrl="../Images/Calendar.gif" Visible="false"/>    
     <ajax:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDataInicio"
        PopupButtonID="Image">
    </ajax:CalendarExtender>        
    <asp:Label ID="lblDataFim" runat = "server" Text = "Final:"/>
    <asp:TextBox ID="txtDataFim" runat="server" Width="89px"></asp:TextBox>
    <ajax:MaskedEditExtender ID="MaskedEditExtender2" runat="server" MaskType="Date"
        TargetControlID="txtDataFim" Mask="99/99/9999">
    </ajax:MaskedEditExtender>
    <asp:Image ID="Image1" runat="server" ImageUrl="../Images/Calendar.gif" Visible="false"/>    
     <ajax:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtDataFim"
        PopupButtonID="Image">
    </ajax:CalendarExtender>     
    <br /><br />
    <asp:Label ID="lblDiasSemana" runat = "server" Text = "Selecione o(s) dia(s) da semana da agenda:" Font-Bold="true"/>
    <br /><br />
    <asp:CheckBox id="cbDomingo" Text="Domingo" runat="server" />   
    <asp:CheckBox id="cbSegunda" Text="Segunda-feira" runat="server" />
    <asp:CheckBox id="cbTerca" Text="Terça-feira" runat="server" />
    <asp:CheckBox id="cbQuarta" Text="Quarta-feira" runat="server" />
    <asp:CheckBox id="cbQuinta" Text="Quinta-feira" runat="server" />
    <asp:CheckBox id="cbSexta" Text="Sexta-feira" runat="server" />
    <asp:CheckBox id="cbSabado" Text="Sábado" runat="server" />    
    <br /><br />
    <asp:Label ID="lblHora" runat = "server" Text = "Digite a hora do início do atendimento:" />
    <asp:TextBox ID="TxtHora" runat="server" Width="89px"></asp:TextBox>&nbsp;
    <ajax:MaskedEditExtender ID="MaskedEditExtender3" runat="server" MaskType="Time"
        TargetControlID="txtHora" Mask="99:99">
    </ajax:MaskedEditExtender>    
    <br/>
    <asp:Label ID="lblNumAtend" runat = "server" Text = "Digite o numero de atendimentos do médico:" />
    <asp:TextBox ID="txtNumAtendimento" runat="server" Width="89px"></asp:TextBox>
    <br />
    <hr />
    <asp:Button ID="btnComfirma" runat="server" Text="Agendar" OnClick="btnComfirma_Click" />
</asp:Content>
