<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="DefereFiscalizacao.aspx.cs" Inherits="Visa.Pages.DefereFiscalizacao" Title="Untitled Page" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

<script type="text/javascript">    
  var linkRenderer = function(value, meta, record) {     
     return String.format('<a href=\'DetalhesFiscalizacao.aspx?id={0}'+record.data.IdProcesso+'\' target=\'_blank\' style=\'width: 200px; display:inline-block\'>'+record.data.NumProcesso+'</a>');        
  };
</script>       
    
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="ViewProcessos" runat="server" >
    
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetProcessosDeferimento"
             TypeName="FEESC.Model.BLL.Visa.ProcessoDeferimentoBLL" />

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
                    </Fields>
                </ext:JsonReader>
            </Reader>
        </ext:Store>

        <ext:GridPanel runat="server" ID="GridPanelProcessos" Title="Deferimento de Fiscalização" 
                       StoreID="StoreProcessos" Height="500" AutoExpandColumn="Endereco" >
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
                </Columns>
            </ColumnModel>            

            <SelectionModel>
                <ext:RowSelectionModel ID="RowSelectionModelProcessos" runat="server" SingleSelect="true" />        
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

        <br />
        
        <asp:Button ID="btProximo1" runat="server" OnClick="btProximo1_Click" Text="Próximo" Width="100"/><br />        
        <asp:HiddenField ID="HiddenFieldIdProcesso" runat="server" />
            
        </asp:View>

        <asp:View ID="View2" runat="server" OnActivate="View2_Activate">
            <ext:Label ID="Label1" runat="server" Text="Processo" > </ext:Label> <br />
            <ext:TextField ID="TextFieldNumProcesso" runat="server" Width="120" ReadOnly="true"> </ext:TextField> 
            <br /><br />
            <ext:FieldSet ID="FieldSetASLT" runat="server" Width="640px" Title="Informações..." Visible="false">
              <Body>
                <table id="TableASLT">
                  <tr>
                    <td style="width:250px">
                        <ext:Label ID="LabelASLT" runat="server" Text="Nro" > </ext:Label> <br />
                        <ext:TextField ID="TextFieldASLT" runat="server" Width="120" 
                            ReadOnly="True"> </ext:TextField> <br />
                    </td>
                    <td style="width:250px">
                        <ext:Label ID="Label12" runat="server" Text="Data de Emissão" > </ext:Label> <br />
                        <ext:DateField ID="DateFieldDataEmissao" runat="server" Width="120" 
                            ReadOnly="True"> </ext:DateField>
                    </td>
                    <td style="width:250px">
                        <ext:Label ID="Label7" runat="server" Text="Data de Validade" Width="120" > </ext:Label> <br />
                        <ext:DateField ID="DateFieldDataValidade" runat="server" Width="120" 
                            ReadOnly="True" > </ext:DateField> 
                    </td>
                  </tr>
                  <tr>
                    <td colspan="3">
                        <ext:Label ID="Label2" runat="server" Text="Observação (impresso no Alvará Sanitário)" > </ext:Label> <br />
                        <ext:TextArea ID="txtObsAS" runat="server" Height="150" Width="610px" > </ext:TextArea>
                    </td>
                  </tr>
                  <tr>
                    <td colspan="3">
                        <ext:FieldSet ID="FieldSetAtivDrogaria" runat="server" Width="610px"
                            
                            Title="Atividades desenvolvidas conforme RDC 44/09,RE n.º1/2010 ANVISA, IN n.º2/2010" >
                            <Body>
                                <ext:Checkbox ID="cbAtivDrogaria1" runat="server" BoxLabel="1 - Dispensação de medicamentos sujeitos a controle especial" />
                                <ext:Checkbox ID="cbAtivDrogaria2" runat="server" BoxLabel="2 - Dispensação de medicamentos não sujeitos a controle especial" />
                                <ext:Checkbox ID="cbAtivDrogaria3" runat="server" BoxLabel="3 - Manipulação de produtos oficinais" />
                                <ext:Checkbox ID="cbAtivDrogaria4" runat="server" BoxLabel="4 - Manipulação de produtos magistrais" />
                                <ext:Checkbox ID="cbAtivDrogaria5" runat="server" BoxLabel="5 - Prestação de serviços farmacêuticos" />
                                <ext:Checkbox ID="cbAtivDrogaria6" runat="server" BoxLabel="6 - Comércio de cosméticos, de perfumes, de produtos de higiene, de correlatos, de alimentos e de plantas medicinais" />
                            </Body>
                        </ext:FieldSet>
                    </td>
                  </tr>       
                </table>
              </Body>
            </ext:FieldSet>
            
            <ext:Label ID="Label5" runat="server" Text="Deferimento" > </ext:Label> <br />
            <ext:TextArea ID="txtDeferimento" runat="server" Height="150" Width="640" > </ext:TextArea>
            <br /><br />
            <asp:HiddenField ID="HiddenFieldIdFiscalizacao" runat="server" />
            <asp:Button ID="btSalvar" runat="server" OnClick="btSalvar_Click" Text="Salvar" Width="100"/>       
            <asp:Button ID="btCancelar" runat="server" OnClick="btCancelar_Click" Text="Cancelar" Width="100"/>       
        
        </asp:View>
    </asp:MultiView>

</asp:Content>
