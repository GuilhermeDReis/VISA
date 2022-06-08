<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Fiscais_Processos.aspx.cs"
    Inherits="Visa.Pages.Fiscais_Processos" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="Label1" runat="server" Text="Lista de Fiscais"> </asp:Label>
    <br />
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White"
        BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" CellPadding="3" DataSourceID="ObjectDataSource1"
        Width="99%" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" DataKeyNames="Id"
        AllowPaging="True" OnPageIndexChanged="GridView1_PageIndexChanged">
        <RowStyle ForeColor="#000066" BorderStyle="Outset" />
        <Columns>
            <asp:CommandField SelectText="Selecionar" ShowSelectButton="True">
                <ItemStyle Width="80px" />
            </asp:CommandField>
            <asp:BoundField DataField="Nome" HeaderText="Fiscal" SortExpression="Nome" />
            <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" Visible="False">
            </asp:BoundField>
        </Columns>
        <FooterStyle BackColor="White" ForeColor="#000066" />
        <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
        <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="Black" />
        <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="Blue" />
    </asp:GridView>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="SelectFiscaisSetorVisa"
        TypeName="FEESC.Model.BLL.Visa.FiscalBLL">
        <SelectParameters>
            <asp:ControlParameter ControlID="hf" DefaultValue="0" Name="idusuario" PropertyName="Value"
                Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    <ajax:TabContainer ID="TabContainerProcessos" runat="server" ActiveTabIndex="0" Width="99%"
        AutoPostBack="true" Visible="false">
        <ajax:TabPanel ID="TabPanel2" runat="server" HeaderText="TabPanel2">
            <HeaderTemplate>
                Processos
            </HeaderTemplate>
            <ContentTemplate>
                <div id="div1" runat="server">
                    <aquarium:DataViewExtender ID="divFp" runat="server" Controller="FISCAL_PROCESSO"
                        TargetControlID="div1" />
                </div>
            </ContentTemplate>
        </ajax:TabPanel>
    </ajax:TabContainer>
    <asp:HiddenField ID="hf" runat="server" />
</asp:Content>
