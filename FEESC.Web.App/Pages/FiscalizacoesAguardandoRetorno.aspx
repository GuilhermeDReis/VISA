<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="FiscalizacoesAguardandoRetorno.aspx.cs" 
    Inherits="Visa.Pages.FiscalizacoesAguardandoRetorno" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

<script type="text/javascript">    
  var linkRenderer = function(value, meta, record) {     
     return String.format('<a href=\'DetalhesFiscalizacao.aspx?id={0}'+record.data.IdProcesso+'\' target=\'_blank\' style=\'width: 200px; display:inline-block\'>'+record.data.NumProcesso+'</a>');        
  }
</script>   

    
    
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetProcessosAguardandoRetorno"
             TypeName="FEESC.Model.BLL.Visa.ProcessoAguardandoRetornoBLL"/>
             
        <ext:Store ID="StoreProcessos" runat="server" DataSourceID="ObjectDataSource1">
            <Reader>
                <ext:JsonReader ReaderID="IdProcesso">
                    <Fields>
                        <ext:RecordField Name="IdProcesso" />
                        <ext:RecordField Name="NumProcesso" />
                        <ext:RecordField Name="TipoProcesso" />
                        <ext:RecordField Name="RazaoSocial" />
                        <ext:RecordField Name="Endereco" />
                        <ext:RecordField Name="CEP" />
                        <ext:RecordField Name="DataRetorno" Type="Date" />
                    </Fields>
                </ext:JsonReader>
            </Reader>
        </ext:Store>
        
        <ext:GridPanel runat="server" ID="GridPanelProcessos" Title="Fiscalizações aguardando retorno" StoreID="StoreProcessos" 
                       Height="500" AutoExpandColumn="Endereco" >
            <ColumnModel ID="ColumnModel1" runat="server">
                <Columns>
                    <ext:Column DataIndex="IdProcesso" Header="Processo" Hidden="true"/>
   	                <ext:Column DataIndex="NumProcesso" Header="Processo" Fixed="true" Width="70" >
	                    <Renderer Fn="linkRenderer" />
	                </ext:Column>
                    <ext:Column DataIndex="TipoProcesso" Header="Tipo de Processo" Width="150" />
                    <ext:Column DataIndex="RazaoSocial" Header="Nome" Width="150" /> 
                    <ext:Column ColumnID="Endereco" DataIndex="Endereco" Header="Endereço" /> 
                    <ext:Column DataIndex="CEP" Header="CEP" Width="70" />  
                    <ext:Column DataIndex="DataRetorno" Header="Data Retorno" Width="75">
                      <Renderer Fn="Ext.util.Format.dateRenderer('d/m/Y')" />
                    </ext:Column>                                 
                </Columns>
            </ColumnModel>            

            <SelectionModel>            
                <ext:RowSelectionModel ID="RowSelectionModelProcessos" runat="server" />        
            </SelectionModel>

            <BottomBar>
                <ext:PagingToolBar ID="PagingToolBar1" 
                    runat="server" 
                    PageSize="20" 
                    StoreID="StoreProcessos"
                    DisplayInfo="true" 
                    DisplayMsg="Exibindo {0} - {1} de {2} itens" 
                    EmptyMsg="Nenhum Processo" 
                    />
            </BottomBar>    
                                      
        </ext:GridPanel>

</asp:Content>
