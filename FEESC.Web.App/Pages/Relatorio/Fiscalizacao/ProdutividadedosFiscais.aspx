<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ProdutividadedosFiscais.aspx.cs" Inherits="Visa.Pages.Relatorio.Fiscalizacao.ProdutividadedosFiscais" Title="Untitled Page" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <div>
      <asp:Label ID="Label1" runat="server" Font-Bold="True" Text="Produtividade dos Fiscais" style="vertical-align: middle; text-align: center" Font-Size="Larger" Height="32px" Width="300px" ></asp:Label>   
      <br />
      <asp:Label ID="Label2" runat="server" Text="Informe o intervalo de Datas de Fiscalização" style="text-align: center" Height="29px" Width="300px" ></asp:Label>
      <br />
    <table style="width: 299px; height: 129px">  
      <tr>  
          <td style="width: 143px; height: 5px;">
            <asp:Label ID="Label3" runat="server" Text="Data Inicial " style="vertical-align: bottom; text-align: right" Font-Underline="False" Height="20px" Width="137px" ></asp:Label>
          </td>     
          <td style="width: 106px; height: 5px;">
            <ext:DateField ID="DateFieldInicio" runat="server" style="left: 0px; top: 9px"> </ext:DateField>
          </td>
      </tr>
      <tr>
          <td style="width: 143px">
            <asp:Label ID="Label4" runat="server" Text="Data Final " Width="138px" style="vertical-align: bottom; text-align: right" Height="20px"></asp:Label>
          </td>
          <td style="width: 106px">
            <ext:DateField ID="DateFieldFIm" runat="server" style="left: -1px; top: 1px"> </ext:DateField>
          </td>
      </tr>
      <tr>
        <td>
          <asp:Button ID="btnImprimir" runat="server" OnClick="btnImprimir_Click" Text="Imprimir" Width="95px" Height="24px" />
        </td>
      </tr>
    </table>
        
        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt"
            Height="179px" Style="z-index: 108; left: 2px; position: absolute; top: 393px"
            Visible="False" Width="604px">
            <LocalReport ReportPath="Reports\PRODUTIVIDADE_FISCAIS.rdlc">
                <DataSources>
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource2" Name="UsuarioQuantidadeCDL" />
                </DataSources>
            </LocalReport>
        </rsweb:ReportViewer>
        <asp:ObjectDataSource ID="ObjectDataSource2" runat="server" SelectMethod="GetProdutividadeFiscais"
            TypeName="FEESC.Model.BLL.Visa.UsuarioQuantidadeBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="dataInicio" Type="DateTime" />
                <asp:Parameter DefaultValue="" Name="dataFim" Type="DateTime" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="SelectFiscaisByOcorrencia"
            TypeName="FEESC.Model.BLL.Visa.FiscalizacaoFiscalBLL">
            <SelectParameters>
                <asp:Parameter DefaultValue="" Name="IdFiscalizacaoOcorrencia" Type="Int32" />
            </SelectParameters>
        </asp:ObjectDataSource>
   </div> 
</asp:Content>
