<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="CriaFiscalizacao2.aspx.cs" Inherits="Visa.Pages.CriaFiscalizacao2" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    <dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
    <asp:Label ID="Label1" runat="server" Text="Processos" Font-Bold="True"></asp:Label>
    <dx:ASPxGridView ID="grid" runat="server" AutoGenerateColumns="False" ClientInstanceName="grid"
        CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        KeyFieldName="IdProcesso" Width="100%">
        <SettingsText GroupContinuedOnNextPage="(Continua na próxima página)" 
            GroupPanel="Arraste uma coluna aqui para agrupar" 
            EmptyDataRow="Nenhum registro encontrado" />
        <Columns>
            <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0">
                <HeaderStyle HorizontalAlign="Center" />
                <HeaderTemplate>
                    <dx:ASPxCheckBox ID="SelectAllCheckBox0" runat="server" ClientSideEvents-CheckedChanged="function(s, e) { grid.SelectAllRowsOnPage(s.GetChecked()); }"
                        ToolTip="Select/Unselect all rows on the page" />
                </HeaderTemplate>
            </dx:GridViewCommandColumn>
            <dx:GridViewDataHyperLinkColumn ToolTip="Detalhes Processo" VisibleIndex="0">
                <DataItemTemplate>
                    <asp:HyperLink ID="hypLink" runat="server" Text="Detalhes" ToolTip="Número Processo" NavigateUrl="#"
                        onclick=<%#"javascript:window.parent.CreateWindow('{ID}', 'Detalhes', 'Pages/DetalhesFiscalizacao.aspx?ID=" + DataBinder.Eval(Container.DataItem,"IdProcesso").ToString()  + "')" %>
                         Visible="true"></asp:HyperLink>
                </DataItemTemplate>
            </dx:GridViewDataHyperLinkColumn>
            <dx:GridViewDataTextColumn Caption="Número Processo" FieldName="NumProcesso" ToolTip="Número Processo"
                VisibleIndex="0">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Numero" VisibleIndex="1" Caption="Número" ToolTip="Número">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Exercicio" VisibleIndex="2" Caption="Exercício"
                ToolTip="Exercício">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="TipoProcesso" VisibleIndex="3" Caption="Tipo Processo"
                ToolTip="Tipo Processo">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="RazaoSocial" ToolTip="Razão Social"
                VisibleIndex="4">
                <PropertiesTextEdit DisplayFormatString="d">
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Endereco" VisibleIndex="5" Caption="Endereço"
                ToolTip="Endereço">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="IdProcesso" VisibleIndex="6"
                Caption="IdProcesso" ToolTip="IdProcesso" Visible="False">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CEP" FieldName="CEP" ToolTip="CEP" 
                VisibleIndex="7">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Departamento" FieldName="NomeDepartamento" ToolTip="Departamento"
                VisibleIndex="9">
            </dx:GridViewDataTextColumn>
        </Columns>
        <SettingsBehavior AllowSelectByRowClick="True" />
        <SettingsLoadingPanel Text="Carregando&amp;hellip;" />
        <SettingsPager PageSize="30">
            <AllButton Text="All">
            </AllButton>
            <NextPageButton Text="Próximo &gt;">
            </NextPageButton>
            <PrevPageButton Text="&lt; Anterior">
            </PrevPageButton>
        </SettingsPager>
        <Settings ShowFilterRow="True" ShowGroupPanel="True" />
        <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
            </LoadingPanelOnStatusBar>
            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
            </LoadingPanel>
        </Images>
        <ImagesFilterControl>
            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
            </LoadingPanel>
        </ImagesFilterControl>
        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
            <Header ImageSpacing="5px" SortingImageSpacing="5px">
            </Header>
            <LoadingPanel ImageSpacing="5px">
            </LoadingPanel>
        </Styles>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
    </dx:ASPxGridView>
    <br />
    <div style="float: left; padding-right: 5px">
        <asp:Label ID="Label2" runat="server" Text="Fiscais" Font-Bold="True"></asp:Label>
        <dx:ASPxGridView ID="ASPxGridView1" runat="server" AutoGenerateColumns="False" ClientInstanceName="ASPxGridView1"
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
            KeyFieldName="Id" Width="350px">
            <Columns>
                <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0">
                    <HeaderStyle HorizontalAlign="Center" />
                    <HeaderTemplate>
                        <dx:ASPxCheckBox ID="SelectAllCheckBox0" runat="server" ClientSideEvents-CheckedChanged="function(s, e) { ASPxGridView1.SelectAllRowsOnPage(s.GetChecked()); }"
                            ToolTip="Select/Unselect all rows on the page" />
                    </HeaderTemplate>
                </dx:GridViewCommandColumn>
                <dx:GridViewDataTextColumn Caption="Login" FieldName="Login" ToolTip="Login" VisibleIndex="0">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Nome" VisibleIndex="1" Caption="Nome" ToolTip="Nome">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" ToolTip="Id" VisibleIndex="2"
                    Visible="False">
                </dx:GridViewDataTextColumn>
            </Columns>
            <SettingsBehavior AllowSelectByRowClick="True" />
            <SettingsPager PageSize="30">
                <AllButton Text="All">
                </AllButton>
                <NextPageButton Text="Próximo &gt;">
                </NextPageButton>
                <PrevPageButton Text="&lt; Anterior">
                </PrevPageButton>
            </SettingsPager>
            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanelOnStatusBar>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </Images>
            <ImagesFilterControl>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </ImagesFilterControl>
            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                </Header>
                <LoadingPanel ImageSpacing="5px">
                </LoadingPanel>
            </Styles>
            <StylesPager>
                <PageNumber ForeColor="#3E4846">
                </PageNumber>
                <Summary ForeColor="#1E395B">
                </Summary>
            </StylesPager>
            <StylesEditors ButtonEditCellSpacing="0">
                <ProgressBar Height="21px">
                </ProgressBar>
            </StylesEditors>
        </dx:ASPxGridView>
        <dx:ASPxButton ID="ASPxButton1" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
            CssPostfix="Office2003Blue" OnClick="ASPxButton1_Click" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
            Text="Encaminhar Fiscalizações">
            <ClientSideEvents Click="function(s, e) {
	Callback.PerformCallback();
     LoadingPanel.Show();
}" />
        </dx:ASPxButton>
    </div>
    <div style="float: left; padding-right: 5px">
        <asp:Label ID="Label4" runat="server" Text="Setor" Font-Bold="True"></asp:Label>
        <dx:ASPxGridView ID="ASPxGridView2" runat="server" AutoGenerateColumns="False" ClientInstanceName="ASPxGridView2"
            CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
            KeyFieldName="Id" Width="350px">
            <Columns>
                <dx:GridViewCommandColumn ShowSelectCheckbox="True" VisibleIndex="0">
                    <HeaderStyle HorizontalAlign="Center" />
                    <HeaderTemplate>
                        <dx:ASPxCheckBox ID="SelectAllCheckBox0" runat="server" ClientSideEvents-CheckedChanged="function(s, e) { ASPxGridView2.SelectAllRowsOnPage(s.GetChecked()); }"
                            ToolTip="Select/Unselect all rows on the page" />
                    </HeaderTemplate>
                </dx:GridViewCommandColumn>
                <dx:GridViewDataTextColumn Caption="Código" FieldName="CodigoERP" ToolTip="Código"
                    VisibleIndex="0">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn FieldName="Descricao" VisibleIndex="1" Caption="Descrição"
                    ToolTip="Descrição">
                </dx:GridViewDataTextColumn>
                <dx:GridViewDataTextColumn Caption="Id" FieldName="Id" ToolTip="Id" VisibleIndex="2"
                    Visible="False">
                </dx:GridViewDataTextColumn>
            </Columns>
            <SettingsBehavior AllowSelectByRowClick="True" />
            <SettingsPager PageSize="30">
                <AllButton Text="All">
                </AllButton>
                <NextPageButton Text="Próximo &gt;">
                </NextPageButton>
                <PrevPageButton Text="&lt; Anterior">
                </PrevPageButton>
            </SettingsPager>
            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanelOnStatusBar>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </Images>
            <ImagesFilterControl>
                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
                </LoadingPanel>
            </ImagesFilterControl>
            <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
                <Header ImageSpacing="5px" SortingImageSpacing="5px">
                </Header>
                <LoadingPanel ImageSpacing="5px">
                </LoadingPanel>
            </Styles>
            <StylesPager>
                <PageNumber ForeColor="#3E4846">
                </PageNumber>
                <Summary ForeColor="#1E395B">
                </Summary>
            </StylesPager>
            <StylesEditors ButtonEditCellSpacing="0">
                <ProgressBar Height="21px">
                </ProgressBar>
            </StylesEditors>
        </dx:ASPxGridView>
        <dx:ASPxButton ID="ASPxButton2" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
            CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
            Text="Encaminhar outro Setor" OnClick="ASPxButton2_Click">
            <ClientSideEvents Click="function(s, e) {
	Callback.PerformCallback();
     LoadingPanel.Show();
}" />
        </dx:ASPxButton>
    </div>
    <div style="float: left;">
        <asp:Label ID="Label3" runat="server" Text="Observações - Fiscal/Setor" Font-Bold="True"></asp:Label>
        <br />
        <asp:TextBox ID="txtObs" runat="server" TextMode="MultiLine" Height="250" Width="300px"></asp:TextBox>
    </div>
    <div style="clear: both">
    </div>
    <div style="float: left; padding-right: 5px">
    </div>
    <div style="float: left; padding-right: 5px">
    </div>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
        Modal="True" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue"
        ImageSpacing="5px">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
