<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="RelatorioAto.aspx.cs"
    Inherits="Visa.Pages.RelatorioAto" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <fieldset style="padding: 5px 5px 5px 15px; margin: 5px 5px 5px 5px; width: 809px;">
        <legend>Pesquisa:</legend>
        <table style="width: 815px;" id="TABLE1">
            <tr>
                <td style="width: 82px; height: 24px;">
                    <asp:Label ID="lbacima_104" runat="server" Font-Bold="True" ForeColor="Red" Text="Mês"
                        Width="33px" />
                </td>
                <td style="height: 24px;">
                    <asp:TextBox ID="txtmes" runat="server" Enabled="true" Font-Bold="True" Style="margin-left: 4;"
                        Width="74px"></asp:TextBox>
                    <br />
                </td>
            </tr>
            <tr>
                <td style="width: 82px; height: 23px;">
                    <asp:Label ID="lbate100" runat="server" Text="Ano" Font-Bold="True" Width="44px"
                        ForeColor="Red" />
                </td>
                <td style="height: 23px;">
                    <asp:TextBox ID="txtano" runat="server" Enabled="true" Font-Bold="True" Style="margin-left: 4;"
                        Width="74px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td style="width: 82px; height: 57px;">
                    <asp:Label ID="lbacima_105" runat="server" Font-Bold="True" ForeColor="Red" Text="Ato"
                        Width="33px" />
                </td>
                <td style="height: 57px">
                    <aquarium:DataViewLookup ID="DataViewLookupAto" runat="server" DataController="ATO"
                        DataTextField="DESCRICAO" DataValueField="ID_ATO" OnSelectedValueChanged="DataViewLookupAto_SelectedValueChanged">
                    </aquarium:DataViewLookup>
                    &nbsp;
                    <asp:Label ID="lbDescricao" runat="server"></asp:Label>
                    <asp:HiddenField ID="hf" runat="server" />
                    <br />
                </td>
            </tr>
        </table>
    </fieldset>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1"
                            DisplayAfter="0">
                            <ProgressTemplate>
                                <img src="../Images/wait.gif" alt="" />
                                <div class="mensagemprogresso">
                                    AGUARDE ......
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
            <asp:Button ID="btnPesquisa" runat="server" Text="Pesquisa" OnClick="btnPesquisa_Click1" />
            <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
                BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px" CellPadding="4" Width="837px"
                AllowPaging="True" OnPageIndexChanging="GridView1_PageIndexChanging" OnSelectedIndexChanging="GridView1_SelectedIndexChanging"
                PageSize="20">
                <RowStyle BackColor="White" ForeColor="#003399" />
                <Columns>
                    <asp:BoundField DataField="IdAto" HeaderText="IdAto" SortExpression="IdAto" Visible="False" />
                    <asp:BoundField DataField="Codigo" HeaderText="Código" SortExpression="Codigo" />
                    <asp:BoundField DataField="Descricao" HeaderText="Descrição" SortExpression="Descricao" />
                    <asp:BoundField DataField="Quantidade" HeaderText="Quantidade" SortExpression="Quantidade">
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Mes" HeaderText="Mes" SortExpression="Mes" Visible="False" />
                    <asp:BoundField DataField="Ano" HeaderText="Ano" SortExpression="Ano" Visible="False" />
                    <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" Visible="False" />
                </Columns>
                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                <SelectedRowStyle BackColor="#009999" Font-Bold="True" ForeColor="#CCFF99" />
                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
            </asp:GridView>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Button ID="btnsalvar" runat="server" OnClick="btnsalvar_Click" Text="Salvar" />
</asp:Content>
