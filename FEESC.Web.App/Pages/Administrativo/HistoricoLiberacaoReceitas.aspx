<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="HistoricoLiberacaoReceitas.aspx.cs" Inherits="Visa.Pages.Administrativo.HistoricoLiberacaoReceitas" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">

        function OnClick(s, e) {
            ASPxPopupMenu1.ShowAtElement(s.GetMainElement());
        }

        function OnItemClick(s, e) {
            if (e.item.name == "bt1") {
                e.processOnServer = false;
                window.open('../ReceitaLiberacaoParticular.aspx', 'new', 'menubar=no,toolbar=no,statusbar=no,scrollbars=yes,height=700,width=600,left=0,top=0');
            }
            if (e.item.name == "bt2") {
                e.processOnServer = false;
                window.open('../ReceitaLiberacaoParticular.aspx', 'new', 'menubar=no,toolbar=no,statusbar=no,scrollbars=yes,height=700,width=600,left=0,top=0');

            }
        }

    </script>


    <dx:ASPxPopupMenu ID="ASPxPopupMenu1" ClientInstanceName="ASPxPopupMenu1" runat="server" EnableTheming="True" Theme="MetropolisBlue" >
        <%--  <ClientSideEvents ItemClick="OnItemClick" />--%>
        <Items>
            <dx:MenuItem Text="Liberação de Notificação Particular" Target="_blank" Name="bt1" NavigateUrl="~/Pages/ReceitaLiberacaoParticiular.aspx">
            </dx:MenuItem>
            <dx:MenuItem Text="Liberação de Notificação Médicos da Rede" Target="_blank" Name="bt2" NavigateUrl="~/Pages/ReceitaLiberacaoMedicoRede.aspx">
            </dx:MenuItem>
        </Items>
    </dx:ASPxPopupMenu>

    <dx:ASPxGridView ID="gridHistoricoLiberacaoReceitas" KeyFieldName="Id" ClientInstanceName="gridHistoricoLiberacaoReceitas" runat="server" AutoGenerateColumns="False" Width="100%" Theme="MetropolisBlue" DataSourceID="odsGridHistoricoLiberacaoReceitas" EnableTheming="True" >
        <ClientSideEvents DetailRowExpanding="function(s, e) {
	hfLinhaExpandida.Set('index', e.visibleIndex);
}" />
        <SettingsDetail AllowOnlyOneMasterRowExpanded="True" ShowDetailRow="True" />
        <Templates>
            <DetailRow>


                <%--gridTipo--%>
                <dx:ASPxGridView ID="gridLiberacaoTipo" runat="server" ClientInstanceName="gridLiberacaoTipo" AutoGenerateColumns="False" DataSourceID="odsLiberacaoTipo" Theme="MetropolisBlue" Width="100%">

                    <SettingsEditing Mode="PopupEditForm">
                    </SettingsEditing>
                    <Settings ShowTitlePanel="false" />
                    <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
                    <SettingsPopup>
                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                    </SettingsPopup>
                    <Columns>

                        <dx:GridViewDataTextColumn FieldName="NumInicio" VisibleIndex="1" Caption="Número Inicial">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="NumFinal" VisibleIndex="2" Caption="Número Final">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="QtidadeLiberada" VisibleIndex="3" ReadOnly="True" Caption="Total">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>                      
                        <dx:GridViewDataTextColumn FieldName="ReceitaTipo.Descricao" Caption="Categoria" VisibleIndex="0">
                            <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                            <CellStyle ForeColor="#555555">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>

                    </Columns>

                </dx:ASPxGridView>
                <%--gridTipo--%>
            </DetailRow>
        </Templates>


        <SettingsEditing Mode="PopupEditForm">
        </SettingsEditing>
        <Settings ShowTitlePanel="True" ShowFilterRow="True" />
        <SettingsBehavior ColumnResizeMode="NextColumn" ConfirmDelete="True" />
        <SettingsPopup>
            <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
        </SettingsPopup>
        <SettingsSearchPanel Visible="True" />
        <SettingsText Title="Histórico de Liberação de Receitas" />
        <Columns>

            <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" VisibleIndex="0" Width="80px" ShowClearFilterButton="True">
                <HeaderTemplate>

                    <dx:ASPxButton ID="btnNovo" runat="server" AutoPostBack="False" EnableTheming="True" Text="Novo" Theme="MetropolisBlue" RenderMode="Link">
                        <ClientSideEvents Click="OnClick" />
                    </dx:ASPxButton>

                    <%--Menu--%>
                </HeaderTemplate>
            </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn FieldName="NomeMedicoDentista" VisibleIndex="2" Caption="Nome Médico/Dentista">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataComboBoxColumn Caption="Usuario" FieldName="Usuario.Id" VisibleIndex="3" Visible="False">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="true" />
                <PropertiesComboBox DataSourceID="odsUsuario" TextField="Nome" ValueField="Id">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>

            <dx:GridViewDataComboBoxColumn Caption="Médico Dentista" FieldName="MedicoDentista.Id" VisibleIndex="4" Visible="False">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
                <EditFormSettings Visible="true" />
                <PropertiesComboBox DataSourceID="odsMedicoDentista" TextField="PfPjSiatu.Nome" ValueField="Id">
                    <ValidationSettings Display="Dynamic">
                        <RequiredField IsRequired="True" />
                    </ValidationSettings>
                </PropertiesComboBox>
            </dx:GridViewDataComboBoxColumn>


            <dx:GridViewDataTextColumn FieldName="Observacao" VisibleIndex="7" Caption="Observação">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataDateColumn FieldName="DataHoraLiberacao" VisibleIndex="8" Width="100px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataDateColumn>

            <dx:GridViewDataTextColumn FieldName="Numero" VisibleIndex="1" Width="80px">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Id" VisibleIndex="9" Visible="False">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Usuario.Nome" VisibleIndex="5" Caption="Usuário do sistema">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn Caption="Pessoa Autorizada" FieldName="PfPjSiatu.Nome" VisibleIndex="6">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Cpf/cnpj Autorizado" FieldName="PfPjSiatu.CpfCnpj" VisibleIndex="10">
                <HeaderStyle Font-Bold="True" Font-Size="Small" HorizontalAlign="Left" ForeColor="#336699" />
                <CellStyle ForeColor="#555555">
                </CellStyle>
            </dx:GridViewDataTextColumn>

        </Columns>

    </dx:ASPxGridView>
    <%--### Outros Componentes--%>
    <asp:ObjectDataSource ID="odsGridHistoricoLiberacaoReceitas" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaLista" TypeName="FEESC.Model.BLL.Visa.ReceitaLiberacaoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ReceitaLiberacaoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update" ></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsMedicoDentista" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.MedicoDentistaBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.MedicoDentistaCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsUsuario" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Siatu.SisUsuarioSiatuBLL"></asp:ObjectDataSource>

    <asp:ObjectDataSource ID="odsLiberacaoTipo" runat="server" OldValuesParameterFormatString="original_{0}" SelectMethod="RetornaReceitaTipoPorReceitaLiberacao" TypeName="FEESC.Model.BLL.ReceitaLiberacaoTipoBLL" DataObjectTypeName="FEESC.Model.CDL.Visa.ReceitaLiberacaoTipoCDL" DeleteMethod="Delete" InsertMethod="Insert" UpdateMethod="Update" OnSelecting="odsLiberacaoTipo_Selecting">
        <SelectParameters>
            <asp:Parameter Name="idReceitaLiberacao" Type="Int32" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <dx:ASPxHiddenField ID="hfLinhaExpandida" runat="server" ClientInstanceName="hfLinhaExpandida">
    </dx:ASPxHiddenField>

</asp:Content>
