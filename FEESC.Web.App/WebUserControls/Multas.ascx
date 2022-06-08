<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Multas.ascx.cs" Inherits="Visa.WebUserControls.Multas" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ Register Src="ConsultaImovel.ascx" TagName="ConsultaImovel" TagPrefix="uc1" %>
<%@ Register src="DispositivoLegal.ascx" tagname="DispositivoLegal" tagprefix="uc2" %>

<div style="width: 670px; min-width: 670px">
    <asp:UpdatePanel ID="upMulta" runat="server">
        <ContentTemplate>
            <ext:TabPanel ID="TabPanelMulta" runat="server" ActiveTabIndex="0" Height="490px"
                AutoPostBack="True" OnTabChanged="TabPanelMulta_TabChanged">
                <Tabs>
                    <ext:Tab ID="TabMultas" runat="server" Title="Multa">
                        <Body>
                            <table style="width: 100%;">
                                <tr>
                                    <td colspan="3" 
                                        style="text-align: center; padding-bottom: 10px; padding-top: 5px;">
                                        <asp:Label ID="lbTitulo" runat="server" Font-Bold="true" Font-Size="Medium" Text="Geração de multas"></asp:Label>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 33%;">
                                        <asp:Label ID="nroMulta" runat="server" Text="Nro. Multa: "></asp:Label>
                                        <asp:TextBox ID="txtNroMulta" runat="server" Width="70px"></asp:TextBox>
                                    </td>
                                    <td style="width: 33%;">
                                        <asp:Label ID="lbNroNotificacao" runat="server" Text="Nro. Notificação: "></asp:Label>
                                        <asp:TextBox ID="txtNotificacao" runat="server" Width="70px"></asp:TextBox>
                                    </td>
                                    <td style="width: 33%;">
                                        <div style="float: left;">
                                            <asp:Label ID="lbDataEmissao" runat="server" Text="Dt.Emissão: "></asp:Label>
                                        </div>
                                        <div style="float: left; padding-left: 3px;">
                                            <ext:DateField ID="DtEmissao" runat="server">
                                            </ext:DateField>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                            <hr />
                            <table>
                                <tr>
                                    <td style="padding-bottom: 5px; padding-top: 5px;">
                                        <asp:Label ID="lbFiscal" runat="server" Text="Tipo de fiscalização: "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlFiscal" runat="server" DataSourceID="OdsFiscal" Width="250px"
                                            DataTextField="Nome" DataValueField="Id" AutoPostBack="True" 
                                            onselectedindexchanged="ddlFiscal_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:ObjectDataSource ID="OdsFiscal" runat="server" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.FiscaisBLL">
                                        </asp:ObjectDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding-bottom: 5px; padding-top: 5px;">
                                        <asp:Label ID="lbNivelMulta" runat="server" Text="Nivel: "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlNivelMulta" runat="server" DataSourceID="OdsNivelMulta"
                                            DataTextField="Nivel" DataValueField="Id" OnSelectedIndexChanged="ddlNivelMulta_SelectedIndexChanged"
                                            AutoPostBack="True">
                                        </asp:DropDownList>
                                        <asp:ObjectDataSource ID="OdsNivelMulta" runat="server" SelectMethod="NivelPorFiscal"
                                            TypeName="FEESC.Model.BLL.Siatu.MultaNivelBLL">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="ddlFiscal" Name="idFical" PropertyName="SelectedValue"
                                                    Type="Int32" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding-bottom: 5px; padding-top: 5px;">
                                        <asp:Label ID="lbMotivo" runat="server" Text="Motivo: "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlMotivo" runat="server" DataSourceID="OdsMotivo" DataTextField="Descricao"
                                            DataValueField="Id" Width="500px">
                                        </asp:DropDownList>
                                        <asp:ObjectDataSource ID="OdsMotivo" runat="server" SelectMethod="MotivoPorFiscal"
                                            TypeName="FEESC.Model.BLL.Siatu.MultaMotivoBLL">
                                            <SelectParameters>
                                                <asp:ControlParameter ControlID="ddlFiscal" Name="idFiscal" PropertyName="SelectedValue"
                                                    Type="Int32" />
                                            </SelectParameters>
                                        </asp:ObjectDataSource>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding-bottom: 5px; padding-top: 5px;">
                                        <asp:Label ID="lbSituacao" runat="server" Text="Situação: "></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlSituacaoMotivo" runat="server" DataSourceID="OdsSituacaoMotivo"
                                            DataTextField="Descricao" DataValueField="Id" Width="500px">
                                        </asp:DropDownList>
                                        <asp:ObjectDataSource ID="OdsSituacaoMotivo" runat="server" SelectMethod="Select"
                                            TypeName="FEESC.Model.BLL.Siatu.LancamentoSituacaoMotivoBLL"></asp:ObjectDataSource>
                                    </td>
                                </tr>
                            </table>
                            <hr />
                            <table>
                                <tr>
                                    <td style="padding-bottom: 5px; padding-top: 5px; width: 33%;">
                                        <asp:Label ID="lbExercicio" runat="server" Text="Exercício"></asp:Label>
                                        <asp:TextBox ID="txtExercicio" runat="server"></asp:TextBox>
                                    </td>
                                    <td style="width: 33%;">
                                        <asp:Label ID="lbValor" runat="server" Text="Valor"></asp:Label>
                                        <asp:TextBox ID="txtValor" runat="server"></asp:TextBox><br />
                                        <asp:Label ID="lbSugereValor" ForeColor="Red" Font-Size="Small" runat="server"></asp:Label>
                                    </td>
                                    <td style="width: 33%;">
                                        <div style="float: left;">
                                            <asp:Label ID="lbDtVencto" runat="server" Text="Dt. Vencimento"></asp:Label>
                                        </div>
                                        <div style="float: left; padding-left: 3px;">
                                            <ext:DateField ID="DtVencimentoMulta" runat="server">
                                            </ext:DateField>
                                        </div>
                                    </td>
                                </tr>
                            </table>
                            <asp:Label ID="lbObs" runat="server" Text="Observações"></asp:Label>
                            <asp:TextBox ID="txtObs" runat="server" Width="650px" TextMode="MultiLine" Height="60px"></asp:TextBox>
                            <hr />
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lbDataAceite" runat="server" Text="Data aceite: "></asp:Label>
                                    </td>
                                    <td style="padding-right: 30px;">
                                        <ext:DateField ID="DtAceite" runat="server">
                                        </ext:DateField>
                                    </td>
                                    <td>
                                        <asp:Label ID="lbNotificacao" runat="server" Text="Data notificação: "></asp:Label>
                                    </td>
                                    <td style="padding-right: 30px;">
                                        <ext:DateField ID="DtNotificacao" runat="server">
                                        </ext:DateField>
                                    </td>
                                </tr>
                            </table>
                            <hr />
                            <div style="padding-top: 15px; padding-left: 20px;">
                                <ext:Button ID="btGerarMulta" runat="server" AutoPostBack="true" Text="Gerar Multa"
                                    OnClick="btGerarMulta_Click">
                                </ext:Button>
                            </div>
                        </Body>
                    </ext:Tab>
                    <ext:Tab ID="TabOcorrencia" runat="server" Title="Ocorrências">
                        <Body>
                            <asp:GridView ID="gvOcorrencias" runat="server" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:BoundField DataField="DataOcorrencia" HeaderText="Data" SortExpression="DataOcorrencia" />
                                    <asp:BoundField DataField="MultaMotivo" HeaderText="Motivo" SortExpression="MultaMotivo" />
                                    <asp:BoundField DataField="LancamentoSituacaoMotivo" HeaderText="Situação" SortExpression="LancamentoSituacaoMotivo" />
                                    <asp:BoundField DataField="Observacoes" HeaderText="Observações" SortExpression="Observacoes" />
                                    <asp:BoundField DataField="Usuario" HeaderText="Usuário" SortExpression="Usuario" />
                                </Columns>
                            </asp:GridView>
                        </Body>
                    </ext:Tab>
                    <ext:Tab ID="TabImovel" runat="server" Title="Imóvel">
                        <Body>
                            <div>
                                <uc1:ConsultaImovel ID="ConsultaImovel1" runat="server" />
                            </div>
                        </Body>
                    </ext:Tab>
                    <ext:Tab ID="TabDispositivoLegal" runat="server"  visible="false" Title="Dispositivos Legais">
                        <Body>                            
                            <uc2:DispositivoLegal ID="DisLegal1" runat="server" />                            
                        </Body>
                    </ext:Tab>
                </Tabs>
            </ext:TabPanel>
        </ContentTemplate>
    </asp:UpdatePanel>
</div>
