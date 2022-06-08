<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="GeraLancamento.aspx.cs" Inherits="Visa.Pages.Administrativo.GeraLancamento" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    
<%--    /*
     PAGINA UTILIZADA PARA TESTAR SERVIÇO LANÇAMENTO
     */--%>

    <dx:ASPxFormLayout ID="flFiltro" runat="server" Theme="MetropolisBlue" UseDefaultPaddings="False" Width="50%" ClientInstanceName="flFiltro">
        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="250" />
        <Items>
            <dx:LayoutGroup Caption="-" ColCount="2" VerticalAlign="NotSet" GroupBoxDecoration="Box">
                <Items>
                  
                    <dx:LayoutItem ShowCaption="True" Caption="At&#233;">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer runat="server">
                               
                              <%--   <dx:ASPxDateEdit ClientInstanceName="cbDataVencimento" Caption="" ClientEnabled="true" ID="cbDataVencimento"
                                     ValidationSettings-ValidationGroup="ValidationFilter" ValidationSettings-RequiredField-IsRequired="true" runat="server" Width="120px" Theme="MetropolisBlue" ValidationSettings-Display="Dynamic">
                                    <CaptionSettings VerticalAlign="Middle" />
                                </dx:ASPxDateEdit>--%>

                                <dx:ASPxTextBox ID="valorLancamento" Caption="Valor Lançamento"  runat="server" Width="170px"></dx:ASPxTextBox>
                                <dx:ASPxTextBox ID="idPessoa" Caption="id Pessoa"  runat="server" Width="170px"></dx:ASPxTextBox>
                                <dx:ASPxTextBox ID="idProcesso" Caption="Id Processo"  runat="server" Width="170px"></dx:ASPxTextBox>

                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>


                </Items>
                <SettingsItems ShowCaption="False" />
            </dx:LayoutGroup>

            <dx:LayoutItem HorizontalAlign="Center" ShowCaption="False" VerticalAlign="Middle">
                <LayoutItemNestedControlCollection>
                    <dx:LayoutItemNestedControlContainer runat="server">
                        <dx:ASPxButton ID="btnCriarBoleto" runat="server" AutoPostBack="False" ClientInstanceName="btnCriarBoleto" OnClick="ASPxButton4_Click" Height="20px" Text="Gerar Boleto" Theme="MetropolisBlue" Width="30px">
                        </dx:ASPxButton>
                    </dx:LayoutItemNestedControlContainer>
                </LayoutItemNestedControlCollection>
            </dx:LayoutItem>




        </Items>
    </dx:ASPxFormLayout>
</asp:Content>
