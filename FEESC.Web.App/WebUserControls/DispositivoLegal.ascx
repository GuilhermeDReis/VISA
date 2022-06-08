<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DispositivoLegal.ascx.cs"
    Inherits="Visa.WebUserControls.DispositivoLegal" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<div style="margin-top: 10px; margin-left: 5px;">
    <fieldset style="padding: 10px 5px 5px 5px; width: 600px">
        <legend>Seleção dos dispositivos legais</legend>   
        <br />     
        <div style="float: left; padding-right: 10px;">
            <asp:Label ID="lbDipsLegal" runat="server" Text="Dispositivo Legal"></asp:Label>
        </div>
        <div style="float: left">
            <asp:DropDownList ID="ddlDispositivoLegal" runat="server" Width="363px" Height="21px"
                DataSourceID="odsDispLegal" DataTextField="Descricao" DataValueField="Id">
            </asp:DropDownList>
        </div>
        <div style="float: right;">
            <ext:Button ID="bt__addDispLegal" runat="server" AutoPostBack="true" Text="Adicionar" OnClick="bt_addDispLegal_Click">
            </ext:Button>
        </div>
        <div style="clear: both; padding-top: 5px">
            <asp:GridView ID="gvDispLegal" runat="server" AutoGenerateColumns="False" Width="565px"
                OnRowDeleting="gvDispLegal_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="CODIGO" HeaderText="Código" 
                        SortExpression="CODIGO" />
                    <asp:BoundField DataField="DESCRICAO" HeaderText="Descrição" 
                        SortExpression="DESCRICAO" />
                    <asp:CommandField DeleteText="Remover" ShowDeleteButton="True" />
                </Columns>
            </asp:GridView>
        </div>
        <asp:ObjectDataSource ID="odsDispLegal" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.FiscalizDispositivoLegalBLL">
        </asp:ObjectDataSource>
    </fieldset>
</div>
