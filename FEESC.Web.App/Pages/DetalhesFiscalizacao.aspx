<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DetalhesFiscalizacao.aspx.cs" Inherits="Visa.Pages.DetalhesFiscalizacao" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        
        <br />
        <asp:Label ID="Label24" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
            Text="Processo"></asp:Label><br />
        <asp:Label ID="Label13" runat="server" Text="Processo:"></asp:Label>
        <asp:Label ID="lbProcesso" runat="server"></asp:Label><br />
        <asp:Label ID="Label1" runat="server" Text="Tipo de Processo:"></asp:Label>
        <asp:Label ID="lbTipoProcesso" runat="server"></asp:Label><br />
        <asp:Panel ID="PanelAlvara" runat="server" Width="500px" Visible="False">
            <br />
            <asp:Label ID="Label26" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
                Text="Alvará Sanitário"></asp:Label><br />
            <asp:Label ID="Label22" runat="server" Text="Número Alvará:"></asp:Label>
            <asp:Label ID="lbNumAlvara" runat="server"></asp:Label><br />
            <asp:Label ID="Label41" runat="server" Text="Exercício:"></asp:Label>
            <asp:Label ID="lbExercicioAlvara" runat="server"></asp:Label><br />
            <asp:Label ID="Label46" runat="server" Text="Data de Petição"></asp:Label>
            <asp:Label ID="lbDataPeticaoAlvara" runat="server"></asp:Label><br />
            <br />
            <asp:Label ID="Label12" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
                Text="Estabelecimento"></asp:Label><br />
            <asp:Label ID="Label38" runat="server" Text="CPF/CNPJ:"></asp:Label>
            <asp:Label ID="lbCpfCnpj" runat="server"></asp:Label><br />
            <asp:Label ID="Label40" runat="server" Text="Nome:"></asp:Label>
            <asp:Label ID="lbNome" runat="server"></asp:Label>
            <br />
            <asp:Label ID="Label28" runat="server" Text="Nome Fantasia:"></asp:Label>
            <asp:Label ID="lbNomeFantasia" runat="server"></asp:Label>
            <br />
            <asp:Label ID="Label15" runat="server" Text="Telefone:"></asp:Label>
            <asp:Label ID="lbTelefone" runat="server"></asp:Label><br />
            <br />
        <asp:Label ID="Label23" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
            Text="Unidade de Avaliação"></asp:Label><br />
        <asp:Label ID="Label14" runat="server" Text="Número de Cadastro:"></asp:Label>
        <asp:Label ID="lbNumeroCadastro" runat="server" Width="150px"></asp:Label><br />
        <asp:Label ID="Label16" runat="server" Text="Inscrição Municipal:"></asp:Label>
        <asp:Label ID="lbInscricaoMunicipal" runat="server"></asp:Label><br />
        <asp:Label ID="Label18" runat="server" Text="Unidade de Avaliação:"></asp:Label>
        <asp:Label ID="lbUnidadeAvaliacao" runat="server"></asp:Label><br />
        <asp:Label ID="Label11" runat="server" Text="Endereço:"></asp:Label>
        <asp:Label ID="lbEndereco" runat="server"></asp:Label></asp:Panel>
        <asp:Panel ID="PanelLicencaTransporte" runat="server" Visible="False" Width="500px">
            <br />
            <asp:Label ID="Label27" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
                Text="Licença de Transporte"></asp:Label><br />
            <asp:Label ID="Label2" runat="server" Text="Número Licença de Transporte:"></asp:Label>
            <asp:Label ID="lbNumLicencaTransp" runat="server"></asp:Label><br />
            <asp:Label ID="Label5" runat="server" Text="Exercício:"></asp:Label>
            <asp:Label ID="lbExercicioLicencaTransp" runat="server"></asp:Label><br />
            <asp:Label ID="Label7" runat="server" Text="Data de Petição"></asp:Label>
            <asp:Label ID="lbDataPeticaoLicencaTransp" runat="server"></asp:Label><br />
            <br />
            <asp:Label ID="Label19" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
                Text="Veículo"></asp:Label><br />
            <asp:Label ID="Label6" runat="server" Text="Placa:"></asp:Label>
            <asp:Label ID="lbPlaca" runat="server"></asp:Label><br />
            <asp:Label ID="Label8" runat="server" Text="Modelo:"></asp:Label>
            <asp:Label ID="lbModelo" runat="server"></asp:Label><br />
            <br />
            <asp:Label ID="Label21" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
                Text="Proprietário"></asp:Label><br />
            <asp:Label ID="Label3" runat="server" Text="CPF/CNPJ:"></asp:Label>
            <asp:Label ID="lbCpfCnpjProp" runat="server"></asp:Label><br />
            <asp:Label ID="Label10" runat="server" Text="Nome:"></asp:Label>
            <asp:Label ID="lbNomeProp" runat="server"></asp:Label>
            <br />
            <asp:Label ID="Label9" runat="server" Text="Nome Fantasia:"></asp:Label>
            <asp:Label ID="lbNomeFantasiaProp" runat="server"></asp:Label>
            <br />
            <asp:Label ID="Label17" runat="server" Text="Telefone:"></asp:Label>
            <asp:Label ID="lbTelefoneProp" runat="server"></asp:Label><br />
            <asp:Label ID="Label25" runat="server" Text="Endereço:"></asp:Label><asp:Label ID="lbEnderecoProp"
                runat="server"></asp:Label></asp:Panel><asp:Panel ID="PanelDenunciaReclamacao" runat="server" Visible="False" Width="500px">
                    <br />
                    <asp:Label ID="Label29" runat="server" Text="Síntese:"></asp:Label><br />
                    <asp:TextBox ID="txtSinteseConf" runat="server" Height="100px" ReadOnly="True" TextMode="MultiLine"
                        Width="570px"></asp:TextBox><br />
                    <br />
                    <asp:Label ID="Label31" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
                        Text="Requerente"></asp:Label><br />
                    <asp:Label ID="Label32" runat="server" Text="Nome:"></asp:Label>
                    <asp:Label ID="lbNomeReqConf" runat="server"></asp:Label><br />
                    <asp:Label ID="Label34" runat="server" Text="Endereço:"></asp:Label>
                    <asp:Label ID="lbEnderecoReqConf" runat="server"></asp:Label><br />
                    <asp:Label ID="Label36" runat="server" Text="Telefone:"></asp:Label>
                    <asp:Label ID="lbTelefoneReqConf" runat="server"></asp:Label><br />
                    <br />
                    <asp:Label ID="Label39" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
                        Text="Endereço de Demanda"></asp:Label><br />
                    <asp:Label ID="Label30" runat="server" Text="Endereço:"></asp:Label>
                    <asp:Label ID="lbEnderecoDemandaConf" runat="server"></asp:Label>
                    <br />
                    <asp:Label ID="Label20" runat="server" Text="Referência:"></asp:Label>
                    <asp:Label ID="lbReferenciaDemanaConf" runat="server" Text="lbReferenciaDemanaConf"></asp:Label></asp:Panel>

        <br />
        <asp:Label ID="lbAtos" runat="server" EnableTheming="False" Font-Bold="True" ForeColor="Blue"
            Text="Atos"></asp:Label><asp:GridView ID="GridViewAtos" runat="server"
                AutoGenerateColumns="False" Width="100%">
                <Columns>
                    <asp:BoundField DataField="Codigo" HeaderText="C&#243;digo" SortExpression="Codigo">
                        <ItemStyle Width="20%" />
                    </asp:BoundField>
                    <asp:BoundField DataField="Descricao" HeaderText="Descri&#231;&#227;o" SortExpression="Descricao">
                        <ItemStyle Width="80%" />
                    </asp:BoundField>
                </Columns>
            </asp:GridView>
        <br />
    
    </div>
    </form>
</body>
</html>
