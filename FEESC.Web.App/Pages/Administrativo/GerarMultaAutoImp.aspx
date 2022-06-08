<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="GerarMultaAutoImp.aspx.cs" Inherits="Visa.Pages.Administrativo.GerarMultaAutoImp" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>




<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxRoundPanel ID="rdpProcesso" runat="server" Theme="Office2010Blue" Width="100%" HeaderText="Processo">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxCallbackPanel ID="cbpProcesso" runat="server" Width="100%" ClientInstanceName="cbpProcesso" OnLoad="cbpProcesso_Load">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table width="100%">
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Nome:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="lbNome" runat="server" Theme="Office2010Blue" ClientInstanceName="lbNome" ReadOnly="True" Width="300px">
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Nº Auto infração:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="lbNumAuto" runat="server" Theme="Office2010Blue" ClientInstanceName="lbNumAuto" ReadOnly="True" Width="300px">
                                        </dx:ASPxTextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="CPF/CNPJ:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="lbCpfCnpj" runat="server" Theme="Office2010Blue" ClientInstanceName="lbCpfCnpj" ReadOnly="True" Width="300px">
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td width="125px" style="height: 15px">
                                        <dx:ASPxLabel ID="ASPxLabel13" runat="server" Text="Fiscal de ciência:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td style="height: 15px">
                                        <dx:ASPxComboBox ID="lbFiscalCiente" runat="server" Theme="Office2010Blue" ClientInstanceName="lbFiscalCiente" ReadOnly="True" Width="300px">
                                        </dx:ASPxComboBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel5" runat="server" Text="CMC:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="lbCmc" runat="server" Theme="Office2010Blue" ClientInstanceName="lbCmc" ReadOnly="True" Width="300px">
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td width="135px">
                                        <dx:ASPxLabel ID="ASPxLabel11" runat="server" Text="Tipo de penalidade:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxComboBox ID="lbTipoPenalidade" runat="server" Theme="Office2010Blue" ClientInstanceName="lbTipoPenalidade" ReadOnly="True" Width="300px">
                                        </dx:ASPxComboBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel7" runat="server" Text="Endereço:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxTextBox ID="lbEndereco" runat="server" Theme="Office2010Blue" ClientInstanceName="lbEndereco" ReadOnly="True" Width="300px">
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="ASPxLabel17" runat="server" Text="Data:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxDateEdit ID="lbData" runat="server" Theme="Office2010Blue" ClientInstanceName="lbData" ReadOnly="True" Width="300px">
                                        </dx:ASPxDateEdit>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 37px">
                                        <dx:ASPxLabel ID="ASPxLabel19" runat="server" Text="Observação:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td colspan="3" style="height: 37px">
                                        <dx:ASPxMemo ID="lbObs" runat="server" Theme="Office2010Blue" ClientInstanceName="lbObs" Height="40px" ReadOnly="True" Width="100%">
                                        </dx:ASPxMemo>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="height: 15px" width="120px">
                                        <dx:ASPxLabel ID="ASPxLabel15" runat="server" Text="Dispositivo legal:" Theme="Office2010Blue" Font-Bold="False">
                                        </dx:ASPxLabel>
                                    </td>
                                    <td colspan="3" style="height: 15px">
                                        <dx:ASPxMemo ID="lbDispLegal" runat="server" Theme="Office2010Blue" ClientInstanceName="lbDispLegal" Height="40px" ReadOnly="True" Width="100%">
                                        </dx:ASPxMemo>
                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxCallbackPanel>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxRoundPanel>
    <dx:ASPxCallbackPanel ID="cbpMulta" runat="server" Width="100%" ClientInstanceName="cbpMulta" OnCallback="cbpMulta_Callback">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <table width="100%">
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel20" runat="server" Text="Nivel da multa:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td width="250">
                            <dx:ASPxComboBox ID="cbNivelMulta" runat="server" Theme="Office2010Blue" ClientInstanceName="cbNivelMulta" Width="250px" DataSourceID="odsNivelMulta" TextField="Nivel" ValueField="Id">
                                <ClientSideEvents SelectedIndexChanged="function(s, e) {
	cbpMulta.PerformCallback();
}" />
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoMulta">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxComboBox>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="lbValores" runat="server" ClientInstanceName="lbValores" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel21" runat="server" Text="Valor da multa:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxSpinEdit ID="seValorMulta" runat="server" ClientInstanceName="seValorMulta" Number="0" Theme="Office2010Blue" Width="250px">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoMulta">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxSpinEdit>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel23" runat="server" Text="Exercício:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxLabel ID="lbExercicio" runat="server" ClientInstanceName="lbExercicio">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                    <tr>
                        <td width="120">
                            <dx:ASPxLabel ID="ASPxLabel24" runat="server" Text="Data de emissão:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="dtVencimento" runat="server" Theme="Office2010Blue" ClientInstanceName="dtVencimento" Width="250px">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoMulta">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxDateEdit>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel25" runat="server" Text="Numero:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbNumero" runat="server" Theme="Office2010Blue" Width="250px" ClientInstanceName="tbNumero">
                                <MaskSettings Mask="&lt;0..1000000000&gt;" />
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoMulta">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel26" runat="server" Text="Observações:" Theme="Office2010Blue">
                            </dx:ASPxLabel>
                        </td>
                        <td colspan="3">
                            <dx:ASPxMemo ID="memoObs" runat="server" Height="71px" Theme="Office2010Blue" Width="100%" ClientInstanceName="memoObs" OnInit="memoObs_Init">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GrupoMulta">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxMemo>
                        </td>
                    </tr>
                </table>
                <div align="center">
                    <br />
                    <dx:ASPxButton ID="btnGravarMulta" runat="server" Text="Gerar multa" AutoPostBack="False" EnableTheming="True" Theme="Office2010Blue" ClientInstanceName="btnGravarMulta">
                        <ClientSideEvents Click="function(s, e) {
		if(ASPxClientEdit.ValidateGroup('GrupoMulta'))
		{
            MostrarFLoadingPanel();
			cbGerarMulta.PerformCallback();
		}
}" />
                        <Image IconID="setup_properties_16x16">
                        </Image>
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbGerarMulta" runat="server" ClientInstanceName="cbGerarMulta" OnCallback="cbGerarMulta_Callback">
                        <ClientSideEvents EndCallback="function(s, e) { EsconderFLoadingPanel(); }" />
                    </dx:ASPxCallback>
                    <asp:ObjectDataSource ID="odsNivelMulta" runat="server" DataObjectTypeName="FEESC.Model.CDL.Siatu.MultaNivelCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="NivelPorFiscal" TypeName="FEESC.Model.BLL.Siatu.MultaNivelBLL" UpdateMethod="Update">
                        <SelectParameters>
                            <asp:Parameter DefaultValue="4" Name="idFical" Type="Int32" />
                        </SelectParameters>
                    </asp:ObjectDataSource>
                </div>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
