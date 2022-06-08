<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AutoInfracao.aspx.cs" Inherits="Visa.Pages.Fiscalizacao.AutoInfracao" %>

<%@ MasterType VirtualPath="~/Page.Master" %>
<%@ Register Assembly="FEESC.Componentes" Namespace="FEESC.Componentes" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <script type="text/javascript" src="../../Scripts/Utils.js"></script>
    <script type="text/javascript">
        function cbAutoInfraCallbackComplete(s, e) {
            if (!e.result.contains('error')) {
                //hfAutoInfra.Set('idInfracao', e.result);
                MostrarAvisoPopupBarra('Auto de Infração salvo com sucesso.');
                hiddenField.Set('idAutoInfracao', e.result);
            }
            else {
                //MostrarAvisoPopup('O campo observação tem mais de 1000 caracteres.');
                ApresentarMensagemPopup(s.cpMensagemErro, 'Atenção', 500, 'aviso');
                delete s.cpMensagemErro;
            }
        }

        function txtNumInfraKeyPress(s, e) {
            somenteNumeros(e);
        }

        function btnGravarInfraClick(s, e) {
            if (ASPxClientEdit.ValidateGroup('AutoInfracao')) {
                loadAutoInfra.Show();
                cbAutoInfra.PerformCallback();
                loadAutoInfra.Hide();
            }
        }

        function btnPesquisarCpfCnpjClick(s, e) {
            cbPesquisarPessoa.PerformCallback();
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

        function cmbFiscOcorrenciasSelectedIndexChanged(s, e) {
            loadAutoInfra.Show();
            cbpAutoInfra.PerformCallback();
            loadAutoInfra.Hide();
        }

        function cbPesquisarPessoaCallbackComplete(s, e) {
            loadAutoInfra.Hide();
            if (!e.result.contains('error')) {
                txtNomePessoaPesquisada.SetText(e.result);
            }
            else {
                ApresentarMensagemPopup(s.cpMensagemErro, 'Atenção', 500, 'aviso');
            }
        }

        function cbPesquisarPessoaBeginCallback(s, e) {
            loadAutoInfra.Show();
        }

    </script>
    <dx:ASPxFormLayout ID="formLayoutInfracao" runat="server">
        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="800" />
        <Items>
            <dx:LayoutGroup ShowCaption="False" ColCount="3" UseDefaultPaddings="true">
                <Paddings PaddingTop="10px"></Paddings>
                <Items>
                    <dx:LayoutItem Caption="CPF/CNPJ">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="txtCpfCnpj" ClientInstanceName="txtCpfCnpj" runat="server" Theme="MetropolisBlue">
                                    <ClientSideEvents KeyPress="txtCpfCnpjKeyPress" GotFocus="txtCpfCnpjGotFocus" LostFocus="txtCpfCnpjLostFocus" />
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
            <dx:LayoutGroup ShowCaption="False" ColCount="2" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="true" Paddings-PaddingTop="10">
                <Paddings PaddingTop="10px"></Paddings>
                <Items>
                    <dx:LayoutItem Caption="Número da infração">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="txtNumInfra"
                                    ClientInstanceName="txtNumInfra" NullText="Caso não seja preenchido, será gerado automaticamente" runat="server" Theme="MetropolisBlue">
                                    <ClientSideEvents KeyPress="txtNumInfraKeyPress" />
                                    <ValidationSettings Display="Dynamic">
                                    </ValidationSettings>
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Data da infração">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxDateEdit ID="dtInfra" ClientInstanceName="dtInfra" runat="server" Theme="MetropolisBlue">
                                    <ValidationSettings ValidationGroup="AutoInfracao" RequiredField-IsRequired="true" Display="Dynamic" />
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
                    <dx:LayoutItem Width="100%" Caption="Observações do auto de infração">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="memoObsInfra" ClientInstanceName="memoObsInfra"
                                    Rows="8" runat="server" Theme="MetropolisBlue">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="AutoInfracao">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Width="100%" Caption="Enquadramento legal">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxMemo ID="memoEnquadramento" ClientInstanceName="memoEnquadramento"
                                    Rows="8" runat="server" Theme="MetropolisBlue">
                                    <ValidationSettings Display="Dynamic" ValidationGroup="AutoInfracao">
                                        <RequiredField IsRequired="True" />
                                    </ValidationSettings>
                                </dx:ASPxMemo>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem ShowCaption="False" HorizontalAlign="Center" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxButton ID="btnGravarInfra" ClientInstanceName="btnGravarInfra" Text="Gravar"
                                    ValidationGroup="AutoInfracao" AutoPostBack="False" runat="server" Theme="MetropolisBlue">
                                    <ClientSideEvents Click="btnGravarInfraClick" />
                                </dx:ASPxButton>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:LayoutGroup>
        </Items>
    </dx:ASPxFormLayout>
    <dx:ASPxLoadingPanel ID="loadAutoInfra" ClientInstanceName="loadAutoInfra" runat="server" EnableTheming="True" Modal="True" Theme="MetropolisBlue">
        <Image Url="~/App_Themes/MetropolisBlue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
    <dx:ASPxCallback ID="cbAutoInfra" ClientInstanceName="cbAutoInfra" OnCallback="cbAutoInfra_Callback" runat="server">
        <ClientSideEvents CallbackComplete="cbAutoInfraCallbackComplete" />
    </dx:ASPxCallback>
    <dx:ASPxCallback ID="cbPesquisarPessoa" ClientInstanceName="cbPesquisarPessoa" OnCallback="cbPesquisarPessoa_Callback" runat="server">
        <ClientSideEvents BeginCallback="cbPesquisarPessoaBeginCallback" CallbackComplete="cbPesquisarPessoaCallbackComplete" />
    </dx:ASPxCallback>
    <dx:ASPxHiddenField ID="hiddenField" runat="server" ClientInstanceName="hiddenField">
    </dx:ASPxHiddenField>
</asp:Content>
