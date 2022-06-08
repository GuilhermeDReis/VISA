<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="ConsultaAutos.aspx.cs" Inherits="Visa.Pages.Autos.ConsultaAutos" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <br />
    <script type="text/javascript">
        function cpfCnpj(v) {

            //Remove tudo o que não é dígito
            v = v.replace(/\D/g, "")

            if (v.length <= 13) { //CPF
                //Coloca um ponto entre o terceiro e o quarto dígitos
                v = v.replace(/(\d{3})(\d)/, "$1.$2")

                //Coloca um ponto entre o terceiro e o quarto dígitos
                //de novo (para o segundo bloco de números)
                v = v.replace(/(\d{3})(\d)/, "$1.$2")

                //Coloca um hífen entre o terceiro e o quarto dígitos
                v = v.replace(/(\d{3})(\d{1,2})$/, "$1-$2")

            } else { //CNPJ

                //Coloca ponto entre o segundo e o terceiro dígitos
                v = v.replace(/^(\d{2})(\d)/, "$1.$2")

                //Coloca ponto entre o quinto e o sexto dígitos
                v = v.replace(/^(\d{2})\.(\d{3})(\d)/, "$1.$2.$3")

                //Coloca uma barra entre o oitavo e o nono dígitos
                v = v.replace(/\.(\d{3})(\d)/, ".$1/$2")

                //Coloca um hífen depois do bloco de quatro dígitos
                v = v.replace(/(\d{4})(\d)/, "$1-$2")
            }
            return v

        }

        function execmascara() {
            v_obj.SetText(cpfCnpj(v_obj.GetText()));
        }

        function AplicarMascaraCpfCnpj(o, f) {
            v_obj = o
            v_fun = f
            setTimeout('execmascara()', 1)
        }
    </script>
    <dx:ASPxCallbackPanel ID="cbpMenuLateral" ClientInstanceName="cbpMenuLateral" runat="server" Collapsible="true" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue">
        <ClientSideEvents Init="function(s, e) {
	    cbpMenuLateral.Toggle(); 
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxNavBar ID="nbOpcoes" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="350px">
                    <Groups>
                        <dx:NavBarGroup Name="Filtros" Text="Filtros" ToolTip="Filtros">
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="flFiltros" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="100%" AlignItemCaptionsInAllGroups="True">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit"></SettingsAdaptivity>
                                    <Items>
                                        <dx:LayoutGroup Caption="" GroupBoxDecoration="None" Name="Filtros">
                                            <Items>
                                                <dx:LayoutItem Caption="CPF/CNPJ:" Name="cpfCnpj">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxTextBox ID="tbCpfCnpj" runat="server" Theme="MetropolisBlue" Width="170px" MaxLength="18">
                                                                <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCpfCnpj(s);}
