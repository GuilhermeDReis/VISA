<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AutoPenalidade.aspx.cs" Inherits="Visa.Pages.AutoPenalidade" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ Register Src="../WebUserControls/Multas.ascx" TagName="Multas" TagPrefix="uc1" %>
<%@ Register Src="../WebUserControls/DispositivoLegal.ascx" TagName="DispositivoLegal"
    TagPrefix="uc2" %>
<%@ Register Src="../WebUserControls/Fiscais.ascx" TagName="Fiscais" TagPrefix="uc3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <asp:MultiView ID="mvPenalidade" runat="server" ActiveViewIndex="0">
        <asp:View ID="ViewPenalidade" runat="server">
            <asp:ObjectDataSource ID="odsTipoPenalidade" runat="server" SelectMethod="Select"
                TypeName="FEESC.Model.BLL.Visa.PenalidadeTipoBLL"></asp:ObjectDataSource>
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="Select"
                TypeName="FEESC.Model.BLL.Visa.PenalidadeItemBLL"></asp:ObjectDataSource>
            <fieldset style="padding: 15px 5px 5px 5px;">
                <legend>Dados Principais</legend>
                <table>
                    <tr>
                        <td>                            
                            <asp:Label ID="lbNroProcessoFisc" runat="server" Text="Processo Fiscalização"></asp:Label>
                        </td>
                        <td style="padding-left: 5px;">
                            <asp:TextBox ID="txtNroProcessoFisc" runat="server" Width="91px" Enabled="False"></asp:TextBox>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label ID="lbAutoPenalidade" runat="server" Text="Auto Penalidade" Visible="False"></asp:Label>
                        </td>
                        <td style="padding-left: 5px;">
                            <asp:TextBox ID="txtAutoPenalidade" runat="server" Width="69px" Visible="False"></asp:TextBox>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label ID="LbDataPenalidade" runat="server" Text="Data emissão"></asp:Label>
                        </td>
                        <td style="padding-left: 5px;">
                            <ext:DateField ID="dtPenalidade" runat="server">
                            </ext:DateField>
                        </td>
                        <td style="padding-left: 10px;">
                            <asp:Label ID="lbHora" runat="server" Text="Hora:" Visible="False"></asp:Label>
                        </td>
                        <td style="padding-left: 5px;">
                            <asp:TextBox ID="txtHora" runat="server" Width="90px" Visible="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </fieldset>
            <fieldset style="padding: 15px 5px 5px 5px;">
                <legend>Detalhes da penalidade</legend>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div style="float: left;">
                            <asp:DropDownList ID="ddlTipoPenalidade" runat="server" DataSourceID="odsTipoPenalidade"
                                DataTextField="Descricao" DataValueField="Id" Height="21px" Width="300px" AutoPostBack="True">
                            </asp:DropDownList>
                        </div>
                        <div style="float: left; padding-left: 5px;">
                            <ext:Button ID="btAddItem" runat="server" Text="Adicionar" AutoPostBack="True" OnClick="btAddItem_Click" />
                        </div>
                        <div style="clear: both; padding-top: 5px; padding-left: 5px;">
                            <asp:GridView ID="GvItemPenalidade" runat="server" AutoGenerateColumns="False" OnRowDeleting="GvItemPenalidade_RowDeleting">
                                <Columns>
                                    <asp:BoundField DataField="PenalidadeTipo" HeaderText="Tipo" SortExpression="PenalidadeTipo">
                                        <ItemStyle Width="200px" />
                                    </asp:BoundField>
                                    <asp:CommandField DeleteText="Remover" ShowDeleteButton="True" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </fieldset>
            <fieldset style="padding: 15px 5px 5px 5px;">
                <legend>Auto de penalidade</legend>
                <ext:TabPanel ID="TabPanelAutoInfracao" runat="server" ActiveTabIndex="0" 
                    Height="300">
                    <Tabs>
                        <ext:Tab ID="TabEntidade" runat="server" Title="Entidade">
                            <Body>
                                <div style="margin-top: 10px; margin-left: 5px;">
                                    <br />
                                    <table>
                                        <tr style="height: 30px; vertical-align: middle">
                                            <td style="padding-right: 5px;">
                                                <asp:Label ID="lbIe" runat="server" Text="Inscrição Estadual:"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtIe" runat="server" Width="150px"></asp:TextBox>
                                            </td>
                                            <td style="padding-left: 10px;">
                                                <asp:Label ID="lbCNPJ1" runat="server" Text="CNPJ:"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtCNPJ1" runat="server" Width="150px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr style="height: 30px">
                                            <td style="padding-right: 5px;">
                                                <asp:Label ID="lbRazao" runat="server" Text="Razão Social"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtRazao" runat="server" Width="300px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr style="height: 30px">
                                            <td>
                                                <asp:Label ID="lbEndereco" runat="server" Text="Endereço"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtEndereco" runat="server" Text="" Width="300"></asp:TextBox>
                                            </td>
                                            <td style="padding-left: 10px;">
                                                <asp:Label ID="lbNumero" runat="server" Text="Nro."></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtNumero" runat="server" Text="" Width="50"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr style="height: 30px">
                                            <td>
                                                <asp:Label ID="lbBairro" runat="server" Text="Bairro: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtBairro" runat="server" Text="" Width="300"></asp:TextBox>
                                            </td>
                                            <td style="padding-left: 10px">
                                                <asp:Label ID="lbCep" runat="server" Text="CEP: "></asp:Label>
                                            </td>
                                            <td style="vertical-align: middle">
                                                <asp:TextBox ID="txtCEP" runat="server" Text="" Width="130px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lbFone" runat="server" Text="Fone: "></asp:Label>
                                            </td>
                                            <td style="vertical-align: middle">
                                                <asp:TextBox ID="txtFone" runat="server" Text="" Width="100"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr style="height: 30px">
                                            <td>
                                                <asp:Label ID="lbEstado" runat="server" Text="Estado: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtEstado" runat="server" Text="" Width="237px"></asp:TextBox>
                                            </td>
                                            <td style="padding-left: 10px;">
                                                <asp:Label ID="lbMunicipio" runat="server" Text="Município: "></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtMunicipio" runat="server" Text="" Width="145px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr style="height: 30px">
                                            <td>
                                                <asp:Label ID="lbReferencia" runat="server" Text="Referência: "></asp:Label>
                                            </td>
                                            <td colspan="5">
                                                <asp:TextBox ID="txtReferencia" runat="server" Width="99%"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr style="height: 30px">
                                            <td>
                                                <asp:Label ID="lbPropResp" runat="server" Text="Prop/Resp: "></asp:Label>
                                            </td>
                                            <td colspan="5">
                                                <asp:TextBox ID="txtPropResp" runat="server" Width="99%"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </Body>
                        </ext:Tab>
                        <ext:Tab ID="TabAtoFato" runat="server" Title="Ato ou fato">
                            <Body>
                                <div style="margin-top: 10px; margin-left: 5px;">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lbAutoInfracao" runat="server" Text="Auto de infração:"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAutoInfracao" runat="server"></asp:TextBox>
                                            </td>
                                            <td style="padding-left: 15px;">
                                                <asp:Label ID="lbAutoIntimacao" runat="server" Text="Auto de intimação:" Visible="False"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAutoIntimacao" runat="server" Visible="False"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                    <fieldset style="padding: 10px 5px 5px 5px; width: 600px">
                                        <legend>Ato ou fato constitutivo da infração</legend>
                                        <asp:TextBox ID="txtAutoInfraDesc" runat="server" Columns="70" Rows="6" TextMode="MultiLine"
                                            Width="96%"></asp:TextBox>
                                    </fieldset>
                                </div>
                            </Body>
                        </ext:Tab>
                        <ext:Tab ID="TabDispLegal" runat="server" Title="Dispositivo legal">
                            <Body>
                                <asp:UpdatePanel ID="Teste" runat="server">
                                    <ContentTemplate>
                                        <uc2:DispositivoLegal ID="DispositivoLegal1" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </Body>
                        </ext:Tab>
                        <ext:Tab ID="TabEspec" runat="server" Title="Especificação">
                            <Body>
                                <div style="margin-top: 10px; margin-left: 5px;">
                                    <fieldset style="padding: 10px 5px 5px 5px; width: 600px">
                                        <legend>Descrição</legend>
                                        <asp:TextBox ID="txtEspecificacao" runat="server" Columns="70" Rows="6" TextMode="MultiLine"
                                            Width="96%"></asp:TextBox>
                                    </fieldset>
                                </div>
                            </Body>
                        </ext:Tab>
                        <ext:Tab ID="TabCiencia" runat="server" Title="Ciência">
                            <Body>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <uc3:Fiscais ID="Fiscais1" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </Body>
                        </ext:Tab>
                    </Tabs>
                </ext:TabPanel>
            </fieldset>
            <div style="padding: 15px 5px 5px 5px;">
                <table width="96%">
                    <tr>
                        <td>
                            <div style="float: left">
                                <asp:Label ID="lbNrAlvara" runat="server" Text="Alvará Sanitário"></asp:Label>
                            </div>
                            <div style="float: left; padding-left: 10px;">
                                <asp:TextBox ID="txtNroAlvara" Enabled="false" runat="server" Style="margin-left: 3"></asp:TextBox>
                            </div>
                        </td>
                        <td style="padding-left: 15px; text-align: right">
                            <ext:Button ID="btGravarPenalidade" runat="server" AutoPostBack="true" OnClick="btGravar_Click"
                                Text="Gravar penalidade">
                            </ext:Button>
                        </td>
                    </tr>
                </table>
            </div>
        </asp:View>
        <asp:View ID="ViewMulta" runat="server">
            <uc1:Multas ID="Multas1" runat="server" />
            <br />
        </asp:View>
    </asp:MultiView>
    <ext:Button ID="btRetornar" AutoPostBack="true" runat="server" Text="Retornar " OnClick="btRetornar_Click">
    </ext:Button>
</asp:Content>
