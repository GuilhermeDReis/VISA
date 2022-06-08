<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AutoIntimacao.aspx.cs" Inherits="Visa.Pages.Fiscalizacao.AutoIntimacao" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript" src="../../Scripts/Utils.js"></script>
    <script type="text/javascript">
        function tbNumIntKeyPress(s, e) {
            somenteNumeros(e);
        }

        function cbAutoIntimCallbackComplete(s, e) {
            if (e.result != 'error') {
                var results = e.result.split(',');
                tbNumInt.SetText(results[1]);
                if (results[1].indexOf('/') != -1) {
                    tbNumInt.SetEnabled(false);
                }
                MostrarAvisoPopupBarra('Auto de intimação salvo com sucesso.');
            }
            else
                ApresentarMensagemPopup(s.cpMensagemErro, 'Atenção', 500, 'aviso');

            delete s.cpMensagemErro;
            loadIntima.Hide();
        }

        function btnGravarIntClick(s, e) {
            if (ASPxClientEdit.ValidateGroup('valIntimacaoGroup')) {
                loadIntima.Show();
                cbAutoIntim.PerformCallback();
            }
        }

        function txtCpfCnpjKeyPress(s, e) {
            somenteNumeros(e);
        }

        function txtCpfCnpjGotFocus(s, e) {
            txtCpfCnpj.SetText(desformatarCPFCNPJ(txtCpfCnpj.GetText()));
        }

        function txtCpfCnpjLostFocus(s, e) {
            txtCpfCnpj.SetText(formatarCPFCNPJ(txtCpfCnpj.GetText()));
        }

        function btnPesquisarCpfCnpjClick(s, e) {
            cbPesquisarPessoa.PerformCallback();
        }

        function cbPesquisarPessoaCallbackComplete(s, e) {
            loadIntima.Hide();
            if (!e.result.contains('error')) {
                txtNomePessoaPesquisada.SetText(e.result);
            }
            else {
                ApresentarMensagemPopup(s.cpMensagemErro, 'Atenção', 500, 'aviso');
            }
        }

        function cbPesquisarPessoaBeginCallback(s, e) {
            loadIntima.Show();
        }

        ///Irregularidade
        var _proximoIdIrreg;
        var nomeHfPropIrreg = 'listaIrregularidades';
        function SalvarIrregularidadeClick(s, e) {
            if (ASPxClientEdit.ValidateGroup('validacaoIrregularidade')) {
                var _listaIrregularidades = ObterListaIrregularidade();
                if (gvIrregularidades.cpIdIrregUpdate != undefined) {
                    AtualizarIrregularidade(_listaIrregularidades);
                } else {
                    InserirIrregularidade(_listaIrregularidades);
                }
                gvIrregularidades.CancelEdit();
            }
        }

        function gvIrregularidadesEndCallback(s, e) {
            var _listaIrregularidades = ObterListaIrregularidade();
            if (gvIrregularidades.cpIdIrregUpdate != undefined) {
                for (var i = 0; i < _listaIrregularidades.length; i++) {
                    if (gvIrregularidades.cpIdIrregUpdate == _listaIrregularidades[i].id) {
                        txtIrregDescricao.SetText(_listaIrregularidades[i].descricao);
                        break;
                    }
                }
            } else if (gvIrregularidades.cpIdIrregDelete != undefined) {
                DeletarIrregularidade(_listaIrregularidades);
            }
        }

        function AtualizarIrregularidade(_listaIrregularidades) {
            for (var i = 0; i < _listaIrregularidades.length; i++) {
                if (gvIrregularidades.cpIdIrregUpdate == _listaIrregularidades[i].id) {
                    _listaIrregularidades[i].descricao = txtIrregDescricao.GetText(_listaIrregularidades[i].descricao);
                    break;
                }
            }
            delete gvIrregularidades.cpIdIrregUpdate;
        }

        function InserirIrregularidade(_listaIrregularidades) {
            if (isNaN(_proximoIdIrreg)) { _proximoIdIrreg = 1; } else { _proximoIdIrreg += 1; }
            _listaIrregularidades.push({
                id: _proximoIdIrreg, descricao: txtIrregDescricao.GetText()
            });
            hfListaIrregularidades.Set(nomeHfPropIrreg, _listaIrregularidades);
        }

        function DeletarIrregularidade(_listaIrregularidades) {
            for (var i = 0; i < _listaIrregularidades.length; i++) {
                if (gvIrregularidades.cpIdIrregDelete == _listaIrregularidades[i].id) {
                    _listaIrregularidades.splice(i, 1);
                    break;
                }
            }
            hfListaIrregularidades.Set(nomeHfPropIrreg, _listaIrregularidades);
            delete gvIrregularidades.cpIdIrregDelete;
            gvIrregularidades.Refresh();
        }

        function ObterListaIrregularidade() {
            var _listaIrregularidades;
            if (hfListaIrregularidades.Contains(nomeHfPropIrreg)) { _listaIrregularidades = hfListaIrregularidades.Get(nomeHfPropIrreg); }
            return _listaIrregularidades;
        }
        ///Fim Irregularidade

        ///Exigencia
        var _proximoIdExig;
        var nomeHfPropExig = 'listaExigencias';
        function SalvarExigenciaClick(s, e) {
            if (ASPxClientEdit.ValidateGroup('validacaoExigencia')) {
                var _listaExigencias = ObterListaExigencia();
                if (gvExigencia.cpIdExigUpdate != undefined) {
                    AtualizarExigencia(_listaExigencias);
                } else {
                    InserirExigencia(_listaExigencias);
                }
                gvExigencia.CancelEdit();
            }
        }

        function gvExigenciaEndCallback(s, e) {
            var _listaExigencias = ObterListaExigencia();
            if (gvExigencia.cpIdExigUpdate != undefined) {
                for (var i = 0; i < _listaExigencias.length; i++) {
                    if (gvExigencia.cpIdExigUpdate == _listaExigencias[i].id) {
                        txtExigDescricao.SetText(_listaExigencias[i].descricao);
                        chkExigPrazoImediato.SetValue(_listaExigencias[i].prazoImediato);
                        txtExigPrazoDias.SetText(_listaExigencias[i].prazoDias);
                        break;
                    }
                }
            } else if (gvExigencia.cpIdExigDelete != undefined) {
                DeletarExigencia(_listaExigencias);
            }
        }

        function AtualizarExigencia(_listaExigencias) {
            for (var i = 0; i < _listaExigencias.length; i++) {
                if (gvExigencia.cpIdExigUpdate == _listaExigencias[i].id) {
                    _listaExigencias[i].descricao = txtExigDescricao.GetText();
                    _listaExigencias[i].prazoImediato = chkExigPrazoImediato.GetValue();
                    _listaExigencias[i].prazoDias = txtExigPrazoDias.GetText();
                    break;
                }
            }
            delete gvExigencia.cpIdExigUpdate;
        }

        function InserirExigencia(_listaExigencias) {
            if (isNaN(_proximoIdExig)) { _proximoIdExig = 1; } else { _proximoIdExig += 1; }
            _listaExigencias.push({
                id: _proximoIdExig,
                descricao: txtExigDescricao.GetText(),
                prazoImediato: chkExigPrazoImediato.GetValue(),
                prazoDias: txtExigPrazoDias.GetText()
            });
            hfListaExigencias.Set(nomeHfPropExig, _listaExigencias);
        }

        function DeletarExigencia(_listaExigencias) {
            for (var i = 0; i < _listaExigencias.length; i++) {
                if (gvExigencia.cpIdExigDelete == _listaExigencias[i].id) {
                    _listaExigencias.splice(i, 1);
                    break;
                }
            }
            hfListaExigencias.Set(nomeHfPropExig, _listaExigencias);
            delete gvExigencia.cpIdExigDelete;
            gvExigencia.Refresh();
        }

        function ObterListaExigencia() {
            var _listaExigencia;
            if (hfListaExigencias.Contains(nomeHfPropExig)) { _listaExigencia = hfListaExigencias.Get(nomeHfPropExig); }
            return _listaExigencia;
        }
        ///Fim Exigencia

    </script>
    <dx:ASPxFormLayout ID="formLayoutIntimacao" runat="server">
        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="800" />
        <Items>
            <dx:LayoutGroup ShowCaption="False" ColCount="3" UseDefaultPaddings="true">
                <Items>
                    <dx:LayoutItem Caption="CPF/CNPJ">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="txtCpfCnpj" ClientInstanceName="txtCpfCnpj" runat="server" Theme="MetropolisBlue">
                                    <ClientSideEvents KeyPress="txtCpfCnpjKeyPress" GotFocus="txtCpfCnpjGotFocus" LostFocus="txtCpfCnpjLostFocus" />
                                    <ValidationSettings ValidationGroup="valIntimacaoGroup">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem ShowCaption="False" HorizontalAlign="Left">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxButton ID="btnPesquisarCpfCnpj" ClientInstanceName="btnPesquisarCpfCnpj" Text="Pesquisar"
                                    UseSubmitBehavior="true" AutoPostBack="False" runat="server" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="btnPesquisarCpfCnpjClick" />
                                </dx:ASPxButton>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Nome pessoa selecionada:">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="txtNomePessoaPesquisada" ClientInstanceName="txtNomePessoaPesquisada"
                                    ClientEnabled="false" runat="server" Theme="MetropolisBlue" />
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:LayoutGroup>
            <dx:LayoutGroup ShowCaption="False" ColCount="3" UseDefaultPaddings="true">
                <Items>
                    <dx:LayoutItem Caption="Número de intimação">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="tbNumInt" ClientInstanceName="tbNumInt" NullText="Caso não seja preenchido, será gerado automaticamente" runat="server" Theme="MetropolisBlue">
                                    <ClientSideEvents KeyPress="tbNumIntKeyPress" />
                                    <ValidationSettings Display="Dynamic">
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Data da intimação">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxDateEdit ID="dtIntimacao" ClientInstanceName="dtIntimacao" runat="server" Theme="MetropolisBlue">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="valIntimacaoGroup">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxDateEdit>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Data de Retorno">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxDateEdit ID="dtIntRetorno" ClientInstanceName="dtIntRetorno" runat="server" Theme="MetropolisBlue">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="valIntimacaoGroup">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxDateEdit>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Nome do Fiscal">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="txtNomeFiscal" ClientEnabled="false"
                                    ClientInstanceName="txtNomeFiscal" runat="server" Theme="MetropolisBlue">
                                    <ValidationSettings Display="Dynamic">
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Width="100%" Caption="Enquadramento">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="memoIntEnquadra" ClientInstanceName="memoIntEnquadra" runat="server" Theme="MetropolisBlue">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="valIntimacaoGroup">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:LayoutGroup>
            <dx:LayoutGroup ShowCaption="False">
                <Items>
                    <dx:LayoutItem Width="100%" ShowCaption="False">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxGridView ID="gvIrregularidades" Caption="Irregularidades" ClientInstanceName="gvIrregularidades" AutoGenerateColumns="False"
                                    KeyFieldName="Id" Width="100%" OnRowDeleting="gvIrregularidades_RowDeleting" OnStartRowEditing="gvIrregularidades_StartRowEditing" runat="server" Theme="MetropolisBlue" OnCommandButtonInitialize="gvIrregularidades_CommandButtonInitialize">
                                    <Columns>
                                        <dx:GridViewCommandColumn ShowEditButton="true" ShowNewButtonInHeader="true" ShowDeleteButton="true" VisibleIndex="0" Width="100px">
                                        </dx:GridViewCommandColumn>
                                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="2">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataMemoColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="1">
                                            <PropertiesMemoEdit Rows="6">
                                                <ValidationSettings Display="Dynamic">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                            </PropertiesMemoEdit>
                                        </dx:GridViewDataMemoColumn>
                                    </Columns>
                                    <SettingsEditing UseFormLayout="true" Mode="PopupEditForm">
                                    </SettingsEditing>
                                    <SettingsText PopupEditFormCaption="Inserir/Alterar Irregularidade" />
                                    <SettingsPopup>
                                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                        <CustomizationWindow HorizontalAlign="WindowCenter" VerticalAlign="WindowCenter" />
                                    </SettingsPopup>
                                    <ClientSideEvents EndCallback="gvIrregularidadesEndCallback" />
                                    <Templates>
                                        <EditForm>
                                            <dx:ASPxMemo ID="txtIrregDescricao" Width="100%" Rows="6" ClientInstanceName="txtIrregDescricao" Caption="Descrição" runat="server" Theme="MetropolisBlue">
                                                <ValidationSettings ValidationGroup="validacaoIrregularidade">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                            </dx:ASPxMemo>
                                            <div style="margin-top: 15px;">
                                                <dx:ASPxButton runat="server" HorizontalAlign="Center" Text="Salvar Irregularidade" AutoPostBack="false" Theme="MetropolisBlue">
                                                    <ClientSideEvents Click="SalvarIrregularidadeClick" />
                                                </dx:ASPxButton>
                                            </div>
                                        </EditForm>
                                    </Templates>
                                </dx:ASPxGridView>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Width="100%" ShowCaption="False">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxGridView ID="gvExigencia" Caption="Exigências" runat="server"
                                    Width="100%" AutoGenerateColumns="False" ClientInstanceName="gvExigencia"
                                    KeyFieldName="Id" OnRowDeleting="gvExigencia_RowDeleting"
                                    OnStartRowEditing="gvExigencia_StartRowEditing" Theme="MetropolisBlue" OnCommandButtonInitialize="gvExigencia_CommandButtonInitialize">
                                    <Columns>
                                        <dx:GridViewCommandColumn ShowEditButton="true" ShowNewButtonInHeader="true" ShowDeleteButton="true" VisibleIndex="0" Width="100px">
                                        </dx:GridViewCommandColumn>
                                        <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" Visible="False" VisibleIndex="1">
                                        </dx:GridViewDataTextColumn>
                                        <dx:GridViewDataMemoColumn Caption="Descrição" FieldName="Descricao" VisibleIndex="2">
                                            <PropertiesMemoEdit Rows="6">
                                                <ValidationSettings Display="Dynamic">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                            </PropertiesMemoEdit>
                                        </dx:GridViewDataMemoColumn>
                                        <dx:GridViewDataCheckColumn Caption="Prazo imediato" FieldName="PrazoImediato" VisibleIndex="3"
                                            Width="100px">
                                        </dx:GridViewDataCheckColumn>
                                        <dx:GridViewDataTextColumn Caption="Prazo de dias" FieldName="PrazoDias" VisibleIndex="4"
                                            Width="100px">
                                            <PropertiesTextEdit>
                                                <MaskSettings Mask="&lt;0..1000&gt;" />
                                                <ValidationSettings Display="Dynamic">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                            </PropertiesTextEdit>
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                    <SettingsBehavior ColumnResizeMode="NextColumn" />
                                    <SettingsEditing Mode="PopupEditForm">
                                    </SettingsEditing>
                                    <SettingsDataSecurity AllowInsert="true" />
                                    <SettingsPopup>
                                        <EditForm HorizontalAlign="WindowCenter" Modal="True" VerticalAlign="WindowCenter" />
                                    </SettingsPopup>
                                    <ClientSideEvents EndCallback="gvExigenciaEndCallback" />
                                    <SettingsText PopupEditFormCaption="Inserir/Alterar Exigência" />
                                    <Templates>
                                        <EditForm>
                                            <dx:ASPxMemo ID="txtExigDescricao" Width="100%" Rows="6" ClientInstanceName="txtExigDescricao" Caption="Descrição" runat="server" Theme="MetropolisBlue">
                                                <ValidationSettings ValidationGroup="validacaoExigencia">
                                                    <RequiredField IsRequired="True" />
                                                </ValidationSettings>
                                            </dx:ASPxMemo>
                                            <div style="margin-top: 5px; margin-bottom: 15px;">
                                                <div style="width: 50%; float: left;">
                                                    <dx:ASPxTextBox Width="100%" ID="txtExigPrazoDias" ClientInstanceName="txtExigPrazoDias" Caption="Prazo Dias" runat="server" Theme="MetropolisBlue">
                                                        <ValidationSettings ValidationGroup="validacaoExigencia">
                                                            <RequiredField IsRequired="True" />
                                                        </ValidationSettings>
                                                    </dx:ASPxTextBox>
                                                </div>
                                                <div style="width: 50%; float: left;">
                                                    <dx:ASPxCheckBox Width="100%" ID="chkExigPrazoImediato" ClientInstanceName="chkExigPrazoImediato" Text="Prazo Imediato" runat="server" Theme="MetropolisBlue" CheckState="Unchecked">
                                                        <ClientSideEvents CheckedChanged="function(s, e) {
	if (chkExigPrazoImediato.GetChecked()) {
		txtExigPrazoDias.SetText(0);
		txtExigPrazoDias.SetEnabled(false);
} else {
		txtExigPrazoDias.SetEnabled(true);
}
}" />
                                                    </dx:ASPxCheckBox>
                                                </div>
                                            </div>
                                            <div>
                                                <dx:ASPxButton runat="server" HorizontalAlign="Center" Text="Salvar Exigência" AutoPostBack="False" Theme="MetropolisBlue" ValidationGroup="validacaoExigencia">
                                                    <ClientSideEvents Click="SalvarExigenciaClick" />
                                                </dx:ASPxButton>
                                            </div>
                                        </EditForm>
                                    </Templates>
                                </dx:ASPxGridView>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:LayoutGroup>
            <dx:LayoutItem ShowCaption="False" HorizontalAlign="Center" Width="100%">
                <LayoutItemNestedControlCollection>
                    <dx:LayoutItemNestedControlContainer>
                        <dx:ASPxButton ID="btnGravarInt" Text="Gravar" ClientInstanceName="btnGravarInt"
                            ValidationGroup="valIntimacaoGroup" AutoPostBack="False" runat="server" Theme="MetropolisBlue">
                            <ClientSideEvents Click="btnGravarIntClick" />
                        </dx:ASPxButton>
                    </dx:LayoutItemNestedControlContainer>
                </LayoutItemNestedControlCollection>
            </dx:LayoutItem>
        </Items>
    </dx:ASPxFormLayout>
    <dx:ASPxLoadingPanel ID="loadIntima" ClientInstanceName="loadIntima" runat="server" Theme="MetropolisBlue">
        <Image Url="~/App_Themes/MetropolisBlue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <dx:ASPxHiddenField ID="hfListaIrregularidades" runat="server" ClientInstanceName="hfListaIrregularidades">
    </dx:ASPxHiddenField>
    <dx:ASPxHiddenField ID="hfListaExigencias" runat="server" ClientInstanceName="hfListaExigencias">
    </dx:ASPxHiddenField>
    <dx:ASPxCallback ID="cbAutoIntim" runat="server" ClientInstanceName="cbAutoIntim"
        OnCallback="cbAutoIntim_Callback">
        <ClientSideEvents CallbackComplete="cbAutoIntimCallbackComplete" />
    </dx:ASPxCallback>
    <dx:ASPxCallback ID="cbPesquisarPessoa" ClientInstanceName="cbPesquisarPessoa" OnCallback="cbPesquisarPessoa_Callback" runat="server">
        <ClientSideEvents BeginCallback="cbPesquisarPessoaBeginCallback" CallbackComplete="cbPesquisarPessoaCallbackComplete" />
    </dx:ASPxCallback>
</asp:Content>
