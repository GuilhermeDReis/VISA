<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="AvisoVerbal.aspx.cs" Inherits="Visa.Pages.Autos.AvisoVerbal" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>
<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <style type="text/css">
        .divTbCpfPessoa {
            float: left;
            margin-right: 5px;
        }
    </style>

    <script type="text/javascript">
        function AvisoVerbalValida(s, e) {
            if (ASPxClientEdit.ValidateGroup('AvisoVerbalGroup')) {
                loadAvisoVerbal.Show();
                cbpAvisoVerbal.PerformCallback(s, e);
                loadAvisoVerbal.Hide();
            }
        }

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

    <dx:ASPxCallbackPanel ID="cbpAvisoVerbal" ClientInstanceName="cbpAvisoVerbal" runat="server" Width="100%" OnCallback="cbpAvisoVerbal_Callback" Height="100%">
        <ClientSideEvents EndCallback="function(s, e) {

            var sucesso = s.cpSucesso;
            if(sucesso == 'erro') {
                ApresentarMensagemPopup(s.cpMensagem, 'Erro', 400, 'erro');
            } else if(sucesso == 'sucesso') {
                ApresentarMensagemPopup(s.cpMensagem, 'Sucesso', 400, 'ok');
            } else if (sucesso == 'info') {
                ApresentarMensagemPopup(s.cpMensagem, 'Informação', 400, 'informacao');
            } else if (sucesso == '') { }




/*
	var erro = s.cpSucesso;
            alert(s.cpPessoaVazia);
	if (erro == true) {
		alert(&quot;Gravado com sucesso!&quot;);
	} 

	var pessoaVazia = s.cpPessoaVazia;
	if(pessoaVazia == true) {
		alert(&quot;Não há uma pessoa selecionada!&quot;);
	}*/
}" />

        <PanelCollection>
            <dx:PanelContent runat="server">
                <dx:ASPxLoadingPanel ID="loadAvisoVerbal" runat="server" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
                    CssPostfix="Office2010Blue" ImageSpacing="5px" ClientInstanceName="loadAvisoVerbal">
                    <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                    </Image>
                </dx:ASPxLoadingPanel>
                <dx:ASPxFormLayout ID="ASPxFormLayout1" runat="server" AlignItemCaptionsInAllGroups="True" Width="100%" ShowItemCaptionColon="False" Height="100%">
                    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="800" />
                    <Items>
                        <dx:LayoutGroup Caption="" ColCount="2" ShowCaption="False" Width="100%">
                            <Paddings PaddingTop="10px" />
                            <Items>
                                <dx:LayoutItem Caption="CPF/CNPJ:" HorizontalAlign="Left" ColSpan="2">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <div class="divTbCpfPessoa">
                                                <dx:ASPxTextBox ID="tbCpfPessoa" runat="server" ClientInstanceName="tbCpfPessoa" Theme="MetropolisBlue" Height="16px" Width="250px" MaxLength="18" >
                                                    <ClientSideEvents KeyPress="function(s,e){AplicarMascaraCpfCnpj(s);}" />
                                                    <ValidationSettings Display="Dynamic" ValidationGroup="AvisoVerbalGroup">
                                                        <RequiredField ErrorText="*Informe um CPF/CNPJ." IsRequired="True" />
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </div>
                                            <dx:ASPxButton ID="pesquisarPessoa" runat="server" AutoPostBack="False" ClientInstanceName="pesquisarPessoa" Text="Pesquisar" Theme="MetropolisBlue" HorizontalAlign="Left">
                                                <ClientSideEvents Click="function(s, e) {
	                                                                        cbpAvisoVerbal.PerformCallback('pesquisarPessoa');
                                                                        }" />
                                            </dx:ASPxButton>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Nome do autuado:">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxTextBox ID="tbPessoaSelecionada" runat="server" ClientInstanceName="tbPessoaSelecionada" Enabled="False" Theme="MetropolisBlue" Width="250px">
                                            </dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                            </Items>
                        </dx:LayoutGroup>
                        <dx:LayoutGroup GroupBoxDecoration="HeadingLine" ShowCaption="False" Height="100%">
                            <Items>
                                <dx:LayoutItem Caption="Nome do fiscal:" FieldName="nomeUsuarioLogado">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxTextBox ID="tbNomeFiscal" runat="server" ClientInstanceName="tbNomeFiscal" Enabled="False" OnLoad="tbUsuarioLogado_Load" Theme="MetropolisBlue" Width="40%">
                                            </dx:ASPxTextBox>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Data de retorno:" HorizontalAlign="Left">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxDateEdit ID="DataRetorno" runat="server" ClientInstanceName="DataRetorno" Theme="MetropolisBlue">
                                                <ValidationSettings Display="Dynamic" ValidationGroup="AvisoVerbalGroup">
                                                    <RequiredField ErrorText="*Informe uma Data de Retorno." IsRequired="True" />
                                                </ValidationSettings>
                                            </dx:ASPxDateEdit>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                                <dx:LayoutItem Caption="Aviso:">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxMemo ID="memoAvisoVerbal" runat="server" ClientInstanceName="memoAvisoVerbal" Height="150px" Theme="MetropolisBlue" Width="100%">
                                                <ValidationSettings Display="Dynamic" ValidationGroup="AvisoVerbalGroup">
                                                    <RequiredField ErrorText="*Informe um Aviso." IsRequired="True" />
                                                </ValidationSettings>
                                            </dx:ASPxMemo>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                                <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False">
                                    <LayoutItemNestedControlCollection>
                                        <dx:LayoutItemNestedControlContainer runat="server">
                                            <dx:ASPxButton ID="btnGravarAviso" runat="server" AutoPostBack="False" ClientInstanceName="btnGravarAviso" Text="Gravar" Theme="MetropolisBlue" ValidationGroup="AvisoVerbalGroup">
                                                <ClientSideEvents Click=" 
                                            function(s, e) {
                                                AvisoVerbalValida(s, e);
                                            }
                                            " />
                                            </dx:ASPxButton>
                                        </dx:LayoutItemNestedControlContainer>
                                    </LayoutItemNestedControlCollection>
                                </dx:LayoutItem>
                            </Items>
                        </dx:LayoutGroup>
                    </Items>
                    <Border BorderStyle="None" />

                </dx:ASPxFormLayout>
            </dx:PanelContent>
        </PanelCollection>
    </dx:ASPxCallbackPanel>
</asp:Content>
