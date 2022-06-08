<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AlteraEmpresaAlvara.aspx.cs"
    Inherits="Visa.Pages.AlteraEmpresaAlvara" Title="Untitled Page" %>         

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label><br />
    <hr />
    &nbsp;<asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel2"
                DisplayAfter="0">
                <ProgressTemplate>
                    <img src="../Images/wait.gif" alt="" style="width: 89px" />
                    <div class="mensagemprogresso">
                        AGUARDE ......
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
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
                        DataKeyNames="IdPessoa" DataSourceID="ObjectDataSource" PageSize="15" Width="800px">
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
                            <asp:BoundField DataField="EnderecoFisico" HeaderText="Endereco Físico" SortExpression="EnderecoFisico">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="EnderecoCorrespondencia" HeaderText="Endereço Correspondência"
                                SortExpression="EnderecoCorrespondencia">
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
            <br />
            <table>
                <tr>
                    <td style="width: 79px">
                        <asp:Button ID="btnVoltar" runat="server" OnClick="btnVoltar_Click" Text="Voltar"
                            Width="71px" />
                    </td>
                    <td style="width: 349px">
                        <asp:Button ID="btnSalva" runat="server" Text="Alterar" OnClick="btnSalva_Click"
                            Style="text-align: left" Width="53px" />
                        <br />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
