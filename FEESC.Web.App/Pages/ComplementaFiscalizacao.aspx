<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ComplementaFiscalizacao.aspx.cs"
    Inherits="Visa.Pages.ComplementaFiscalizacao" Title="Untitled Page" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<%@ Register Src="../UserControl/Visa/Selecao/UcSelecaoAto.ascx" TagName="UcSelecaoAto"
    TagPrefix="uc1" %>


<%@ Register Src="../UserControl/Visa/Selecao/UcLookupAto.ascx" TagName="UcLookupAto"
    TagPrefix="uc2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        var linkRenderer = function(value, meta, record) {
            return String.format('<a href=\'DetalhesFiscalizacao.aspx?id={0}' + record.data.IdProcesso + '\' target=\'_blank\' style=\'width: 200px; display:inline-block\'>' + record.data.NumProcesso + '</a>');
        };
    </script>

    <style type="text/css">
        #botoes_atos li
        {
            float: left;
            padding-right: 10px;
        }
        #botoes_atos
        {
            padding-top: 10px;
        }
    </style>
    <asp:MultiView ID="MultiView1" runat="server" ActiveViewIndex="0">
        <asp:View ID="ViewProcessos" runat="server">
            <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetProcessosComplementacao"
                TypeName="FEESC.Model.BLL.Visa.ProcessoComplementacaoBLL" />
            <ext:Store ID="StoreProcessos" runat="server" DataSourceID="ObjectDataSource1">
                <Reader>
                    <ext:JsonReader ReaderID="IdProcesso">
                        <Fields>
                            <ext:RecordField Name="IdProcesso" />
                            <ext:RecordField Name="NumProcesso" />
                            <ext:RecordField Name="TipoProcesso" />
                            <ext:RecordField Name="RazaoSocial" />
                            <ext:RecordField Name="Endereco" />
                            <ext:RecordField Name="CEP" />
                        </Fields>
                    </ext:JsonReader>
                </Reader>
            </ext:Store>
            <ext:GridPanel runat="server" ID="GridPanelProcessos" Title="Complementação de Fiscalização"
                StoreID="StoreProcessos" Height="500" AutoExpandColumn="Endereco" AutoWidth="true">
                <ColumnModel ID="ColumnModel1" runat="server">
                    <Columns>
                        <ext:Column DataIndex="IdProcesso" Header="Processo" Hidden="true" />
                        <ext:Column DataIndex="NumProcesso" Header="Processo" Fixed="true" Width="70">
                            <Renderer Fn="linkRenderer" />
                        </ext:Column>
                        <ext:Column DataIndex="TipoProcesso" Header="Tipo de Processo" Width="150" />
                        <ext:Column DataIndex="RazaoSocial" Header="Nome" Width="150" />
                        <ext:Column ColumnID="Endereco" DataIndex="Endereco" Header="Endereço" />
                        <ext:Column DataIndex="CEP" Header="CEP" Width="70" />
                    </Columns>
                </ColumnModel>
                <SelectionModel>
                    <ext:RowSelectionModel ID="RowSelectionModelProcessos" runat="server" SingleSelect="true" />
                </SelectionModel>
                <BottomBar>
                    <ext:PagingToolbar ID="PagingToolBar1" runat="server" PageSize="20" StoreID="StoreProcessos"
                        DisplayInfo="true" DisplayMsg="Exibindo {0} - {1} de {2} itens" EmptyMsg="Nenhum Processo" />
                </BottomBar>
            </ext:GridPanel>
            <br />
            <asp:Button ID="btProximo1" runat="server" OnClick="btProximo1_Click" Text="Próximo"
                Width="100" /><br />
            <asp:HiddenField ID="HiddenFieldIdProcesso" runat="server" />
            <asp:HiddenField ID="HiddenFieldIdAlvaraSanitario" runat="server" />
            <asp:HiddenField ID="HiddenFieldLicencaTransporte" runat="server" />
        </asp:View>
        <asp:View ID="View2" runat="server" OnActivate="View2_Activate">
            <ext:TabPanel ID="TabPanel1" runat="server" ActiveTabIndex="4" Height="650">
                <Tabs>
                    <ext:Tab ID="TabOcorrencia" runat="server" Title="Ocorrência" IDMode="Legacy">
                        <Body>
                            <div runat="server" style="margin: 5px">
                                <ext:Label ID="Label1" runat="server" Text="Processo">
                                </ext:Label>
                                <br />
                                <ext:TextField ID="TextFieldNumProcesso" runat="server" Width="120" Enabled="false">
                                </ext:TextField>
                                <br />
                                <ext:Label ID="Label12" runat="server" Text="Data da fiscalização">
                                </ext:Label>
                                <br />
                                <ext:DateField ID="DateFieldOcorDataFiscalizacao" runat="server" Width="120" Enabled="false">
                                </ext:DateField>
                                <ext:Label ID="Label5" runat="server" Text="Observações">
                                </ext:Label>
                                <br />
                                <ext:TextArea ID="txtOcorObservacao" runat="server" Height="360" Width="640">
                                </ext:TextArea>
                            </div>
                        </Body>
                    </ext:Tab>
                    <ext:Tab ID="TabAvisoVerbal" runat="server" Title="Aviso Verbal" IDMode="Legacy">
                        <Body>
                            <div id="Div1" runat="server" style="margin: 5px">
                                <ext:Label ID="Label6" runat="server" Text="Data de retorno">
                                </ext:Label>
                                <br />
                                <ext:DateField ID="DateFieldAvisoDataRetorno" runat="server" Width="120">
                                </ext:DateField>
                                <ext:Label ID="Label2" runat="server" Text="Observações do Aviso Verbal">
                                </ext:Label>
                                <br />
                                <ext:TextArea ID="txtAvisoObservacao" runat="server" Height="400" Width="640">
                                </ext:TextArea>
                            </div>
                        </Body>
                    </ext:Tab>
                    <ext:Tab ID="TabIntimacao" runat="server" Title="Auto de Intimação" IDMode="Legacy">
                        <Body>
                            <div id="Div2" runat="server" style="margin: 5px">
                                <ext:Label ID="Label9" runat="server" Text="Número da Intimação">
                                </ext:Label>
                                <br />
                                <ext:NumberField ID="NumberFieldIntimacaoNumero" runat="server" Width="120" AllowDecimals="false">
                                </ext:NumberField>
                                <br />
                                <ext:Label ID="Label7" runat="server" Text="Data da Intimação" Width="120">
                                </ext:Label>
                                <br />
                                <ext:DateField ID="DateFieldIntimacaoDataIntimacao" runat="server" Width="120">
                                </ext:DateField>
                                <ext:Label ID="Label8" runat="server" Text="Data de retorno">
                                </ext:Label>
                                <br />
                                <ext:DateField ID="DateFieldIntimacaoDataRetorno" runat="server" Width="120">
                                </ext:DateField>
                                <ext:Label ID="Label3" runat="server" Text="Enquadramento Legal">
                                </ext:Label>
                                <br />
                                <ext:TextArea ID="txtIntimacaoObservacao" runat="server" Height="95px" Width="640px">
                                </ext:TextArea>
                                <br />
                                <ext:FieldSet ID="FieldSet1" runat="server" Title="Medidas sanitárias exigidas" Width="640">
                                    <Body>
                                        <asp:Button ID="btAdd" runat="server" OnClick="btAdd_Click" Text="Adicionar exigência"
                                            Width="150px" /><br />
                                        <asp:GridView ID="GridExigencias" runat="server" AutoGenerateColumns="False" BorderWidth="1px"
                                            EmptyDataText="Nenhuma exigência encontrada" OnRowDataBound="GridExigencias_RowDataBound"
                                            OnRowDeleting="GridExigencias_RowDeleting" OnRowUpdating="GridExigencias_RowUpdating"
                                            SelectedRowStyle-BackColor="#d4d0c8" OnRowEditing="GridExigencias_RowEditing"
                                            OnRowCancelingEdit="GridExigencias_RowCancelingEdit">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Descri&#231;&#227;o">
                                                    <EditItemTemplate>
                                                        &nbsp;<asp:TextBox ID="txtDescricao" runat="server" Text='<%# Bind("Descricao") %>'
                                                            Width="410"></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbDescricao" runat="server" Text='<%# Bind("Descricao") %>' Width="420px"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Imediato">
                                                    <EditItemTemplate>
                                                        &nbsp;<asp:DropDownList ID="ddlImediato" runat="server" Width="50px" OnDataBound="ddlImediato_DataBound">
                                                            <asp:ListItem Value="1">Sim</asp:ListItem>
                                                            <asp:ListItem Value="0">N&#227;o</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbImediato" runat="server" Width="50px" Text='<%# GetSimNao((bool)Eval("PrazoImediato")) %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Prazo">
                                                    <EditItemTemplate>
                                                        <asp:TextBox ID="txtPrazo" runat="server" Width="40px" Text='<%# Bind("PrazoDias") %>'></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbPrazo" runat="server" Width="50px" Text='<%# Bind("PrazoDias") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="A&#231;&#245;es" ShowHeader="False">
                                                    <EditItemTemplate>
                                                        <asp:LinkButton ID="LinkButtonSalvar" runat="server" CausesValidation="False" CommandName="Update"
                                                            Text="Salvar"></asp:LinkButton>
                                                        <asp:LinkButton ID="LinkButtonCancelar" runat="server" CausesValidation="False" CommandName="Cancel"
                                                            Text="Cancelar"></asp:LinkButton>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="LinkButtonAlterar" runat="server" CausesValidation="False" CommandName="Edit"
                                                            Text="Alterar" Visible="False"></asp:LinkButton>
                                                        <asp:LinkButton ID="LinkButtonExcluir" runat="server" CausesValidation="False" CommandName="Delete"
                                                            Text="Excluir" Visible="False"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <SelectedRowStyle BackColor="#D4D0C8" />
                                        </asp:GridView>
                                    </Body>
                                </ext:FieldSet>
                                <br />
                                <ext:FieldSet ID="FieldSet2" runat="server" Title="Irregularidades" Width="640">
                                    <Body>
                                        <asp:Button ID="Button1" runat="server" Text="Adicionar irregularidades" Width="150px"
                                            OnClick="Button1_Click" /><br />
                                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BorderWidth="1px"
                                            EmptyDataText="Nenhuma irregularidade encontrada" SelectedRowStyle-BackColor="#d4d0c8"
                                            OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowDeleting="GridView1_RowDeleting"
                                            OnRowEditing="GridView1_RowEditing" Width="608px" OnRowDataBound="GridView1_RowDataBound"
                                            OnRowUpdating="GridView1_RowUpdating">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Descri&#231;&#227;o">
                                                    <EditItemTemplate>
                                                        &nbsp;<asp:TextBox ID="txtDescricao2" runat="server" Text='<%# Bind("Descricao") %>'
                                                            Width="410"></asp:TextBox>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbDescricao" runat="server" Text='<%# Bind("Descricao") %>' Width="420px"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="A&#231;&#245;es" ShowHeader="False">
                                                    <EditItemTemplate>
                                                        <asp:LinkButton ID="LinkButtonSalvar" runat="server" CausesValidation="False" CommandName="Update"
                                                            Text="Salvar"></asp:LinkButton>
                                                        <asp:LinkButton ID="LinkButtonCancelar" runat="server" CausesValidation="False" CommandName="Cancel"
                                                            Text="Cancelar"></asp:LinkButton>
                                                    </EditItemTemplate>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="LinkButtonAlterar2" runat="server" CausesValidation="False" CommandName="Edit"
                                                            Text="Alterar" Visible="False"></asp:LinkButton>
                                                        <asp:LinkButton ID="LinkButtonExcluir2" runat="server" CausesValidation="False" CommandName="Delete"
                                                            Text="Excluir" Visible="False"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <SelectedRowStyle BackColor="#D4D0C8" />
                                        </asp:GridView>
                                    </Body>
                                </ext:FieldSet>
                            </div>
                        </Body>
                    </ext:Tab>
                    <ext:Tab ID="TabInfracao" runat="server" Title="Auto de Infração" IDMode="Legacy">
                        <Body>
                            <div id="Div3" runat="server" style="margin: 5px">
                                <ext:Label ID="Label10" runat="server" Text="Número da Infração">
                                </ext:Label>
                                <br />
                                <ext:NumberField ID="NumberFieldInfracaoNumero" runat="server" Width="120" AllowDecimals="false">
                                </ext:NumberField>
                                <br />
                                <ext:Label ID="Label11" runat="server" Text="Data da Infração">
                                </ext:Label>
                                <br />
                                <ext:DateField ID="DateFieldInfracaoDataInfracao" runat="server" Width="120">
                                </ext:DateField>
                                <ext:Label ID="Label4" runat="server" Text="Observações do Auto de Infração">
                                </ext:Label>
                                <br />
                                <ext:TextArea ID="txtInfracaoObservacao" runat="server" Height="187px" Width="640px">
                                </ext:TextArea>
                                <br />
                                <ext:Label ID="Label13" runat="server" Text="Enquadramento Legal">
                                </ext:Label>
                                <br />
                                <ext:TextArea ID="txtEnquadramento" runat="server" Height="157px" Width="640px">
                                </ext:TextArea>
                            </div>
                        </Body>
                    </ext:Tab>
                    <ext:Tab runat="server" Title="Atos" ID="tabAtos">
                        <Body>
                            <div style="padding: 10px;">
                                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                    CssPostfix="Office2010Blue" EnableDefaultAppearance="False" GroupBoxCaptionOffsetX="6px"
                                    GroupBoxCaptionOffsetY="-19px" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                    Width="100%" HeaderText="Atos do processo">
                                    <ContentPaddings PaddingBottom="10px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="10px" />
                                    <HeaderStyle>
                                        <Paddings PaddingBottom="6px" PaddingLeft="9px" PaddingRight="11px" PaddingTop="3px" />
                                    </HeaderStyle>
                                    <PanelCollection>
                                        <dx:PanelContent runat="server">
                                            <uc1:UcSelecaoAto ID="UcSelecaoAto" runat="server" />
                                            <ul id="botoes_atos">
                                                <li>
                                                    <dx:ASPxButton ID="btAdicionarAto" runat="server" Text="Adicionar" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                        OnClick="btAdicionarAto_Click">
                                                    </dx:ASPxButton>
                                                </li>
                                                <li>
                                                    <dx:ASPxButton ID="btRemoverAto" runat="server" Text="Remover" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                                                        CssPostfix="Office2010Blue" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                                                        OnClick="btRemoverAto_Click" Height="22px">
                                                    </dx:ASPxButton>
                                                </li>
                                            </ul>
                                        </dx:PanelContent>
                                    </PanelCollection>
                                </dx:ASPxRoundPanel>
                            </div>
                        </Body>
                    </ext:Tab>
                </Tabs>
            </ext:TabPanel>
            <ext:Checkbox ID="CheckboxFiscalizado" runat="server" BoxLabel="Alterar Status para Fiscalizado">
            </ext:Checkbox>
            <div style="padding-top: 5px; padding-bottom: 5px;">
                <dx:ASPxLabel ID="ASPxLabel1" runat="server" Text="Status da fiscalização">
                </dx:ASPxLabel>
                <dx:ASPxComboBox ID="comboStatusFiscalizacao" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" Spacing="0" SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css"
                    SelectedIndex="0">
                    <Items>
                        <dx:ListEditItem Text="-" Value="0" Selected="True" />
                        <dx:ListEditItem Text="Pendente" Value="1" />
                        <dx:ListEditItem Text="Deferido" Value="2" />
                        <dx:ListEditItem Text="Indeferido" Value="3" />
                    </Items>
                    <ButtonStyle Width="13px">
                    </ButtonStyle>
                    <LoadingPanelStyle ImageSpacing="5px">
                    </LoadingPanelStyle>
                    <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Editors/Loading.gif">
                    </LoadingPanelImage>
                </dx:ASPxComboBox>
            </div>
            <asp:Button ID="btSalvar" runat="server" OnClick="btSalvar_Click" Text="Salvar" Width="100" />
            <asp:Button ID="btCancelar" runat="server" OnClick="btCancelar_Click" Text="Cancelar"
                Width="100" />
            <uc2:UcLookupAto ID="UcLookupAto" runat="server" />
        </asp:View>
    </asp:MultiView>
</asp:Content>
