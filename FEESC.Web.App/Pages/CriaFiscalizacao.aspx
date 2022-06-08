<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="CriaFiscalizacao.aspx.cs"
    Inherits="Visa.Pages.CriaFiscalizacao" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        var linkRenderer = function(value, meta, record) {
            return String.format('<a href=\'DetalhesFiscalizacao.aspx?id={0}' + record.data.IdProcesso + '\' target=\'_blank\' style=\'width: 200px; display:inline-block\'>' + record.data.NumProcesso + '</a>');
            //return String.format('<asp:Button ID="btTeste" runat="server" OnClick="btTeste_Click" Text="'+record.data.NumProcesso+'" />');    
        }
    </script>

    <asp:Label ID="Label1" runat="server" Text="Nro. Processo"> </asp:Label>&nbsp;<asp:TextBox
        ID="txtProcesso" runat="server" Width="88px"></asp:TextBox>&nbsp;<asp:Label ID="Label2"
            runat="server" Text="Exercício"></asp:Label>
    &nbsp;<asp:TextBox ID="txtExercicio" runat="server" Width="66px"></asp:TextBox>
    &nbsp;<asp:Button ID="btPesquisa" runat="server" OnClick="btPesquisa_Click" Text="Pesquisa"
        Width="104px" />
    <br />
    <br />
    <ext:Store ID="StoreProcessos" runat="server">
        <Reader>
            <ext:JsonReader ReaderID="IdProcesso">
                <Fields>
                    <ext:RecordField Name="IdProcesso" />
                    <ext:RecordField Name="NumProcesso" />
                    <ext:RecordField Name="Numero" />
                    <ext:RecordField Name="Exercicio" />
                    <ext:RecordField Name="TipoProcesso" />
                    <ext:RecordField Name="RazaoSocial" />
                    <ext:RecordField Name="Endereco" />
                    <ext:RecordField Name="CEP" />
                    <ext:RecordField Name="NomeDepartamento" />
                </Fields>
            </ext:JsonReader>
        </Reader>
    </ext:Store>
    <ext:GridPanel runat="server" ID="GridPanelProcessos" Title="Processos" StoreID="StoreProcessos"
        Height="400" AutoExpandColumn="Endereco">
        <ColumnModel ID="ColumnModel1" runat="server">
            <Columns>
                <ext:Column DataIndex="NomeDepartamento" Header="Departamento" Width="200">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
                <ext:Column DataIndex="IdProcesso" Header="Processo" Hidden="true">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
                <ext:Column DataIndex="NumProcesso" Header="Processo" Fixed="true" Width="70">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                    <Renderer Fn="linkRenderer" />
                </ext:Column>
                <ext:Column DataIndex="Numero" Header="Número Processo" Width="70">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
                <ext:Column DataIndex="Exercicio" Header="Exercício Processo" Width="70">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
                <ext:Column DataIndex="TipoProcesso" Header="Tipo de Processo" Width="200">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
                <ext:Column DataIndex="RazaoSocial" Header="Nome" Width="150">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
                <ext:Column ColumnID="Endereco" DataIndex="Endereco" Header="Endereço">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
                <ext:Column DataIndex="CEP" Header="CEP" Width="70">
                    <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                    </PrepareCommand>
                </ext:Column>
            </Columns>
        </ColumnModel>
        <SelectionModel>
            <ext:CheckboxSelectionModel ID="CheckboxSelectionModelProcessos" runat="server" />
        </SelectionModel>
        <BottomBar>
            <ext:PagingToolbar ID="PagingToolBar1" runat="server" PageSize="15" StoreID="StoreProcessos"
                DisplayInfo="true" DisplayMsg="Exibindo {0} - {1} de {2} itens" EmptyMsg="Nenhum Processo" />
        </BottomBar>
    </ext:GridPanel>
    <br />
    <ext:Store ID="StoreFiscais" runat="server">
        <Reader>
            <ext:JsonReader ReaderID="Id">
                <Fields>
                    <ext:RecordField Name="Login" />
                    <ext:RecordField Name="Nome" />
                </Fields>
            </ext:JsonReader>
        </Reader>
    </ext:Store>
    <div style="float: left; padding-right: 10px">
        <ext:GridPanel runat="server" ID="GridPanelFiscais" Title="Fiscais" StoreID="StoreFiscais"
            Height="300" Width="400" AutoExpandColumn="Nome">
            <ColumnModel ID="ColumnModel2" runat="server">
                <Columns>
                    <ext:Column DataIndex="Login" Header="Login" Width="100" />
                    <ext:Column ColumnID="Nome" DataIndex="Nome" Header="Nome" />
                </Columns>
            </ColumnModel>
            <SelectionModel>
                <ext:CheckboxSelectionModel ID="CheckboxSelectionModel2" runat="server" />
            </SelectionModel>
            <BottomBar>
                <ext:PagingToolbar ID="PagingToolBar2" runat="server" PageSize="10" StoreID="StoreFiscais"
                    DisplayInfo="true" DisplayMsg="Exibindo {0} - {1} de {2} itens" EmptyMsg="Nenhum Fiscal" />
            </BottomBar>
        </ext:GridPanel>
    </div>
    <ext:Store ID="StoreSetor" runat="server">
        <Reader>
            <ext:JsonReader ReaderID="Id">
                <Fields>
                    <ext:RecordField Name="Descricao" />
                    <ext:RecordField Name="CodigoERP" />
                </Fields>
            </ext:JsonReader>
        </Reader>
    </ext:Store>
    <div style="float: left; padding-right: 10px">
        <ext:GridPanel runat="server" ID="GridPanelSetor" Title="Setores" StoreID="StoreSetor"
            Height="300" Width="400" AutoExpandColumn="Descricao">
            <ColumnModel ID="ColumnModel3" runat="server">
                <Columns>
                    <ext:Column ColumnID="CodigoERP" DataIndex="CodigoERP" Header="Código">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                    <ext:Column ColumnID="Descricao" DataIndex="Descricao" Header="Setor">
                        <PrepareCommand Handler="" Args="grid,command,record,row,col,value" FormatHandler="False">
                        </PrepareCommand>
                    </ext:Column>
                </Columns>
            </ColumnModel>
            <SelectionModel>
                <ext:CheckboxSelectionModel ID="CheckboxSelectionModel1" runat="server" />
            </SelectionModel>
            <BottomBar>
                <ext:PagingToolbar ID="PagingToolBar3" runat="server" PageSize="10" StoreID="StoreSetor"
                    DisplayInfo="true" DisplayMsg="Exibindo {0} - {1} de {2} itens" EmptyMsg="Nenhum Setor" />
            </BottomBar>
        </ext:GridPanel>
    </div>
    <div style="float: left">
        <asp:Label ID="Label3" runat="server" Text="Observação - Encaminha Setor"></asp:Label>
        <br />
        <asp:TextBox ID="txtObs" runat="server" TextMode="MultiLine" Height="250" Width="400px"></asp:TextBox>
    </div>
    <div style="clear: both">
    </div>
    <br />
    <asp:Button ID="btGerar" runat="server" OnClick="btGerar_Click" Text="Encaminhar Fiscalizações"
        Width="167px" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <asp:Button ID="btEncaminhaSetor" runat="server" OnClick="btEncaminhaSetor_Click"
        Text="Encaminhar outro Setor" Width="150" /><br />
</asp:Content>
