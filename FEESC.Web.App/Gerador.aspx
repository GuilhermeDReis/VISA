<%@ Page Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" Codebehind="Gerador.aspx.cs"
    Inherits="Visa.Gerador" Title="Gerador de código" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<%@ Register Assembly="Coolite.Ext.Web" Namespace="Coolite.Ext.Web" TagPrefix="ext" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    
    <asp:MultiView ID="MultiViewGeraCodigo" runat="server" ActiveViewIndex="0">
        <asp:View ID="ViewSelecionaOwner" runat="server">
            <fieldset>
                <legend>Seleção das tabelas</legend>
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda100">
                        <asp:Label ID="lbNomeOwner" runat="server" Text="Usuário BD: " ToolTip="Somente para bancos Oracle."></asp:Label></div>
                    <div class="divItemLinhaEsquerda">
                        <asp:TextBox ID="txtNomeOwner" runat="server" Width="200px" ToolTip="Somente para bancos Oracle."></asp:TextBox></div>
                </div>
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda100">
                        <asp:Label ID="Label1" runat="server" Text="Nome da tabela: "></asp:Label></div>
                    <div class="divItemLinhaEsquerda">
                        <asp:TextBox ID="txtNomeTabela" runat="server" Width="200px"></asp:TextBox></div>
                    <div class="divItemLinhaEsquerda">
                        <asp:Button ID="btListarTabelas" runat="server" Text="Listar tabelas" OnClick="btListarTabelas_Click" />
                    </div>
                </div>
            </fieldset>
            <fieldset>
                <legend>Configuração dos arquivos de gerados</legend>
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda">
                        <asp:Label ID="Label2" runat="server" Text="Namespace para geração:"></asp:Label>
                    </div>
                    <div class="divItemLinhaEsquerda">
                        <asp:TextBox ID="txtNamespace" runat="server" Width="200px" ToolTip="Caso não seja informado, o namespace conterá somente o nome da classe."></asp:TextBox>
                    </div>
                </div>
            </fieldset>
            <fieldset>
                <legend>Seleção das tabelas para geração de código</legend>
                <div class="divLinhas">
                    <asp:GridView ID="GridViewTabelas" Width="100%" runat="server" OnPageIndexChanging="GridViewTabelas_PageIndexChanging"
                        AutoGenerateColumns="False">
                        <Columns>
                            <asp:TemplateField>
                                <EditItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" />
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbxSelecao" runat="server" />
                                </ItemTemplate>
                                <ItemStyle Width="30px" />
                            </asp:TemplateField>
                            <asp:BoundField DataField="TABLE_NAME" HeaderText="Tabela" />
                        </Columns>
                        <EmptyDataTemplate>
                            <asp:Label ID="lbTabelaVazia" runat="server">Não há tabelas</asp:Label>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </fieldset>
            <fieldset>
                <legend>Seleção dos arquvios a serem gerados</legend>
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda">
                        <asp:CheckBox ID="chkboxGerarDependencias" Text="Gerar dependências das tabelas"
                            runat="server" />
                    </div>
                </div>
                <div class="divLinhas">
                    <div class="divItemLinhaEsquerda">
                        <asp:CheckBox ID="chkboxGeraCDL" Text="Gerar CDL" runat="server" />
                    </div>
                    <div class="divItemLinhaEsquerda">
                        <asp:CheckBox ID="chkboxGeraBLL" Text="Gerar BLL" runat="server" />
                    </div>
                    <div class="divItemLinhaEsquerda">
                        <asp:CheckBox ID="chkboxGeraXML" Text="Gerar XML de mapeamento" runat="server" />
                    </div>
                    <div class="divItemLinhaEsquerda">
                        <asp:CheckBox ID="chkboxGerarRelatorios" Text="Gerar Relatórios" runat="server" />
                    </div>
                    <div class="divItemLinhaEsquerda">
                        <asp:CheckBox ID="chkboxGeraControler" Text="Gerar Controlers" runat="server" />
                    </div>
                </div>
            </fieldset>
            <div class="divLinhas">
                <div class="divItemLinhaDireita">
                    <asp:Button ID="LinkMostraMetadado" Text="Próximo" runat="server" OnClick="LinkMostraMetadado_Click" />
                </div>
            </div>
        </asp:View>
        <asp:View ID="ViewConfiguraClasse" runat="server">
            <div class="divTitulo">
                <asp:Label ID="LbConfiguraClasse" runat="server" CssClass="TextoTitulo" Text="Configuração das classes"
                    EnableTheming="False"></asp:Label>
            </div>
            <asp:UpdatePanel ID="UpdatePanelConfiguraClasse" runat="server">
                <ContentTemplate>
                    <fieldset class="fieldsetGerador">
                        <legend>Configuração dos campos</legend>
                        <div class="divLinhas">
                            <div id="divLinha5Item1" class="divItemLinhaEsquerda">
                                <asp:ListBox ID="ListBoxClassesGeradas" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ListBoxClassesGeradas_SelectedIndexChanged"
                                    Width="150px" Height="300px"></asp:ListBox>
                            </div>
                            <div class="divItemLinhaEsquerda">
                                <asp:GridView ID="GridViewCamposTabela" runat="server" AutoGenerateColumns="False"
                                    EnableTheming="True" Font-Size="Small" OnRowDataBound="GridViewCamposTabela_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="PK" SortExpression="ChavePrimaria">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkPK" runat="server" Checked='<%# Bind("ChavePrimaria") %>' Enabled="False" />
                                            </ItemTemplate>
                                            <ControlStyle Width="20px" />
                                            <HeaderStyle Font-Size="Small" />
                                            <ItemStyle Font-Size="Small" Width="20px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nome" SortExpression="Nome">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtNome" runat="server" Text='<%# Bind("Nome") %>' Enabled="False"
                                                    Width="100%"></asp:TextBox>
                                            </ItemTemplate>
                                            <ControlStyle Width="150px" />
                                            <ItemStyle Width="150px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Legenda" SortExpression="Legenda">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtLegenda" runat="server" Text='<%# Bind("Legenda") %>' Width="100%"></asp:TextBox>
                                            </ItemTemplate>
                                            <ControlStyle Width="150px" />
                                            <ItemStyle Width="150px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tipo">
                                            <EditItemTemplate>
                                                &nbsp;
                                            </EditItemTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlTipo" runat="server">
                                                </asp:DropDownList>
                                                <asp:TextBox ID="txtClasse" runat="server" Visible="False" Enabled="False" Width="100%"></asp:TextBox>
                                            </ItemTemplate>
                                            <ControlStyle Width="100px" />
                                            <ItemStyle Width="100px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ordem" SortExpression="Ordem">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtOrdem" runat="server" Text='<%# Bind("Ordem") %>' Width="100%"></asp:TextBox>
                                            </ItemTemplate>
                                            <ControlStyle Width="50px" />
                                            <ItemStyle Width="50px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Itens">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtItens" runat="server" Text='<%# Bind("Itens") %>' Width="100%"></asp:TextBox>
                                            </ItemTemplate>
                                            <ControlStyle Width="50px" />
                                            <ItemStyle Width="50px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Nullable" SortExpression="PermiteNulo">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkNullable" runat="server" Checked='<%# Bind("PermiteNulo") %>'
                                                    Enabled="False" />
                                            </ItemTemplate>
                                            <ControlStyle Width="20px" />
                                            <ItemStyle Width="20px" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </fieldset>
                </ContentTemplate>
            </asp:UpdatePanel>
            <div class="divLinhas">
                <div class="divItemLinhaEsquerda">
                    <asp:Button ID="LinkRetonaPassoOwner" Text="Retornar" runat="server" OnClick="LinkRetonaPassoOwner_Click" />
                </div>
                <div class="divItemLinhaDireita">
                    <asp:Button ID="LinkGerarClasses" Text="Gerar classes" runat="server" OnClick="LinkGerarClasses_Click" />
                </div>
            </div>
        </asp:View>
    </asp:MultiView>
</asp:Content>
