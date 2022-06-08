<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AutoPenalidadeNovo.aspx.cs" Inherits="Visa.Pages.AutoPenalidadeNovo" %>


<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">
        function AddFiscalInList(value)
        {
            if (value.length == 0) return;
            values = hfListas.Get("idFiscais");
            list = values.split(";");
            s = "";
            test = true;
            for (i = 0; i < list.length; i++) {
                if (value == list[i])
                    test = false;
            }
            if (test) {
                hfListas.Set('idFiscais', hfListas.Get('idFiscais') + value + ';');
                gvFiscais.PerformCallback();
            }
        }

        function AddPenalidadesInList(value) {
            if (value.length == 0) return;
            values = hfListas.Get("idPenalidade");
            list = values.split(";");
            s = "";
            test = true;
            for (i = 0; i < list.length; i++) {
                if (value == list[i])
                    test = false;
            }
            if (test) {
                hfListas.Set('idPenalidade', hfListas.Get('idPenalidade') + value + ';');
                gvPenalidades.PerformCallback();
            }
        }

        function AddDispInList(value) {
            if (value.length == 0) return;
            values = hfListas.Get("idDispLegal");
            list = values.split(";");
            s = "";
            test = true;
            for (i = 0; i < list.length; i++) {
                if (value == list[i])
                    test = false;
            }
            if (test) {
                hfListas.Set('idDispLegal', hfListas.Get('idDispLegal') + value + ';');
                gvDispLegais.PerformCallback();
            }
        }

        function DeleteFiscalFromList(value) {
            if (value.length == 0) return;
            values = hfListas.Get("idFiscais");
            list = values.split(";");
            s = "";
            for (i = 0; i < list.length; i++) {
                if (value != list[i])
                    s += list[i] + ';';
            }
            hfListas.Set("idFiscais", s);
            gvFiscais.PerformCallback();
        }

        function DeletePenalidadeFromList(value) {
            if (value.length == 0) return;
            values = hfListas.Get("idPenalidade");
            list = values.split(";");
            s = "";
            for (i = 0; i < list.length; i++) {
                if (value != list[i])
                    s += list[i] + ';';
            }
            hfListas.Set("idPenalidade", s);
            gvPenalidades.PerformCallback();
        }

        function DeleteDispFromList(value) {
            if (value.length == 0) return;
            values = hfListas.Get("idDispLegal");
            list = values.split(";");
            s = "";
            for (i = 0; i < list.length; i++) {
                if (value != list[i])
                    s += list[i] + ';';
            }
            hfListas.Set("idDispLegal", s);
            gvDispLegais.PerformCallback();
        }

    </script>

    <div style="width: 100%; height: 100%;">
        <dx:ASPxHiddenField ID="hfListas" runat="server" ClientInstanceName="hfListas" OnLoad="hfListas_Load">
        </dx:ASPxHiddenField>
        <dx:ASPxGridView ID="gvPessoa" runat="server" Width="100%" AutoGenerateColumns="False" DataSourceID="odsPessoa" OnCustomCallback="gvPessoa_CustomCallback">
            <Columns>
                <dx:GridViewDataTextColumn FieldName="IdPessoaSituacaoAlvara" VisibleIndex="13" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="ChaveErp" VisibleIndex="14" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Fax" VisibleIndex="15" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Crc" VisibleIndex="16" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="InscricaoEstadual" VisibleIndex="3" Caption="Inscrição Estadual">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataDateColumn FieldName="DataInicioAtividades" VisibleIndex="17" Visible="False">
                </dx:GridViewDataDateColumn>
                <dx:GridViewDataTextColumn FieldName="CxPostal" VisibleIndex="18" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Estado" VisibleIndex="10">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Municipio" VisibleIndex="9" Caption="Município">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Tipo" VisibleIndex="19" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Logradouro" VisibleIndex="7">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Numero" VisibleIndex="5" Caption="Número">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Complemento" VisibleIndex="6">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Bairro" VisibleIndex="8">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Cep" VisibleIndex="4">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Email" VisibleIndex="12">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Telefone" VisibleIndex="11">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Situacao" VisibleIndex="20" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Nome" VisibleIndex="0">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="CpfCnpj" VisibleIndex="1" Caption="CPF/CNPJ">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="CpfCnpjFormatado" VisibleIndex="21" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Cmc" VisibleIndex="2">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="NomeFantasia" VisibleIndex="22" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="IdEnderecoFisico" VisibleIndex="23" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="IdEnderecoCorrespondencia" VisibleIndex="24" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="NomeResponsavel" VisibleIndex="25" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Socio" VisibleIndex="26" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="CodigoBanco" VisibleIndex="27" Visible="False">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="28" Visible="False">
                </dx:GridViewDataTextColumn>
            </Columns>
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="odsPessoa" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.ViPessoaTodasCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsPessoa_Selecting" SelectMethod="SelectByKey" TypeName="FEESC.Model.BLL.Siatu.ViPessoaTodasBLL" UpdateMethod="Update">
            <SelectParameters>
                <asp:Parameter Name="AKey" Type="Object" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <br />
        <table>
            <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Detalhes da penalidade:">
                    </dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxComboBox ID="cbPenalidade" runat="server" DataSourceID="odsPenalidadeTipo" TextField="Descricao" ValueField="Id" ClientInstanceName="cbPenalidade">
                    </dx:ASPxComboBox>
                </td>
                <td>
                    <dx:ASPxButton ID="ASPxButton1" runat="server" Text="Adicionar" AutoPostBack="False">
                        <ClientSideEvents Click="function(s, e) {
	AddPenalidadesInList(cbPenalidade.GetValue());
}" />
                    </dx:ASPxButton>
                </td>
            </tr>
        </table>
        <dx:ASPxGridView ID="gvPenalidades" runat="server" Width="100%" AutoGenerateColumns="False" OnCustomCallback="gvPenalidades_CustomCallback" ClientInstanceName="gvPenalidades" OnLoad="gvPenalidades_Load">
                        <ClientSideEvents CustomButtonClick="function(s, e) {
	gvPenalidades.GetRowValues(e.visibleIndex,'Id',DeletePenalidadeFromList);
}" />
            <Columns>
                <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="1" Width="100px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="3">
                </dx:GridViewDataTextColumn>
                <dx:GridViewCommandColumn Caption="Ações" VisibleIndex="2" Width="60px">
                    <CustomButtons>
                        <dx:GridViewCommandColumnCustomButton ID="btnDelete" Text="Deletar">
                        </dx:GridViewCommandColumnCustomButton>
                    </CustomButtons>
                </dx:GridViewCommandColumn>
            </Columns>
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="odsPenalidadeTipo" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.PenalidadeTipoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.PenalidadeTipoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
        <br />
        <table>
            <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Seleção dos fiscais:">
                    </dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxComboBox ID="cbFiscal" runat="server" DataSourceID="odsFiscais" TextField="Usuario.Nome" ValueField="Id" ClientInstanceName="cbFiscal">
                    </dx:ASPxComboBox>
                </td>
                <td>
                    <dx:ASPxButton ID="ASPxButton2" runat="server" Text="Adicionar" AutoPostBack="False">
                        <ClientSideEvents Click="function(s, e) {
	AddFiscalInList(cbFiscal.GetValue());
}" />
                    </dx:ASPxButton>
                </td>
            </tr>
        </table>
        <dx:ASPxGridView ID="gvFiscais" runat="server" Width="100%" ClientInstanceName="gvFiscais" AutoGenerateColumns="False" OnCustomCallback="gvFiscais_CustomCallback" OnLoad="gvFiscais_Load" KeyFieldName="Id">
            <ClientSideEvents CustomButtonClick="function(s, e) {
	gvFiscais.GetRowValues(e.visibleIndex,'Id',DeleteFiscalFromList);
}" />
            <Columns>
                <dx:GridViewDataTextColumn Caption="Nome" FieldName="Usuario.Nome" VisibleIndex="1">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="0">
                </dx:GridViewDataTextColumn>
                <dx:GridViewCommandColumn Caption="Ações" VisibleIndex="2" Width="60px">
                    <CustomButtons>
                        <dx:GridViewCommandColumnCustomButton ID="btnDel" Text="Deletar">
                        </dx:GridViewCommandColumnCustomButton>
                    </CustomButtons>
                </dx:GridViewCommandColumn>
            </Columns>
            <SettingsPager Visible="False">
            </SettingsPager>
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="odsFiscais" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.FiscalCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.FiscalBLL" UpdateMethod="Update"></asp:ObjectDataSource>
        <br />
        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Ato ou fato constitutivo da infração:">
        </dx:ASPxLabel>
        <dx:ASPxMemo ID="txtAutoInfraDesc" runat="server" Height="71px" Width="100%" ClientInstanceName="txtAutoInfraDesc" OnInit="txtAutoInfraDesc_Init">
        </dx:ASPxMemo>
        <br />
        <dx:ASPxLabel ID="ASPxLabel4" runat="server" Text="Descrição:">
        </dx:ASPxLabel>
        <dx:ASPxMemo ID="txtEspecificacao" runat="server" Height="71px" Width="100%" ClientInstanceName="txtEspecificacao">
        </dx:ASPxMemo>
        <br />
        <table>
            <tr>
                <td style="height: 21px">
                    <dx:ASPxLabel ID="ASPxLabel6" runat="server" Text="Auto de infração:">
                    </dx:ASPxLabel>
                </td>
                <td style="height: 21px">
                    <dx:ASPxTextBox ID="txtAutoInfracao" runat="server" Width="170px" ClientInstanceName="txtAutoInfracao" OnInit="txtAutoInfracao_Init">
                    </dx:ASPxTextBox>
                </td>
            </tr>
        </table>
        <br />
        <table>
            <tr>
                <td>
                    <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="Dispositivo Legal:">
                    </dx:ASPxLabel>
                </td>
                <td>
                    <dx:ASPxComboBox ID="cbDispLegal" runat="server" DataSourceID="odsDispLegal" TextField="Descricao" ValueField="Id" ClientInstanceName="cbDispLegal">
                    </dx:ASPxComboBox>
                </td>
                <td>
                    <dx:ASPxButton ID="ASPxButton3" runat="server" Text="Adicionar" AutoPostBack="False">
                        <ClientSideEvents Click="function(s, e) {
	AddDispInList(cbDispLegal.GetValue());
}" />
                    </dx:ASPxButton>
                </td>
            </tr>
        </table>
        <dx:ASPxGridView ID="gvDispLegais" runat="server" Width="100%" AutoGenerateColumns="False" OnCustomCallback="gvDispLegais_CustomCallback" ClientInstanceName="gvDispLegais" OnLoad="gvDispLegais_Load">
                        <ClientSideEvents CustomButtonClick="function(s, e) {
	gvDispLegais.GetRowValues(e.visibleIndex,'Id',DeleteDispFromList);
}" />
            <Columns>
                <dx:GridViewDataTextColumn Caption="Código" FieldName="Codigo" VisibleIndex="0" Width="100px">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="1">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="2">
                </dx:GridViewDataTextColumn>
                                <dx:GridViewCommandColumn Caption="Ações" VisibleIndex="2" Width="60px">
                    <CustomButtons>
                        <dx:GridViewCommandColumnCustomButton ID="btnDelet" Text="Deletar">
                        </dx:GridViewCommandColumnCustomButton>
                    </CustomButtons>
                </dx:GridViewCommandColumn>
            </Columns>
        </dx:ASPxGridView>
        <asp:ObjectDataSource ID="odsDispLegal" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.FiscalizDispositivoLegalBLL"></asp:ObjectDataSource>
        <br />
        <dx:ASPxButton ID="ASPxButton4" runat="server" Text="Concluir" AutoPostBack="False">
            <ClientSideEvents Click="function(s, e) {
	cbConcluir.PerformCallback();
}" />
        </dx:ASPxButton>
        <dx:ASPxCallback ID="cbConcluir" runat="server" ClientInstanceName="cbConcluir" OnCallback="cbConcluir_Callback">
        </dx:ASPxCallback>

    </div>
</asp:Content>