" />
                                                            </dx:ASPxTextBox>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem Caption="CMC:">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxTextBox ID="tbCmc" runat="server" Theme="MetropolisBlue" Width="170px">
                                                            </dx:ASPxTextBox>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem Caption="Fiscal:">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxComboBox ID="cbxFiscal" runat="server" ClientInstanceName="cbxFiscais" DataSourceID="fsqlFiscais" OnInit="cbxFiscal_Init" TextField="NOME" Theme="MetropolisBlue" ValueField="ID" ValueType="System.Int32">
                                                                <ClearButton DisplayMode="OnHover">
                                                                </ClearButton>
                                                            </dx:ASPxComboBox>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem Caption="">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxButton ID="btnPesquisar" runat="server" AutoPostBack="False" ClientInstanceName="btnPesquisar" Text="Pesquisar" Theme="MetropolisBlue">
                                                                <ClientSideEvents Click="function(s, e) {
	                                                                gvListaAutos.PerformCallback();
                                                                }" />
                                                            </dx:ASPxButton>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem Caption="Data:">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ID="dtDataInicio" runat="server" ClientInstanceName="dtDataInicio" Theme="MetropolisBlue">
                                                                <ClearButton DisplayMode="OnHover" Visibility="True">
                                                                </ClearButton>
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutItem Caption="Data Final:">
                                                    <LayoutItemNestedControlCollection>
                                                        <dx:LayoutItemNestedControlContainer runat="server">
                                                            <dx:ASPxDateEdit ID="dtDataFinal" runat="server" ClientInstanceName="dtDataFinal" Theme="MetropolisBlue">
                                                                <ClearButton DisplayMode="OnHover" Visibility="True">
                                                                </ClearButton>
                                                            </dx:ASPxDateEdit>
                                                        </dx:LayoutItemNestedControlContainer>
                                                    </LayoutItemNestedControlCollection>
                                                </dx:LayoutItem>
                                                <dx:LayoutGroup Caption="Tipo" GroupBoxDecoration="Box">
                                                    <Items>
                                                        <dx:LayoutItem Caption="Aviso Verbal">
                                                            <LayoutItemNestedControlCollection>
                                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                                    <dx:ASPxCheckBox ID="ckbAvisoVerbal" runat="server" CheckState="Unchecked" ClientInstanceName="ckbAvisoVerbal" Theme="MetropolisBlue">
                                                                    </dx:ASPxCheckBox>
                                                                </dx:LayoutItemNestedControlContainer>
                                                            </LayoutItemNestedControlCollection>
                                                        </dx:LayoutItem>
                                                        <dx:LayoutItem Caption="Auto de Infração">
                                                            <LayoutItemNestedControlCollection>
                                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                                    <dx:ASPxCheckBox ID="ckbAutoInfracao" runat="server" CheckState="Unchecked" ClientInstanceName="ckbAutoInfracao" Theme="MetropolisBlue">
                                                                    </dx:ASPxCheckBox>
                                                                </dx:LayoutItemNestedControlContainer>
                                                            </LayoutItemNestedControlCollection>
                                                        </dx:LayoutItem>
                                                        <dx:LayoutItem Caption="Auto de Intimação">
                                                            <LayoutItemNestedControlCollection>
                                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                                    <dx:ASPxCheckBox ID="ckbAutoIntimacao" runat="server" CheckState="Unchecked" ClientInstanceName="ckbAutoIntimacao" Theme="MetropolisBlue">
                                                                    </dx:ASPxCheckBox>
                                                                </dx:LayoutItemNestedControlContainer>
                                                            </LayoutItemNestedControlCollection>
                                                        </dx:LayoutItem>
                                                    </Items>
                                                </dx:LayoutGroup>
                                            </Items>
                                        </dx:LayoutGroup>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxCallbackPanel ID="cbpConsultaAvisos" ClientInstanceName="cbpConsultaAvisos" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="100%" OnCallback="cbpConsultaAvisos_Callback" OnLoad="cbpConsultaAvisos_Load">
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxGridView ID="gvListaAutos" runat="server" AutoGenerateColumns="False" DataSourceID="fsqlAutos" Theme="MetropolisBlue" Width="100%" OnCustomUnboundColumnData="gvListaAutos_CustomUnboundColumnData" KeyFieldName="ID" ClientInstanceName="gvListaAutos">
                    <Columns>
                        <dx:GridViewCommandColumn SelectAllCheckboxMode="Page" ShowInCustomizationForm="True" ShowSelectCheckbox="True" VisibleIndex="0">
                        </dx:GridViewCommandColumn>
                        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CPF_CNPJ_FORMATADO" ShowInCustomizationForm="True" VisibleIndex="1" UnboundType="String" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="CMC" FieldName="CMC" ShowInCustomizationForm="True" VisibleIndex="2" Width="50px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Fiscal" FieldName="NOME_USUARIO" ShowInCustomizationForm="True" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Observação" FieldName="OBSERVACAO" ShowInCustomizationForm="True" VisibleIndex="5" Width="500px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Nome" FieldName="NOME_PESSOA" ShowInCustomizationForm="True" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Tipo" FieldName="TIPO" ShowInCustomizationForm="True" VisibleIndex="7" Width="100px">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Data" FieldName="DATA" ShowInCustomizationForm="True" VisibleIndex="6" Width="80px">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn ShowInCustomizationForm="True" VisibleIndex="8" Caption="#" Width="10px">
                            <DataItemTemplate>
                                <dx:ASPxButton ID="btVisualizarAuto" runat="server" AutoPostBack="False" OnLoad="btVisualizarAuto_Load" RenderMode="Link" ToolTip="Visualizar Auto">
                                    <Image IconID="actions_show_16x16">
                                    </Image>
                                </dx:ASPxButton>
                            </DataItemTemplate>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ID" ShowInCustomizationForm="True" Visible="False" VisibleIndex="9">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ID_PESSOA" ShowInCustomizationForm="True" Visible="False" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ID_OCORRENCIA" ShowInCustomizationForm="True" Visible="False" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="ID_FISCAL" ShowInCustomizationForm="True" Visible="False" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataCheckColumn Caption="Conc." FieldName="CONCLUIDO_INT" ShowInCustomizationForm="True" UnboundType="Boolean" VisibleIndex="13">
                        </dx:GridViewDataCheckColumn>
                    </Columns>
                </dx:ASPxGridView>
                <dx:ASPxButton ID="ASPxButton1" runat="server" AutoPostBack="False" Text="Concluir" Theme="MetropolisBlue">
                    <ClientSideEvents Click="function(s, e) {
	                                                                cbpConsultaAvisos.PerformCallback('concluir');
                                                                }" />
                </dx:ASPxButton>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <cc1:FSqlDataSource ID="fsqlFiscais" runat="server"></cc1:FSqlDataSource>
    <cc1:FSqlDataSource ID="fsqlAutos" runat="server"></cc1:FSqlDataSource>
</asp:Content>
