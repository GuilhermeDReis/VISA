<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ListaEmpresasAlvara.aspx.cs"
    Inherits="Visa.Pages.ListaEmpresasAlvara" Title="Untitled Page" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label><br />
    <hr />
    &nbsp;<asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <br />
            <fieldset style="padding: 5px 5px 5px 15px; margin: 5px 5px 5px 5px">
                <legend>Lista de cadastros que utilizam o CPF/CNPJ abaixo.<br />
                </legend>
                <div style="padding-top: 5px;">
                    <asp:Label ID="lbPessoaAtual" runat="server" ForeColor="#0066FF"></asp:Label>
                </div>
                <div style="padding-top: 10px;">
                    <asp:Label ID="Label6" runat="server" Text="CPF/CNPJ"></asp:Label>
                    &nbsp;<asp:TextBox ID="txtCPF" runat="server" AutoCompleteType="Disabled" Columns="20"
                        MaxLength="14" Enabled="False"></asp:TextBox>
                </div>
                <div style="padding-top: 5px; clear: both">
                    <asp:Label ID="Label4" runat="server" Text="Informações originárias do cadastro Municipal."></asp:Label>
                    <asp:GridView ID="GVPessoas" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                        DataKeyNames="IdPessoa" DataSourceID="ObjectDataSource" PageSize="15" 
                        Width="800px">
                        <Columns>
                            <asp:CommandField SelectText="Selecionar" ShowSelectButton="True" />
                            <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="CMC" HeaderText="CMC" SortExpression="CMC">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="EnderecoCorrespondencia" HeaderText="Endereço Correspondência"
                                SortExpression="EnderecoCorrespondencia">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="EnderecoFisico" HeaderText="Endereco Físico" SortExpression="EnderecoFisico">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="IdPessoa" HeaderText="IdPessoa" SortExpression="IdPessoa"
                                Visible="False" />
                        </Columns>
                        <EmptyDataTemplate>
                            A consulta não retornou dados.<br />
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
                <asp:ObjectDataSource ID="ObjectDataSource" runat="server" SelectMethod="SelectByCPFAtivo"
                    TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="txtCPF" DefaultValue="" Name="cpf" PropertyName="Text"
                            Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    &nbsp; &nbsp;&nbsp;
    <table>
        <tr>
            <td style="width: 153px">
                <asp:Button ID="btnVoltar" runat="server" onclick="btnVoltar_Click" 
                    Text="Voltar" Width="139px" />
            </td>
            <td style="width: 349px">
                <asp:Button ID="btnSalva" runat="server" Text="Emitir Alvará" 
                    OnClick="btnSalva_Click" style="text-align: left" Width="154px" />
                <br />
            </td>
        </tr>
    </table>
    <hr />
</asp:Content>
