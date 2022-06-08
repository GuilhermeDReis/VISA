<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Fiscais.ascx.cs" Inherits="Visa.WebUserControls.Fiscais" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<div style="margin-top: 10px; margin-left: 5px;">
    <fieldset style="padding: 10px 5px 5px 5px; width: 600px">
        <legend>Seleção dos fiscais</legend>   
        <br />     
        <div style="float: left; padding-right: 10px;">
            <asp:Label ID="lbDipsLegal" runat="server" Text="Fiscais"></asp:Label>
        </div>
        <div style="float: left">
            <asp:DropDownList ID="ddlFiscais" runat="server" Width="363px" Height="21px"
                DataSourceID="odsFiscal" DataTextField="Usuario" DataValueField="Id">
            </asp:DropDownList>
        </div>
        <div style="float: right;">
            <ext:Button ID="btAddFiscal" runat="server" AutoPostBack="true" 
                Text="Adicionar" OnClick="btAddFiscal_Click">
            </ext:Button>            
        </div>
        <div style="clear: both; padding-top: 5px">
            <asp:GridView ID="gvFiscais" runat="server" AutoGenerateColumns="False" 
                Width="565px" DataKeyNames="Id" onrowdeleting="gvFiscais_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="Usuario" HeaderText="Usuário" 
                        SortExpression="Codigo">
                        <ControlStyle Width="80%" />
                        <ItemStyle Width="80%" />
                    </asp:BoundField>
                    <asp:CommandField DeleteText="Remover" ShowDeleteButton="True" />
                </Columns>
            </asp:GridView>
        </div>
        <asp:ObjectDataSource ID="odsFiscal" runat="server" 
            SelectMethod="RetornaFiscaisPorAplicacao" TypeName="FEESC.Model.BLL.Visa.FiscalBLL" 
            onselecting="odsFiscal_Selecting">
            <SelectParameters>
                <asp:Parameter Name="aplicacao" Type="Object" />
            </SelectParameters>
        </asp:ObjectDataSource>
    </fieldset>
</div>
