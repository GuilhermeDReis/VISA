<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" Codebehind="CadastroPessoa.aspx.cs"
    Inherits="Visa.Pages.CadastroPessoa" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
    <br /> 
        <hr />   
            <table>
                <tr>
                    <td>
                        <asp:Label ID="Label8" runat="server" Text="Digite o CPF (Somente números)*:" Font-Bold="True"
                            Width="234px" />
                    </td>
                    <td style="width: 590px">                       
                        <asp:TextBox ID="txtCPF" AutoPostBack="true" runat="server" Columns="15" MaxLength="11"
                            OnTextChanged="txtCPF_TextChanged" />
                        <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Verificar CPF"
                            Visible="true" />&nbsp;
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label12" runat="server" Text="RG:" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtRG" runat="server" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label9" runat="server" Text="Digite o Nome:*" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtNome" runat="server" Columns="80" MaxLength="100" 
                            Width="488px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblCidade" runat="server" Text="Cidade de Blumenau" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:RadioButtonList ID="RadioButtonList" runat="server" OnSelectedIndexChanged="RadioButtonList_SelectedIndexChanged"
                            AutoPostBack="True" RepeatColumns="2" RepeatLayout="Flow" Width="179px" >
                            <asp:ListItem Value="1">Sim</asp:ListItem>
                            <asp:ListItem Value="0">N&#227;o</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label10" runat="server" Text="Selecione o estado*: " Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <aquarium:DataViewLookup ID="DataViewLookupEstado" runat="server" AllowCreateItems="False"
                            DataController="ESTADO" DataTextField="SIGLA" DataValueField="ID_ESTADO" OnSelectedValueChanged="DataViewLookupEstado_SelectedValueChanged">
                        </aquarium:DataViewLookup>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblDescricaoEcon" runat="server" Text="Selecione o município*:" Font-Bold="True"
                            Width="205px" />
                    </td>
                    <td style="width: 590px">
                        <aquarium:DataViewLookup ID="DataViewLookupMunicipio" runat="server" DataController="MUNICIPIO"
                            DataTextField="DESCRICAO" DataValueField="ID_MUNICIPIO" OnSelectedValueChanged="DataViewLookupMunicipio_SelectedValueChanged">
                        </aquarium:DataViewLookup>
                    </td>
                </tr>
                <tr>
                    <td style="height: 44px">
                        <asp:Label ID="lblDescLogradouro" runat="server" 
                            Text="Selecione o Logradouro*:" Font-Bold="True" />
                    </td>
                    <td style="width: 590px; height: 44px;">
                        <asp:TextBox ID="txtDescLogradouro" runat="server" Columns="80" MaxLength="100" 
                            Visible="false" ontextchanged="txtDescBairro_TextChanged" />
                        <aquarium:DataViewLookup ID="DataViewLookupLogradouro" runat="server" AllowCreateItems="false" 
                            DataController="LOGRADOURO" DataTextField="DESCRICAO" DataValueField="ID_LOGRADOURO"
                            AutoPostBack="True" 
                            OnSelectedValueChanged="DataViewLookupBairro_SelectedValueChanged">
                        </aquarium:DataViewLookup>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblDescBairro" runat="server" Text="Selecione o Bairro*:"
                            Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtDescBairro" runat="server" Columns="80" MaxLength="100" 
                            Visible="false" />
                        <div id="LogradBairro" runat="server" />
                        <asp:DropDownList ID="DropDownListDescBairro" runat="server" DataSourceID="ODSLogradBairro"
                            DataTextField="Descricao" DataValueField="Id" Width="449px" 
                                AutoPostBack="True" ondatabound="DropDownListDescBairro_DataBound" 
                                onselectedindexchanged="DropDownListDescBairro_SelectedIndexChanged">
                            <asp:ListItem Value="0">SELECIONE</asp:ListItem>
                        </asp:DropDownList>
                            <asp:ObjectDataSource ID="ODSLogradBairro" runat="server" SelectMethod="getBairroLogradouros"
                            TypeName="FEESC.Model.BLL.Siatu.BairroBLL">
                            <SelectParameters>
                                <asp:ControlParameter ControlID="DataViewLookupLogradouro" Name="idLogradouro" PropertyName="SelectedValue"
                                    Type="Int32" DefaultValue="0" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label5" runat="server" Text="Número*:" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtNumero" runat="server" />
                        <ajax:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Mask="99999" TargetControlID="txtNumero">
                        </ajax:MaskedEditExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Complemento" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtComplemento" runat="server" Width="504px" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="CEP*" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtCep" runat="server" />
                        <asp:Label ID="lbCeps" runat="server" ForeColor="Red"></asp:Label>
                        <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99999-999"
                            TargetControlID="txtCep" MaskType="Number">
                        </ajax:MaskedEditExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label11" runat="server" Text="Telefone" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtFone" runat="server" />
                        <ajax:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="(99)9999-9999"
                            TargetControlID="txtFone" MaskType="Number">
                        </ajax:MaskedEditExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label6" runat="server" Text="E-mail:" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtEmail" runat="server" Columns="50" MaxLength="80" />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmail"
                            ErrorMessage="E-mail inválido" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                            SetFocusOnError="True">
                        </asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label7" runat="server" Text="Data de nascimento*" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtDataNasc" runat="server" />
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtDataNasc"
                            ErrorMessage="Data inválida" ValidationExpression="(0[1-9]|[12][0-9]|3[01]|[1-9])[- /.]([1-9]|0[1-9]|1[012])[- /.](19|20)\d\d">
                        </asp:RegularExpressionValidator>
                        <ajax:MaskedEditExtender ID="MaskedEditExtender4" runat="server" Mask="99/99/9999"
                            TargetControlID="txtDataNasc" MaskType="Date">
                        </ajax:MaskedEditExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label13" runat="server" Text="Nome da mãe:" Font-Bold="True" />
                    </td>
                    <td style="width: 590px">
                        <asp:TextBox ID="txtNomeMae" runat="server" Width="501px" />
                    </td>
                </tr>
                <tr>
                    <td dir="rtl" style="width: 81px">
                    </td>
                    <td style="width: 590px">
                        <asp:Button ID="btnSalva" runat="server" Text="Salvar" OnClick="btnSalva_Click" />
                        <asp:Button ID="btnCancela" runat="server" Text="Cancelar" OnClick="btnCancela_Click" />
                        <br />
                        <asp:Label ID="lblObrigatorio" runat="server" Text="* Itens obrigatórios." />
                    </td>
                </tr>
            </table>
    <hr />
</asp:Content>
