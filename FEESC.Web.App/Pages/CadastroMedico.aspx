<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" Codebehind="CadastroMedico.aspx.cs"
    Inherits="Visa.Pages.CadastroMedico" Title="Untitled Page" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:Label ID="lblErro" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
    <br />
    <hr />
    <asp:Label ID="Label13" runat="server" Text="Selcione o tipo de médido a ser incluído:"></asp:Label>&nbsp;
    <asp:RadioButtonList ID="rbTipoMedico" runat="server" BorderColor="#E0E0E0" BorderStyle="Solid"
        OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged" RepeatColumns="2"
        Width="310px" AutoPostBack="True">
        <asp:ListItem Value="0">Clínicas</asp:ListItem>
        <asp:ListItem Value="1">Médicos, Dentistas e Veterinários</asp:ListItem>
    </asp:RadioButtonList><br />
    <asp:Label ID="lblPessoa" runat="server" Text="Digite o CPF ou CNPJ*: (somente números)"
        Font-Bold="true" />
    <br />
    <asp:TextBox ID="txtCPF" runat="server" Columns="20" MaxLength="14" 
        AutoCompleteType="Disabled" />
    <asp:Button ID="btnPessoa" runat="server" Text="Localizar" OnClick="btnPessoa_Click" />
    <br />
    <asp:Label ID="Label9" runat="server" Enabled="False" Text="Dados do cadastro da prefeitura de Blumenau. Informações do Alvará de Localização."></asp:Label><br />
    <asp:GridView ID="GVPessoas" runat="server" AutoGenerateColumns="False" DataSourceID="ObjectDataSource"
        Width="800px" AllowPaging="True" DataKeyNames="IdPessoa" OnDataBound="GVPessoas_DataBound"
        OnSelectedIndexChanged="GVPessoas_SelectedIndexChanged" 
        OnSelectedIndexChanging="GVPessoas_SelectedIndexChanging">
        <Columns>
            <asp:CommandField ShowSelectButton="True" />
            <asp:BoundField DataField="Cmc" HeaderText="Cmc" SortExpression="Cmc" />
            <asp:BoundField DataField="CpfCnpj" HeaderText="Cpf/Cnpj" SortExpression="CpfCnpj"
                Visible="False" />
            <asp:BoundField DataField="Nome" HeaderText="Nome" SortExpression="Nome" />
            <asp:BoundField DataField="EnderecoFisico" HeaderText="Endereco Fisico" SortExpression="EnderecoFisico" />
            <asp:BoundField DataField="EnderecoCorrespondencia" HeaderText="Endereco Correspondencia"
                SortExpression="EnderecoCorrespondencia" />
            <asp:BoundField DataField="Atividade" HeaderText="Atividade CNAE" SortExpression="Atividade" />
            <asp:BoundField DataField="SituacaoAlvara" HeaderText="Alvar&#225; localiza&#231;&#227;o"
                SortExpression="SituacaoAlvara" />
            <asp:BoundField DataField="IdPessoa" HeaderText="IdPessoa" SortExpression="IdPessoa"
                Visible="False" />
        </Columns>
        <EmptyDataTemplate>
            A consulta não retornou dados.<br />
        </EmptyDataTemplate>
    </asp:GridView>
    <asp:ObjectDataSource ID="ObjectDataSource" runat="server" SelectMethod="SelectPessaoByCPFAtivoMedico"
        TypeName="FEESC.Model.BLL.Visa.ViPessoaPfPjSiatuBLL">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtCPF" Name="cpf" PropertyName="Text" Type="String" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:Label ID="Label10" runat="server" Enabled="False" Text="Dados do último Alvará Sanitário emitido."></asp:Label><br />
    <asp:GridView ID="gvAlvaraSanitario" runat="server" AutoGenerateColumns="False" DataSourceID="dsAlvasaSanitario"
        Width="800px" EmptyDataText="A consulta não retornou dados.">
        <Columns>
            <asp:BoundField DataField="TipoProcesso" HeaderText="Tipo Processo" SortExpression="Processo" />
            <asp:BoundField DataField="DataEmissao" HeaderText="Data Emissao" SortExpression="DataEmissao"
                DataFormatString="{0:d}" />
            <asp:BoundField DataField="DataValidade" HeaderText="Data Validade" SortExpression="DataValidade"
                DataFormatString="{0:d}" />
            <asp:BoundField DataField="Exercicio" HeaderText="Exercicio" SortExpression="Exercicio" />
            <asp:BoundField DataField="DataPeticao" HeaderText="Data Peticao" SortExpression="DataPeticao"
                DataFormatString="{0:d}" />
            <asp:BoundField DataField="Obs" HeaderText="Obs" SortExpression="Obs" />
        </Columns>
    </asp:GridView>
    <asp:ObjectDataSource ID="dsAlvasaSanitario" runat="server" SelectMethod="GetUltimoAlvaraPessoaVisa"
        TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioBLL">
        <SelectParameters>
            <asp:ControlParameter ControlID="GVPessoas" Name="idPessoa" PropertyName="SelectedValue"
                Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>
    &nbsp;<br />
    <asp:Label ID="Label11" runat="server" Text="Preencha as informações abaixo."></asp:Label><br />
    <table style="border-right: cornflowerblue thin solid; border-top: cornflowerblue thin solid;
        border-left: cornflowerblue thin solid; border-bottom: cornflowerblue thin solid"
        id="TABLE1">
        <tr>
            <td style="width: 214px; height: 40px;">
                <asp:Label ID="lblRespTecnico" runat="server" Text="Selecione um responsável técnico*:"
                    Font-Bold="False" Width="236px" />
            </td>
            <td style="height: 40px">
                <aquarium:DataViewLookup ID="DataViewLookupMedDentista" DataTextField="NOME" DataValueField="ID"
                    runat="server" DataController="MEDICO_DENTISTA" AllowCreateItems="false" />
                <br />
                <asp:Label ID="Label8" runat="server" Text="Somente para Clinícas Pessoa Jurídica."
                    Enabled="False"></asp:Label></td>
        </tr>
        <tr>
            <td style="width: 214px; height: 59px;">
                <asp:Label ID="lblDescricaoEcon" runat="server" Text="Selecione a atividade médica*:"
                    Font-Bold="False" Width="205px" />
            </td>
            <td style="height: 59px">
                <aquarium:DataViewLookup ID="lookupAtivMedica" DataTextField="DESCRICAO" DataValueField="ID"
                    runat="server" DataController="ATIVIDADE_MEDICA" AllowCreateItems="true" />
                <asp:Label ID="lblAjudaDescricaoEcon" runat="server" Text="Selecione uma atividade médica."
                    Enabled="False" />
            </td>
        </tr>
        <tr>
            <td style="width: 214px">
                <asp:Label ID="lblDescMedica" runat="server" Text="Selecione a categoria profissional:*"
                    Font-Bold="False" Width="238px" />
            </td>
            <td>
                <asp:RadioButtonList ID="rgTipo" runat="server" Width="90px">
                    <asp:ListItem Selected="True" Value="0">M&#233;dico</asp:ListItem>
                    <asp:ListItem Value="1">Dentista</asp:ListItem>
                    <asp:ListItem Value="2">Veterin&#225;rio</asp:ListItem>
                </asp:RadioButtonList>
                <br />
            </td>
        </tr>
        <tr>
            <td style="width: 214px; height: 47px;">
                <asp:Label ID="Label1" runat="server" Text="Digite o CRM/CRO/CRMV*:" Font-Bold="False" />
            </td>
            <td style="height: 47px">
                <asp:TextBox ID="txtCRM" runat="server" Columns="15" MaxLength="15" />
                <br />
                <asp:Label ID="Label12" runat="server" Text="Para pessoas jurídicas será utilizado os dados do responsável técnico."
                    Enabled="False" Visible="False" /></td>
        </tr>
       <!--   <tr>
            <td style="width: 214px; height: 45px;">
                <asp:Label ID="Label2" runat="server" Text="Digite o RG:" Font-Bold="False" 
                    Visible="False" />
            </td>
            <td style="height: 45px">
                <asp:TextBox ID="txtRG" runat="server" Columns="15" MaxLength="15" 
                    Visible="False" />&nbsp;
                <br />
                <asp:Label ID="Label15" runat="server" Text="Para pessoas jurídicas será utilizado os dados do responsável técnico."
                    Enabled="False" Visible="False" /></td>
        </tr>
        <tr>
            <td style="width: 214px">
                <asp:Label ID="Label3" runat="server" Text="Data emissão RG:" Font-Bold="False" 
                    Visible="False" />
            </td>
             <td>
                <asp:TextBox ID="txtDataEmissao" runat="server" Columns="15" MaxLength="15" />&nbsp;
                <br />
                <asp:Label ID="Label16" runat="server" Text="Para pessoas jurídicas será utilizado os dados do responsável técnico."
                    Enabled="False" Visible="False" />
                <ajax:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="99/99/9999"
                    MaskType="Date" TargetControlID="txtDataEmissao">
                </ajax:MaskedEditExtender>
            </td>
            -->
        </tr>
        <tr>
            <td style="width: 214px">
                <asp:Label ID="Label4" runat="server" Text="Telefone consultório:" Font-Bold="False" />
            </td>
            <td>
                <asp:TextBox ID="txtFoneConsultorio" runat="server" Columns="15" MaxLength="15" />
                <ajax:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="(99)9999-9999"
                    TargetControlID="txtFoneConsultorio">
                </ajax:MaskedEditExtender>
            </td>
        </tr>
        <tr>
            <td style="width: 214px">
                <asp:Label ID="Label5" runat="server" Text="Telefone Celular:" Font-Bold="False" />
            </td>
            <td>
                <asp:TextBox ID="txtCelular" runat="server" Columns="15" MaxLength="15" />
                <ajax:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Mask="(99)9999-9999"
                    TargetControlID="txtCelular">
                </ajax:MaskedEditExtender>
            </td>
        </tr>
        <tr>
            <td style="width: 214px">
                <asp:Label ID="Label6" runat="server" Text="E-mail:" Font-Bold="False" />
            </td>
            <td>
                <asp:TextBox ID="txtEmail" runat="server" Columns="50" MaxLength="80" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmail"
                    ErrorMessage="E-mail inválido" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">
                </asp:RegularExpressionValidator>
            </td>
        </tr>
        <!-- <tr>
            <td style="width: 214px">
                <asp:Label ID="Label7" runat="server" Text="Home-Page:" Font-Bold="False" 
                    Visible="False" />
            </td>
            <td >
                <asp:TextBox ID="txtHomePage" runat="server" Columns="50" MaxLength="80" 
                    Visible="False" />
            </td>
        </tr> 
        -->
        <tr>
            <td dir="rtl" style="width: 214px; height: 45px;">
            </td>
            <td style="height: 45px">
                <asp:Button ID="btnSalva" runat="server" Text="Salvar" OnClick="btnSalva_Click" />
                <asp:Button ID="btnCancela" runat="server" Text="Cancelar" OnClick="btnCancela_Click1" />
                <br />
                <asp:Label ID="lblObrigatorio" runat="server" Text="* Itens obrigatórios." />
            </td>
        </tr>
    </table>
    <hr />
</asp:Content>
