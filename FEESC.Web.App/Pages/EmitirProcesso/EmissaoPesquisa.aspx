<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="EmissaoPesquisa.aspx.cs" Inherits="Visa.Pages.EmitirProcesso.EmissaoPesquisa" %>

<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ Register Src="~/Pages/Generico/UcNavegador.ascx" TagPrefix="uc1" TagName="UcNavegador" %>

<%@ MasterType VirtualPath="~/Page.Master" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript">
        function SalvarProcessosSelecionadosHiddenField(values) {
            hfListaContribuintesNovosValores.Set('listaSelecionados', values);
            callbackPanelNovosValores.PerformCallback('verificar_processos_selecionados');
        }

        function nvOpcoesEmissao_ItemClick(s, e) {
            if (e.item.name == 'btnDataAss' && rblSituacao.GetValue() == 2)
                popupEncaminhamento.Show();
            else if (e.item.name == 'btnMultiImp' && rblSituacao.GetValue() > 0) {
                verificaVencidos.PerformCallback();
            }
        }
        

        var textSeparator = ";";
        function OnListBoxSelectionChanged(listBox, args) {
            if (args.index == 0)
                args.isSelected ? listBox.SelectAll() : listBox.UnselectAll();
            UpdateSelectAllItemState();
            UpdateText();
        }

        function UpdateSelectAllItemState() {
            IsAllSelected() ? listTipoProcesso.SelectIndices([0]) : listTipoProcesso.UnselectIndices([0]);
        }

        function IsAllSelected() {
            var selectedDataItemCount = listTipoProcesso.GetItemCount() - (listTipoProcesso.GetItem(0).selected ? 0 : 1);
            return listTipoProcesso.GetSelectedItems().length == selectedDataItemCount;
        }

        function UpdateText() {
            var selectedItems = listTipoProcesso.GetSelectedItems();
            cbTipoProcesso.SetText(GetSelectedItemsText(selectedItems));
        }

        function SynchronizeListBoxValues(dropDown, args) {
            listTipoProcesso.UnselectAll();
            var texts = dropDown.GetText().split(textSeparator);
            var values = GetValuesByTexts(texts);
            listTipoProcesso.SelectValues(values);
            UpdateSelectAllItemState();
            UpdateText(); // for remove non-existing texts
        }

        function GetSelectedItemsText(items) {
            var texts = [];
            for (var i = 0; i < items.length; i++)
                if (items[i].index != 0)
                    texts.push(items[i].text);
            return texts.join(textSeparator);
        }

        function GetValuesByTexts(texts) {
            var actualValues = [];
            var item;
            for (var i = 0; i < texts.length; i++) {
                item = listTipoProcesso.FindItemByText(texts[i]);
                if (item != null)
                    actualValues.push(item.value);
            }
            return actualValues;
        }



    </script>

    <dx:ASPxCallbackPanel ID="cbpMenuLateral" DefaultButton="btnPesquisar" runat="server" Collapsible="True" FixedPosition="WindowLeft" FixedPositionOverlap="True" Theme="MetropolisBlue" ClientInstanceName="cbpMenuLateral">
        <ClientSideEvents Init="function(s, e) {
	    cbpMenuLateral.Toggle(); 
}" />
        <SettingsCollapsing ExpandEffect="PopupToRight">
        </SettingsCollapsing>
        <PanelCollection>
            <dx:PanelContent runat="server">




                <dx:ASPxNavBar ID="nvOpcoesEmissao" runat="server" EnableTheming="True" Theme="MetropolisBlue" Width="350px">
                    <ClientSideEvents ItemClick="nvOpcoesEmissao_ItemClick" />
                    <Groups>
                        <dx:NavBarGroup Text="Filtros" ToolTip="Filtros">
                            <ContentTemplate>
                                <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="100%" ClientInstanceName="flFiltro">
                                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
                                    <Items>

                                        <%--#############################--%>

                                        <dx:LayoutItem Caption="Tipo de Processo" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    
                                                    <dx:ASPxDropDownEdit ClientInstanceName="cbTipoProcesso" ID="cbTipoProcesso" Theme="MetropolisBlue" Width="100%" runat="server" AnimationType="None">
                                                        <DropDownWindowStyle BackColor="#99CCFF" />
                                                        <DropDownWindowTemplate>
                                                            <dx:ASPxListBox Width="100%" ID="listTipoProcesso" ClientInstanceName="listTipoProcesso" SelectionMode="CheckColumn"
                                                                runat="server">
                                                                <Border BorderStyle="None" />
                                                                <BorderBottom BorderStyle="None"/>
                                                                <Items>
                                                                    <dx:ListEditItem Text="(Select all)" />
                                                                    <dx:ListEditItem Text="Alvará Sanitário" Value="1" />
                                                                    <dx:ListEditItem Text="Inclusão de RT" Value="2" />
                                                                    <dx:ListEditItem Text="Inclusão de Atividade" Value="3" />
                                                                    <dx:ListEditItem Text="Baixa de RT" Value="4" />
                                                                    <dx:ListEditItem Text="Licença de Transporte" Value="5" />

                                                                </Items>
                                                                <ClientSideEvents SelectedIndexChanged="OnListBoxSelectionChanged" />
                                                            </dx:ASPxListBox>
                                                            <table style="width: 100%">
                                                                <tr>
                                                                    <td style="padding: 4px">
                                                                        <dx:ASPxButton ID="ASPxButton1" AutoPostBack="False" runat="server" Text="Close" Style="float: right">
                                                                            <ClientSideEvents Click="function(s, e){ cbTipoProcesso.HideDropDown(); }" />
                                                                        </dx:ASPxButton>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </DropDownWindowTemplate>
                                                        <ClientSideEvents TextChanged="SynchronizeListBoxValues" DropDown="SynchronizeListBoxValues" />
                                                    </dx:ASPxDropDownEdit>

                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>

                                        <%--#############################--%>

                                        <dx:LayoutItem Caption="Situação" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxRadioButtonList ID="rblSituacao" ClientInstanceName="rblSituacao" Border-BorderStyle="None" Width="100%" runat="server" Theme="MetropolisBlue" ValueType="System.Int32" SelectedIndex="0">
                                                        <%--<ClientSideEvents ValueChanged="function(s, e) { hfListaContribuintesNovosValores.Set('listaSelecionados', ''); hfListaContribuintesNovosValores.Set('qntLinhasSelecionadas', 0) }" />--%>
                                                        <Items>
                                                            <dx:ListEditItem Text="Aguardando Deferimento do Setor Administrativo" Value="0" Selected="true"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Aguardando Emissão" Value="1"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Aguardando Assinatura" Value="2"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Aguardando Retirada" Value="3"></dx:ListEditItem>
                                                            <dx:ListEditItem Text="Todos os Processos" Value="4"></dx:ListEditItem>
                                                        </Items>
                                                        <Border BorderStyle="None" />
                                                    </dx:ASPxRadioButtonList>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="CMC" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox ID="txtCmc" ClientInstanceName="txtCmc" Border-BorderStyle="None" Width="60%" runat="server" Theme="MetropolisBlue" ValueType="System.Int32" SelectedIndex="0">
                                                        <Border BorderStyle="Solid" />
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>


                                        <dx:LayoutItem Caption="Processo" ShowCaption="True" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxTextBox ID="txtProcessoString" ClientInstanceName="txtProcessoString" Border-BorderStyle="None" Width="60%" runat="server" Theme="MetropolisBlue" ValueType="System.Int32" SelectedIndex="0">
                                                        <Border BorderStyle="Solid" />
                                                    </dx:ASPxTextBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings Location="Top"></CaptionSettings>
                                        </dx:LayoutItem>


                                        <%--##########################################--%>



                                        <%--##########################################--%>






                                        <dx:LayoutItem Caption="Somente processos pagos" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxCheckBox ID="cbProcPagos" runat="server" CheckState="Unchecked" Theme="MetropolisBlue">
                                                    </dx:ASPxCheckBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle" />
                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Processos sem email" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxCheckBox ID="cbSemEmail" runat="server" CheckState="Unchecked" Theme="MetropolisBlue">
                                                    </dx:ASPxCheckBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle" />
                                        </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Processos com taxas em Aberto" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxCheckBox ID="cbProcEmAberto" runat="server" CheckState="Unchecked" Theme="MetropolisBlue">
                                                    </dx:ASPxCheckBox>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                            <CaptionSettings VerticalAlign="Middle" />
                                        </dx:LayoutItem>

                                        <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False" VerticalAlign="Middle">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer runat="server">
                                                    <dx:ASPxButton ID="btnPesquisar" ClientInstanceName="btnPesquisar" Theme="MetropolisBlue" runat="server" Text="Pesquisar" AutoPostBack="False">
                                                        <ClientSideEvents Click="function(s, e) {
    cbpMenuLateral.Toggle();                                                     
	gvProcessos.PerformCallback();   
}"></ClientSideEvents>
                                                    </dx:ASPxButton>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                                        </dx:LayoutItem>
                                    </Items>
                                </dx:ASPxFormLayout>
                            </ContentTemplate>
                        </dx:NavBarGroup>
                        <dx:NavBarGroup Text="Ações">
                            <Items>
                                <dx:NavBarItem Name="btnMultiImp" Text="Imprimir processos selecionados" ToolTip="Imprimir processos selecionados">
                                    <Image IconID="print_print_16x16office2013">
                                    </Image>
                                </dx:NavBarItem>
                                <dx:NavBarItem Name="btnDataAss" Text="Encaminhar processos selecionados" ToolTip="Preencher data de assinatura dos processos selecionados">
                                    <Image IconID="actions_edit_16x16devav">
                                    </Image>
                                </dx:NavBarItem>
                            </Items>
                        </dx:NavBarGroup>
                    </Groups>
                </dx:ASPxNavBar>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxCallbackPanel ID="pnGrid" runat="server" Width="100%" ClientInstanceName="pnGrid" Theme="MetropolisBlue">
        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLabel ID="ASPxLabel2" runat="server" Font-Bold="True" Font-Size="X-Large" ForeColor="#0072C6" Text="Processos" Theme="MetropolisBlue">
                </dx:ASPxLabel>
                <dx:ASPxGridView ID="gvProcessos" SettingsText-GroupPanel="Arraste a coluna que deseja agrupar" OnCustomUnboundColumnData="gvProcessos_CustomUnboundColumnData" 
                    OnHtmlRowPrepared="gvProcessos_HtmlRowPrepared" ClientInstanceName="gvProcessos" DataSourceID="FsqlProcesso"
                    runat="server" Theme="MetropolisBlue" Width="100%" KeyFieldName="ID_PROCESSO" SettingsLoadingPanel-Text="Carregando os processos..."
                    SettingsPager-PageSize="20">
                    <Settings ShowFilterRow="true" ShowGroupPanel ="true" />
                     <SettingsBehavior FilterRowMode="OnClick" />
                    <%--                    <ClientSideEvents SelectionChanged="function(s, e) {
                                                            var qntSelecionados = hfListaContribuintesNovosValores.Get('qntLinhasSelecionadas');
                                                            if (e.isSelected) {
                                                                hfListaContribuintesNovosValores.Set('qntLinhasSelecionadas', qntSelecionados + 1);
                                                            } else {
                                                                hfListaContribuintesNovosValores.Set('qntLinhasSelecionadas', qntSelecionados - 1);
                                                            }
                                                        }" />--%>
                    <Columns>
                        <dx:GridViewCommandColumn SelectAllCheckboxMode="None" Width="25px" ShowSelectCheckbox="true" VisibleIndex="1">
                        </dx:GridViewCommandColumn>

                        <dx:GridViewDataTextColumn Caption="Ação" FieldName="Ação" VisibleIndex="1" Width="60px" Name="Ação">
                            <DataItemTemplate>
                                <dx:ASPxButton RenderMode="Link" OnInit="bntVisualizar_Init" ID="bntVisualizar" runat="server" Text="" AutoPostBack="False" ToolTip="Visualizar em nova aba" CssClass="NoStyle">
                                    <Image IconID="actions_show_16x16office2013" ToolTip="Visualizar processo">
                                    </Image>
                                </dx:ASPxButton>
                                <dx:ASPxButton RenderMode="Link" OnInit="btnRetirar_Init" ID="btnRetirar" runat="server" Text="" AutoPostBack="False" ToolTip="Registrar retirada" CssClass="NoStyle">
                                    <Image IconID="tasks_edittask_16x16office2013" ToolTip="Registrar retirada">
                                    </Image>
                                </dx:ASPxButton>
                            </DataItemTemplate>
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn Caption="ID_TIPO_PROCESSO" FieldName="ID_TIPO_PROCESSO" Visible="False" VisibleIndex="13">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_PROCESSO" FieldName="ID_PROCESSO" Visible="False" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="ID_PESSOA" FieldName="ID_PESSOA" Visible="False" VisibleIndex="15">
                        </dx:GridViewDataTextColumn>


                        <dx:GridViewDataTextColumn Caption="Processo" Width="80px" Settings-AutoFilterCondition="Contains" FieldName="PROCESSO" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Razão social" Settings-AutoFilterCondition="Contains" FieldName="PESSOA_NOME" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn Caption="Endereço" Settings-AutoFilterCondition="Contains" FieldName="ENDERECO" UnboundType="String" VisibleIndex="3">
                        </dx:GridViewDataTextColumn>

                        <dx:GridViewDataTextColumn Caption="Tipo do processo" Width="250px" Settings-AutoFilterCondition="Contains" FieldName="TIPO_PROCESSO" VisibleIndex="4">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="CPF/CNPJ" Width="100px" Settings-AutoFilterCondition="Contains" FieldName="CPF_CNPJ" VisibleIndex="5">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Cmc" Width="60px" Settings-AutoFilterCondition="Contains" FieldName="CMC" VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Setor" Width="60px" Settings-AutoFilterCondition="Contains" FieldName="SETOR" UnboundType="String" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataDateColumn Caption="Dt. emissão" FieldName="DATA_EMISSAO" VisibleIndex="8" Width="50px">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                                
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataDateColumn Caption="Dt. validade" FieldName="DATA_VALIDADE" VisibleIndex="9" Width="50px">
                            <PropertiesDateEdit DisplayFormatString="dd/MM/yyyy">
                            </PropertiesDateEdit>
                        </dx:GridViewDataDateColumn>
                        <dx:GridViewDataTextColumn Caption="Placa" Width="50px" Settings-AutoFilterCondition="Contains" FieldName="VEICULO_PLACA" VisibleIndex="10">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Telefone" Settings-AutoFilterCondition="Contains" FieldName="TELEFONE" VisibleIndex="11">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="E-mail" Settings-AutoFilterCondition="Contains" FieldName="EMAIL" VisibleIndex="12">
                        </dx:GridViewDataTextColumn>

                    </Columns>
                    <SettingsPager>
                        <PageSizeItemSettings Items="5, 10, 20, 30, 50" Caption="Itens por página:" Visible="True"></PageSizeItemSettings>
                    </SettingsPager>
                    <GroupSummary>
                        <dx:ASPxSummaryItem FieldName="ID" SummaryType="Count" DisplayFormat="Total: {0}" />
                    </GroupSummary>
                </dx:ASPxGridView>
                <br />
                <dx:ASPxPanel runat="server" Width="265px" Height="25px" ID="ASPxPanel1">
                    <PanelCollection>
                        <dx:PanelContent runat="server">
                            <table style="margin: 1px;">
                                <tr>
                                    <td>
                                        <div style="margin-left: 5px; width: 15px; height: 15px; background-color: LightGoldenrodYellow; border: 1px solid black">
                                        </div>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel runat="server" Text="Processos que estão vencidos" ID="ASPxLabel3"></dx:ASPxLabel>

                                    </td>
                                </tr>
                            </table>
                        </dx:PanelContent>
                    </PanelCollection>

                    <Border BorderColor="Black" BorderWidth="1px"></Border>
                </dx:ASPxPanel>
                <cc1:FSqlDataSource ID="FsqlProcesso" runat="server">
                </cc1:FSqlDataSource>
                <dx:ASPxCallback ID="cbImprimirMult" OnCallback="cbImprimirMult_Callback" ClientInstanceName="cbImprimirMult" runat="server">
                    <ClientSideEvents CallbackComplete="function(s, e) {

    if(s.cpRedirect != null)
        window.open(s.cpRedirect);
    gvProcessos.UnselectRows();
    EsconderFLoadingPanel();
    cbpMenuLateral.Toggle(); 
	gvProcessos.PerformCallback();

    if(s.cpMensagemErro != null)
     	 ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	else if(s.cpMensagem != null)
       	 ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	s.cpMensagem = null;
	s.cpMensagemErro = null;
}" />
                </dx:ASPxCallback>
                <dx:ASPxCallback ID="cbMultAssinatura" OnCallback="cbMultAssinatura_Callback" ClientInstanceName="cbMultAssinatura" runat="server">
                    <ClientSideEvents EndCallback="function(s, e){ EsconderFLoadingPanel();
                            cbpMenuLateral.Toggle(); 
	                        gvProcessos.PerformCallback();

                            if(s.cpMensagemErro != null)
     	                         ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	                        else if(s.cpMensagem != null)
       	                         ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	                        s.cpMensagem = null;
	                        s.cpMensagemErro = null;}" />
                </dx:ASPxCallback>
                <dx:ASPxCallback ID="cbEnviaProcEmail" ClientInstanceName="cbEnviaProcEmail" runat="server" OnCallback="cbEnviaProcEmail_Callback">
                    <ClientSideEvents EndCallback="function(s, e){EsconderFLoadingPanel();
                            cbpMenuLateral.Toggle(); 
	                        gvProcessos.PerformCallback();

                            if(s.cpMensagemErro != null)
     	                         ApresentarMensagemPopup(s.cpMensagemErro,'Erro!',250,'erro');
	                        else if(s.cpMensagem != null)
       	                         ApresentarMensagemPopup(s.cpMensagem,'Mensagem',250,'ok');

	                        s.cpMensagem = null;
	                        s.cpMensagemErro = null;}" />
                </dx:ASPxCallback>
                <table style="margin-top: 5px">
                    <tr>
                        <td>
                            <dx:ASPxButton ID="btnExportPdf" runat="server" Text="Exportar para PDF" Theme="MetropolisBlue" OnClick="btnExportPdf_Click">
                                <Image IconID="export_exporttopdf_16x16office2013">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                        <td style="margin-left: 5px">
                            <dx:ASPxButton ID="btnExportExcel" runat="server" Text="Exportar para Excel" OnClick="btnExportExcel_Click" Theme="MetropolisBlue">
                                <Image IconID="export_exporttoxls_16x16office2013">
                                </Image>
                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
                <br />
                <cc1:FSqlDataSource ID="FsqlAnalises" runat="server"></cc1:FSqlDataSource>
                <dx:ASPxGridViewExporter ID="gdExporter" runat="server" GridViewID="gvProcessos" PaperKind="A4" LeftMargin="0" MaxColumnWidth="250" RightMargin="0">
                </dx:ASPxGridViewExporter>
                <dx:ASPxPopupControl HeaderText="Encaminhamento do processo" ID="popupEncaminhamento" Width="450px" ClientInstanceName="popupEncaminhamento" Theme="MetropolisBlue" Modal="true" runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
                    <ContentCollection>
                        <dx:PopupControlContentControl runat="server">
                            <dx:ASPxRadioButtonList ID="rblEncaminhamento" ClientInstanceName="rblEncaminhamento" runat="server" Border-BorderWidth="0" RepeatDirection="Horizontal" Theme="MetropolisBlue" Width="100%" ValueType="System.String">
                                <Items>
                                    <dx:ListEditItem Text="Assinar documento e aguardar retirada" Value="0" />
                                    <%--<dx:ListEditItem Text="Enviar por e-mail" Value="1" />--%>
                                </Items>
                            </dx:ASPxRadioButtonList>
                            <div style="margin: 5px" align="center">
                                <dx:ASPxButton ID="ASPxButton1" runat="server" Theme="MetropolisBlue" Text="Encaminhar" AutoPostBack="False">
                                    <ClientSideEvents Click="function(s, e) { 
                                        if(rblEncaminhamento.GetValue() == 0)
                                        {
                                           popupEncaminhamento.Hide();
                                           MostrarFLoadingPanel('Carregando...'); 
                                           cbMultAssinatura.PerformCallback();
                                        } 
                                        else if(rblEncaminhamento.GetValue() == 1)
                                        {
                                           popupEncaminhamento.Hide();
                                           MostrarFLoadingPanel('Carregando...'); 
                                           cbEnviaProcEmail.PerformCallback();
                                        }
                                        }" />
                                </dx:ASPxButton>
                            </div>
                        </dx:PopupControlContentControl>
                    </ContentCollection>
                </dx:ASPxPopupControl>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxPopupControl ID="popupRetirada" runat="server" Theme="MetropolisBlue" Width="515px" ClientInstanceName="popupRetirada" HeaderText="Concluir Retirada" Modal="True" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <table>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel8" runat="server" Text="Nome da pessoa que retirou o alvára sanitário: " Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxTextBox ID="tbNomeRet" runat="server" Theme="MetropolisBlue" Width="170px">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GroupRet">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style1">
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <dx:ASPxLabel ID="ASPxLabel9" runat="server" Text="Data em que a pessoa retirou o alvára sanitário: " Theme="MetropolisBlue">
                            </dx:ASPxLabel>
                        </td>
                        <td>
                            <dx:ASPxDateEdit ID="dtDataRet" runat="server" Theme="MetropolisBlue" EditFormat="DateTime">
                                <ValidationSettings Display="Dynamic" ValidationGroup="GroupRet">
                                    <RequiredField IsRequired="True" />
                                </ValidationSettings>
                            </dx:ASPxDateEdit>
                        </td>
                    </tr>
                </table>
                <br />
                <div align="center">
                    <dx:ASPxButton ID="btnGravaRet" runat="server" Text="Gravar" AutoPostBack="False" HorizontalAlign="Center" Theme="MetropolisBlue" VerticalAlign="Middle" ValidationGroup="GroupRet">
                        <ClientSideEvents Click="function(s, e) {
	if (ASPxClientEdit.ValidateGroup('GroupRet'))
    {
		cbGravarRet.PerformCallback();
	}
}" />
                    </dx:ASPxButton>
                    <dx:ASPxCallback ID="cbGravarRet" runat="server" ClientInstanceName="cbGravarRet" OnCallback="cbGravarRet_Callback">
                        <ClientSideEvents CallbackComplete="function(s, e) {
	popupRetirada.Hide();
    gvProcessos.PerformCallback();
}" />
                    </dx:ASPxCallback>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxHiddenField ID="hfIdCont" ClientInstanceName="hfIdCont" runat="server"></dx:ASPxHiddenField>
    <%--<dx:ASPxCallbackPanel SettingsLoadingPanel-Enabled="false" ID="callbackPanelNovosValores" ClientInstanceName="callbackPanelNovosValores" runat="server" Width="100%" OnCallback="callbackPanelNovosValores_Callback">
        <ClientSideEvents EndCallback="function(s, e) {
                                           var execucoes = s.cpExecutar.split('|');
                                           execucoes.forEach(function(item) { eval(item); });
                                       }" />
        <SettingsLoadingPanel Enabled="False"></SettingsLoadingPanel>
        <PanelCollection>
            <dx:PanelContent>
                <dx:ASPxPopupControl ID="popupNovosValoresRazaoSocial" ClientInstanceName="popupNovosValoresRazaoSocial" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" Modal="true" CloseAction="None" Width="500px" runat="server" HeaderText="Razão social com alteração" Theme="MetropolisBlue">
                    <ContentCollection>
                        <dx:PopupControlContentControl>
                            <dx:ASPxHiddenField ID="hfListaContribuintesNovosValores" ClientInstanceName="hfListaContribuintesNovosValores" runat="server">
                                <ClientSideEvents Init="function(s, e) { hfListaContribuintesNovosValores.Set('qntLinhasSelecionadas', 0); }" />
                            </dx:ASPxHiddenField>
                            <table style="width: 100%">
                                <tr>
                                    <td colspan="2">
                                        <dx:ASPxLabel ID="lblProcesso" runat="server" Text="" Font-Bold="true" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 160px">
                                        <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Razão social atual (SIATU):" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="lblRazaoSocialPessoa" runat="server" Text="" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 160px">
                                        <dx:ASPxLabel ID="lblRazaoSocialAlvLicTitulo" runat="server" Text="" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    </td>
                                    <td>
                                        <dx:ASPxLabel ID="lblRazaoSocialAlvLicValor" runat="server" Text="" Theme="MetropolisBlue"></dx:ASPxLabel>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 160px">
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <table style="width: 100%">
                                            <tr>
                                                <td>
                                                    <div align="center">
                                                        <dx:ASPxButton ID="btManterRazaoAtual" runat="server" Text="Alterar a razão social do alvará" Theme="MetropolisBlue" AutoPostBack="false" Width="200px">
                                                            <Image IconID="save_save_16x16gray">
                                                            </Image>
                                                        </dx:ASPxButton>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div align="center">
                                                        <dx:ASPxButton ID="btManterRazaoAlvLic" runat="server" Text="" Theme="MetropolisBlue" AutoPostBack="false" Width="200px">
                                                            <Image IconID="save_saveas_16x16gray">
                                                            </Image>
                                                        </dx:ASPxButton>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </dx:PopupControlContentControl>
                    </ContentCollection>
                </dx:ASPxPopupControl>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>--%>
    <dx:ASPxCallback ClientInstanceName="verificaVencidos" ID="verificaVencidos" OnCallback="verificaVencidos_Callback" runat="server">
        <ClientSideEvents CallbackComplete="function(s,e){if(s.cpExiste != null && s.cpExiste == 'T'){if(confirm('Existem itens vencidos, deseja mesmo imprimir estes itens?'))cbImprimirMult.PerformCallback();}else{cbImprimirMult.PerformCallback();} delete s.cpExiste;}" />
    </dx:ASPxCallback>

      <%--  <dx:ASPxCallback ClientInstanceName="VerificaTipoSelecionadoCallBack" ID="VerificaTipoSelecionadoCallBack" OnCallback="VerificaTipoSelecionadoCallBack_Callback" runat="server">
    </dx:ASPxCallback>--%>
</asp:Content>
