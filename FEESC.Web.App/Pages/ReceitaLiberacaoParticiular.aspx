<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ReceitaLiberacaoParticiular.aspx.cs"
    Inherits="Visa.Pages.ReceitaLiberacaoParticiular" Title="Untitled Page" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label><br />
    <hr />
    <fieldset style="padding: 5px 5px 5px 15px; margin: 5px 5px 5px 5px">
        <legend>Localize a Clínica ou um Médico para a liberação*:</legend>
        <div style="padding-top: 10px;">
            <div style="float: left">
                <asp:Label ID="lb1" runat="server" Text="Localizar...."></asp:Label>
            </div>
            <div style="float: left">
                <aquarium:DataViewLookup ID="DataViewLookupMedDentista" runat="server" DataController="MEDICO_DENTISTA"
                    DataTextField="NOME" DataValueField="ID" OnSelectedValueChanged="DataViewLookupMedDentista_SelectedValueChanged"
                    AutoPostBack="True">
                </aquarium:DataViewLookup>
            </div>
            &nbsp;<asp:Label ID="lbDescricao" runat="server"></asp:Label>
        </div>
        <div style="padding-top: 5px; clear: both">
            <asp:Label ID="Label10" runat="server" Enabled="False" Text="Dados do último Alvará Sanitário emitido."></asp:Label><asp:GridView
                ID="gvAlvaraSanitario" runat="server" AutoGenerateColumns="False" DataSourceID="dsAlvaraSanitario"
                EmptyDataText="A consulta não retornou dados." Width="800px" DataKeyNames="Id">
                <Columns>
                    <asp:BoundField DataField="TipoProcesso" HeaderText="Tipo Processo" SortExpression="Processo" />
                    <asp:BoundField DataField="DataEmissao" DataFormatString="{0:d}" HeaderText="Data Emissao"
                        SortExpression="DataEmissao" />
                    <asp:BoundField DataField="DataValidade" DataFormatString="{0:d}" HeaderText="Data Validade"
                        SortExpression="DataValidade" />
                    <asp:BoundField DataField="Exercicio" HeaderText="Exercicio" SortExpression="Exercicio" />
                    <asp:BoundField DataField="DataPeticao" DataFormatString="{0:d}" HeaderText="Data Peticao"
                        SortExpression="DataPeticao" />
                    <asp:BoundField DataField="Obs" HeaderText="Obs" SortExpression="Obs" />
                </Columns>
            </asp:GridView>
        </div>
        <asp:HiddenField ID="HiddenField" runat="server" />
    </fieldset>
    <asp:ObjectDataSource ID="dsAlvaraSanitario" runat="server" SelectMethod="GetUltimoAlvaraPessoaReceituario"
        TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioBLL">
        <SelectParameters>
            <asp:ControlParameter ControlID="HiddenField" Name="idPessoa" PropertyName="Value"
                Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <br />
            <fieldset style="padding: 5px 5px 5px 15px; margin: 5px 5px 5px 5px">
                <legend>Digite o CPF ou CNPJ da pessoa que está retirando a autorização*: (somente números)</legend>
                <div style="padding-top: 10px;">
                    <asp:Label ID="Label6" runat="server" Text="CPF/CNPJ"></asp:Label>
                    <asp:TextBox ID="txtCPF" runat="server" AutoCompleteType="Disabled" Columns="20"
                        MaxLength="14"> </asp:TextBox>
                    <asp:Button ID="btnPessoa" runat="server" OnClick="btnPessoa_Click" Text="Localizar" />
                </div>
                <div style="padding-top: 5px;">
                    <asp:CheckBox ID="cbResponsavel" runat="server" OnCheckedChanged="cbResponsavel_CheckedChanged"
                        Text="Próprio requerente" Width="282px" AutoPostBack="True" />
                </div>
                <div style="padding-top: 5px;">
                    <asp:Label ID="Label4" runat="server" Text="Informações originárias do cadastro Municipal."></asp:Label>
                    <asp:GridView ID="GVPessoas" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                        DataKeyNames="IdPessoa" DataSourceID="ObjectDataSource" PageSize="5" Width="794px"
                        OnSelectedIndexChanged="GVPessoas_SelectedIndexChanged">
                        <Columns>
                            <asp:CommandField SelectText="Selecionar" ShowSelectButton="True" />
                            <asp:BoundField DataField="CpfCnpj" HeaderText="CPF/CNPJ" SortExpression="CpfCnpj">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="EnderecoCorrespondencia" HeaderText="Endereço Correspondência"
                                SortExpression="EnderecoCorrespondencia">
                                <FooterStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </asp:BoundField>
                            <asp:BoundField DataField="EnderecoFisico" HeaderText="Endereco Físico" SortExpression="EnderecoFisico" />
                            <asp:BoundField DataField="Atividade" HeaderText="Atividade" SortExpression="Atividade" />
                            <asp:BoundField DataField="SituacaoAlvara" HeaderText="Alv. Localização" SortExpression="SituacaoAlvara" />
                            <asp:BoundField DataField="IdPessoa" HeaderText="IdPessoa" SortExpression="IdPessoa"
                                Visible="False" />
                        </Columns>
                        <EmptyDataTemplate>
                            A consulta não retornou dados.<br />
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
                <asp:ObjectDataSource ID="ObjectDataSource" runat="server" SelectMethod="SelectByCPF"
                    TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="txtCPF" DefaultValue="" Name="cpf" PropertyName="Text"
                            Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </fieldset>
            <br />
            <fieldset style="padding: 5px 5px 5px 15px; margin: 5px 5px 5px 5px">
                <legend>Endereço*:</legend>
                <asp:RadioButtonList ID="rbtListEndereco" runat="server" OnDataBound="rbtListEndereco_DataBound" OnSelectedIndexChanged="rbtListEndereco_SelectedIndexChanged" AutoPostBack="true">
                </asp:RadioButtonList>
                <br />
                <asp:Panel ID="Panel1" runat="server" Style="display: none">
                    <table>
                        <tr>
                            <td>Bairro</td>
                            <td colspan="5">
                                <asp:DropDownList ID="listBairros" runat="server" AutoPostBack="True" DataSourceID="odsBairros"
                                    DataTextField="Descricao" DataValueField="Id" Width="343px">
                                </asp:DropDownList>
                                <asp:ObjectDataSource ID="odsBairros" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.BairroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaBairrosAtivos" TypeName="FEESC.Model.BLL.Siatu.BairroBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td>Logradouro</td>
                            <td colspan="5">
                                <asp:DropDownList ID="listLogradouros" runat="server" AutoPostBack="True" DataSourceID="odsLogradouros"
                                    DataTextField="Descricao" DataValueField="Id" Width="343px">
                                </asp:DropDownList>
                                <asp:ObjectDataSource ID="odsLogradouros" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.LogradouroCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="SelectClasseSimples" TypeName="FEESC.Model.BLL.Siatu.LogradouroBLL" UpdateMethod="Update"></asp:ObjectDataSource>
                            </td>
                        </tr>
                        <tr>
                            <td>Complemento</td>
                            <td>
                                <asp:TextBox ID="tbxComplemento" runat="server"></asp:TextBox>
                            </td>
                            <td>Número</td>
                            <td>
                                <asp:TextBox ID="tbxNumero" runat="server"></asp:TextBox>
                            </td>
                            <td>CEP</td>
                            <td>
                                <asp:TextBox ID="tbxCep" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <fieldset style="padding: 5px 5px 5px 15px; margin: 5px 5px 5px 5px">
                <legend>Dados da emissão</legend>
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
                            <asp:ObjectDataSource ID="ObsReceitaTipo" runat="server" SelectMethod="RetornarTodasOrdenadaPorDescricao" TypeName="FEESC.Model.BLL.Visa.ReceitaTipoBLL"></asp:ObjectDataSource>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 40px">
                            <asp:Label ID="Label1" runat="server" Text="Numeração inicial*:" Font-Bold="False" />
                        </td>
                        <td style="width: 345px; height: 40px;">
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
                            <asp:Label ID="Label5" runat="server" Text="Selecione o tipo de receita*:" Font-Bold="False" />
                        </td>
                        <td>
                            <asp:Button ID="btnAdicionarReceitaTipo" runat="server" Text="Adicionar" OnClick="btnAdicionarReceitaTipo_Click"
                                Enabled="False" /><asp:GridView ID="GridViewTipoNot" runat="server" AutoGenerateColumns="False"
                                    PageSize="4" Width="404px" EmptyDataText="Selecione  tipo de receite e digite a quantidade de folhas."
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
                            <asp:TextBox ID="txtObs" runat="server" Rows="5" Height="53px" Width="392px" />
                        </td>
                    </tr>
                    <tr>
                        <td dir="rtl" style="width: 232px"></td>
                        <td style="width: 345px"></td>
                    </tr>
                </table>
            </fieldset>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
                TypeName="FEESC.Model.BLL.Visa.ReceitaLiberacaoBLL">
                <SelectParameters>
                    <asp:Parameter DefaultValue="" Name="ASort" Type="String" />
                </SelectParameters>
            </asp:ObjectDataSource>
        </ContentTemplate>
    </asp:UpdatePanel>
    &nbsp; &nbsp;&nbsp;
    <table>
        <tr>
            <td style="width: 232px"></td>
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
