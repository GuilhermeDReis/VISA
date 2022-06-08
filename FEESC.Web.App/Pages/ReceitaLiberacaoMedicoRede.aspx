<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ReceitaLiberacaoMedicoRede.aspx.cs"
    Inherits="Visa.Pages.ReceitaLiberacaoMedicoRede" Title="Untitled Page" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label><br />
    <hr />    
    
    <asp:Label ID="Label5" runat="server" Text="Localize o posto de saúde o para a liberação*:"
        Font-Bold="False" /><br />
    <aquarium:DataViewLookup ID="dvlPostoSaude" runat="server" DataController="POSTOS_SAUDE"
        DataTextField="NOME" DataValueField="ID" AllowCreateItems="False">
    </aquarium:DataViewLookup>
    <br />
    <asp:Label ID="lblPessoa" runat="server" Text="Localize o médico para a liberação*:"
        Font-Bold="False" />
    <aquarium:DataViewLookup ID="DataViewLookupMedDentista" runat="server" DataController="MEDICO_DENTISTA"
        DataTextField="NOME" DataValueField="ID">
    </aquarium:DataViewLookup>
    <br />
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:Label ID="Label8" runat="server" Font-Bold="False" Text="Digite o CPF ou CNPJ da pessoa que está retirando a autorização*: (somente números)"></asp:Label>
            <br></br>
            <asp:TextBox ID="txtCPF" runat="server" AutoCompleteType="Disabled" Columns="20"
                MaxLength="14"> </asp:TextBox>
            <asp:Button ID="btnPessoa" runat="server" OnClick="btnPessoa_Click" Text="Localizar" />
            <br />
            <asp:CheckBox ID="cbResponsavel" runat="server" OnCheckedChanged="cbResponsavel_CheckedChanged"
                Text="Próprio médico" Width="124px" AutoPostBack="True" />
            <br></br>
            <asp:Label ID="Label4" runat="server" Text="Informações originárias do cadastro Municipal."></asp:Label>
            <asp:GridView ID="GVPessoas" runat="server" AllowPaging="True" DataKeyNames="IdPessoa"
                DataSourceID="ObjectDataSource" PageSize="5" Width="800px" AutoGenerateColumns="False">
                <Columns>
                    <asp:CommandField ShowSelectButton="True" SelectText="Selecionar" />
                    <asp:BoundField DataField="CpfCnpj" HeaderText="CPF/CNPJ" SortExpression="CpfCnpj">
                        <FooterStyle HorizontalAlign="Left" />
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome">
                        <FooterStyle HorizontalAlign="Left" />
                        <HeaderStyle HorizontalAlign="Left" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="EnderecoCorrespondencia" HeaderText="Endere&#231;o Correspond&#234;ncia"
                        SortExpression="EnderecoCorrespondencia">
                        <FooterStyle HorizontalAlign="Left" />
                        <HeaderStyle HorizontalAlign="Left" />
                    </asp:BoundField>
                    <asp:BoundField DataField="EnderecoFisico" HeaderText="Endereco F&#237;sico" SortExpression="EnderecoFisico" />
                    <asp:BoundField DataField="IdPessoa" HeaderText="IdPessoa" SortExpression="IdPessoa"
                        Visible="False" />
                </Columns>
                <EmptyDataTemplate>
                    A consulta não retornou dados.<br />
                </EmptyDataTemplate>
            </asp:GridView>
            <asp:ObjectDataSource ID="ObjectDataSource" runat="server" SelectMethod="SelectByCPF"
                TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL">
                <SelectParameters>
                    <asp:ControlParameter ControlID="txtCPF" DefaultValue="" Name="cpf" PropertyName="Text"
                        Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblDescMedica" runat="server" Text="Selecione o tipo da receita*: "
                            Font-Bold="False" />
                    </td>
                    <td style="width: 345px">
                        <asp:DropDownList ID="DDReceitaTipo" runat="server" AutoPostBack="True" DataSourceID="ObsReceitaTipo"
                            DataTextField="Descricao" DataValueField="Id" OnSelectedIndexChanged="DDReceitaTipo_SelectedIndexChanged"
                            Width="343px" OnDataBound="DDReceitaTipo_DataBound">
                        </asp:DropDownList>
                        <asp:ObjectDataSource ID="ObsReceitaTipo" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ReceitaTipoBLL">
                            <SelectParameters>
                                <asp:Parameter Name="ASort" Type="String" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Numeração inicial*:" Font-Bold="False" />
                    </td>
                    <td style="width: 345px">
                        <asp:TextBox ID="txtNumInicio" runat="server" Columns="15" MaxLength="15" AutoCompleteType="Disabled" />
                    </td>
                </tr>
                <tr>
                    <td style="width: 232px">
                        <asp:Label ID="Label2" runat="server" Text="Quantidade de folhas*:" Font-Bold="False" />
                    </td>
                    <td style="width: 345px">
                        <asp:TextBox ID="txtNumFim" runat="server" Columns="15" MaxLength="15" AutoCompleteType="Disabled" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label6" runat="server" Text="Selecione o tipo de receita*:" Font-Bold="False" />
                    </td>
                    <td>
                        <asp:Button ID="btnAdicionarReceitaTipo" runat="server" Text="Adicionar" OnClick="btnAdicionarReceitaTipo_Click"
                            Enabled="False" /><asp:GridView ID="GridViewTipoNot" runat="server" AutoGenerateColumns="False"
                                PageSize="4" Width="404px" EmptyDataText="Selecione  tipo de receita e digite a quantidade de folhas."
                                OnRowDeleting="GridViewTipoNot_RowDeleting">
                                <Columns>
                                    <asp:BoundField DataField="ReceitaTipo" HeaderText="Receita" />
                                    <asp:BoundField DataField="NumInicio" HeaderText="Num. Inicial" />
                                    <asp:BoundField HeaderText="Num. Final" DataField="NumFinal" />
                                    <asp:BoundField DataField="QtidadeLiberada" HeaderText="Quantidade" />
                                    <asp:CommandField HeaderText="Excluir" ShowDeleteButton="True" DeleteText="Excluir" />
                                </Columns>
                            </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="height: 69px">
                        <asp:Label ID="Label3" runat="server" Text="Observação:" Font-Bold="False" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtObs" runat="server" Rows="5" Height="53px" Width="333px" />
                    </td>
                </tr>
                <tr>
                    <td dir="rtl" style="width: 232px">
                    </td>
                    <td style="width: 345px">
                    </td>
                </tr>
            </table>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
                TypeName="FEESC.Model.BLL.Visa.ReceitaLiberacaoBLL">
                <SelectParameters>
                    <asp:Parameter DefaultValue="" Name="ASort" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </ContentTemplate>
    </asp:UpdatePanel>
    <table>
        <tr>
            <td style="width: 232px">
            </td>
            <td style="width: 349px">
                <asp:Button ID="btnSalva" runat="server" Text="Salvar" OnClick="btnSalva_Click" />
                <asp:Button ID="btnCancela" runat="server" Text="Cancelar" OnClick="btnCancela_Click" />
                <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" OnClick="btnImprimir_Click" />
                <br />
                <asp:Label ID="lblObrigatorio" runat="server" Text="* Itens obrigatórios." />
            </td>
        </tr>
    </table>
    <hr />
</asp:Content>
