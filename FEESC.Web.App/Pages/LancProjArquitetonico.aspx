<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="LancProjArquitetonico.aspx.cs" Inherits="Visa.Pages.LancProjArquitetonico" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                CellPadding="4" DataKeyNames="Id" DataSourceID="ObjectDataSource1" OnSelectedIndexChanged="GridView1_SelectedIndexChanged"
                Width="847px" BackColor="White" BorderColor="#3366CC" BorderStyle="None" BorderWidth="1px"
                PageSize="15">
                <RowStyle ForeColor="#003399" BackColor="White" /> 
                <Columns>
                    <asp:CommandField SelectText="Selecionar" ShowSelectButton="True">
                        <HeaderStyle Width="80px" />
                    </asp:CommandField>
                    <asp:BoundField DataField="Numero_alvara" HeaderText="Nº Alvará" SortExpression="Numero_alvara">
                        <HeaderStyle Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Numero_processo" HeaderText="Nº Processo" SortExpression="Numero_processo">
                        <HeaderStyle Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome">
                        <HeaderStyle Width="300px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Cpf_cnpj" HeaderText="CPF/CNPJ" SortExpression="Cpf_cnpj" />
                    <asp:BoundField DataField="Cmc" HeaderText="CMC" SortExpression="Cmc" />
                    <asp:BoundField DataField="Situacao_alvara" HeaderText="Situação Pessoa" SortExpression="Situacao_alvara">
                        <HeaderStyle Width="100px" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Id_pessoa" HeaderText="Id_pessoa" SortExpression="Id_pessoa"
                        Visible="False" />
                    <asp:BoundField DataField="Id_processo" HeaderText="Id_processo" SortExpression="Id_processo"
                        Visible="False" />
                    <asp:BoundField DataField="Id" HeaderText="Id" SortExpression="Id" Visible="False" />
                </Columns>
                <FooterStyle BackColor="#99CCCC" ForeColor="#003399" />
                <PagerStyle BackColor="#99CCCC" ForeColor="#003399" HorizontalAlign="Left" />
                <SelectedRowStyle Font-Bold="True" BorderColor="Black" BorderStyle="Solid" />
                <HeaderStyle BackColor="#003399" Font-Bold="True" ForeColor="#CCCCFF" />
            </asp:GridView>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetProcessos"
                TypeName="FEESC.Model.BLL.Visa.ViProcessoArquitetonicoBLL"></asp:ObjectDataSource>
            <br />
            <asp:Label ID="Label11" runat="server" Text="Preencha as informações abaixo."></asp:Label><br />
            <table style="border-right: cornflowerblue thin solid; border-top: cornflowerblue thin solid; border-left: cornflowerblue thin solid; border-bottom: cornflowerblue thin solid"
                id="TABLE1">
                <tr>
                    <td style="width: 157px; height: 24px;">
                        <asp:Label ID="lbate100" runat="server" Text="Valor para estabelecimentos até 100 m²"
                            Font-Bold="True" Width="351px" ForeColor="Red" />
                    </td>
                    <td style="height: 24px;">
                        <asp:TextBox ID="txt_ate_100" runat="server" Enabled="true" ReadOnly="True"
                            Font-Bold="True" Style="margin-left: 4;" Width="124px"></asp:TextBox>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td style="width: 157px; height: 23px;">
                        <asp:Label ID="lbacima_100" runat="server" Text="Valor para estabelecimentos acima de 100 m²"
                            Font-Bold="True" Width="346px" ForeColor="Red" />
                    </td>
                    <td style="height: 23px;">
                        <asp:TextBox ID="txt_acima_100" runat="server"
                            Style="margin-left: 4;" Enabled="true" Font-Bold="True"
                            ReadOnly="True" Width="124px"></asp:TextBox>
                    </td>
                </tr>
                </tr>
                <tr>
                    <td style="width: 157px">&nbsp;<asp:Label ID="lblDescricaoEcon1" runat="server" Text="Imóvel qtde. m²" Font-Bold="True"
                        Width="349px" ForeColor="Blue" />
                    </td>
                    <td>
                        <br />
                        <asp:TextBox ID="txtMetrosImovel" runat="server" Font-Bold="True"
                            BackColor="#FFFF99" Width="124px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width: 157px">&nbsp;
                    </td>
                    <td>&nbsp;
                    </td>
                </tr>
                <tr>
                    <td style="width: 157px">
                        <asp:Label ID="lblDescricaoEcon0" runat="server" Text="Total" Font-Bold="True" Width="347px"
                            Height="17px" />
                        &nbsp;
                    </td>
                    <td>
                        <asp:TextBox ID="txtTotal" runat="server" Font-Bold="True" ReadOnly="True"
                            Width="124px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="width: 157px">&nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnCalcula" runat="server" Text="Calcular" OnClick="btnCalcula_Click"
                            Width="124px" />
                    </td>
                </tr>
                <tr>
                    <td dir="rtl" style="width: 157px; height: 28px;"></td>
                    <td>
                        <asp:Button ID="btnGera" runat="server" Text="Gera Lançamento" OnClick="btnGera_Click"
                            Enabled="False" Width="125px" />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <hr />
</asp:Content>
