<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true"
    CodeBehind="AlvaraCoordenacao.aspx.cs" Inherits="Visa.Pages.AlvaraCoordenacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxScheduler.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxScheduler.Controls" TagPrefix="dxwschsc" %>









<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">

    <script type="text/javascript">
        // <![CDATA[
        function btnPersonalizar_Click(s, e) {
            if (gvSelecao.IsCustomizationWindowVisible())
                gvSelecao.HideCustomizationWindow();
            else
                gvSelecao.ShowCustomizationWindow();
        }
        // ]]>

        // <![CDATA[
        function ShowWidgetPanel(widgetPanelUID) {
            var panel = dockManager.GetPanelByUID(widgetPanelUID);
            panel.Show();
        }
        function SetWidgetButtonVisible(widgetName, visible) {
            var button = ASPxClientControl.GetControlCollection().GetByName('widgetButton_' + widgetName);
            button.GetMainElement().className = visible ? '' : 'disabled';
        }
        // ]]>  
    </script>

    <div class="widgetPanel">
        <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
            CssPostfix="Aqua" GroupBoxCaptionOffsetY="-28px" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
            Width="100%" HeaderText="Filtrar Por:" Height="16px">
            <ContentPaddings Padding="14px" />
            <PanelCollection>
                <dx:PanelContent ID="PanelContent1" runat="server">
                    <asp:Repeater runat="server" ID="repeater">
                        <ItemTemplate>
                            <dx:ASPxImage ID="ASPxImage1" runat="server" ImageUrl='<%# string.Format("~/Images/{0}.png", Container.DataItem) %>'
                                Cursor="pointer" ClientInstanceName='<%# "widgetButton_" + Container.DataItem %>'
                                ToolTip='<%# Container.DataItem %>' ClientSideEvents-Click='<%# GetClientButtonClickHandler(Container) %>'>
                            </dx:ASPxImage>
                        </ItemTemplate>
                    </asp:Repeater>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxRoundPanel>
    </div>
    <div style="width: 100%;">
        <div style="width: 370px; float: left;">
            <dx:ASPxDockZone runat="server" ID="ASPxDockZone1" ZoneUID="LeftZone" CssClass="leftZone"
                Width="100%" PanelSpacing="3" Height="20px">
            </dx:ASPxDockZone>
        </div>
        <div style="width: 370px; float: left;">
            <dx:ASPxDockZone ID="ASPxDockZone2" runat="server" Width="100%" Height="20px">
            </dx:ASPxDockZone>
        </div>
        <div style="width: 370px; float: left;">
            <dx:ASPxDockZone ID="ASPxDockZone3" runat="server" Width="100%" Height="20px">
            </dx:ASPxDockZone>
        </div>
    </div>
    <dx:ASPxCallback ID="ASPxCallback2" runat="server" ClientInstanceName="Callback">
        <ClientSideEvents CallbackComplete="function(s, e) { LoadingPanel.Hide(); }" />
    </dx:ASPxCallback>
    <dx:ASPxDockManager runat="server" ID="ASPxDockManager" ClientInstanceName="dockManager">
        <ClientSideEvents PanelShown="function(s, e) { SetWidgetButtonVisible(e.panel.panelUID, false) }"
            PanelCloseUp="function(s, e) { SetWidgetButtonVisible(e.panel.panelUID, true) }" />
    </dx:ASPxDockManager>
    <dx:ASPxDockPanel runat="server" ID="FiltroPanel" PanelUID="Situação do Alvará" HeaderText="Situação do Alvará"
        Width="360px" Height="181px" OwnerZoneUID="LeftZone" VisibleIndex="2" ClientInstanceName="filtroPanel"
        LoadingPanelImagePosition="Top" ShowOnPageLoad="False">
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxRadioButtonList ID="rbListaTipo" runat="server" AutoPostBack="True" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                    CssPostfix="Aqua" RepeatDirection="Vertical" SelectedIndex="0" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                    Width="100%" TextSpacing="2px" Native="True">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="Lista de Alvará Sanitário" Value="0" />
                        <dx:ListEditItem Text="Lista de Alvará Sanitário Vencidos" Value="1" />
                        <dx:ListEditItem Text="Lista de Alvará Sanitário Vencidos Sem Atos" Value="2" />
                        <dx:ListEditItem Text="Lista de Alvará Sanitário Lanc. Pagos/Cancelados" Value="3" />
                        <dx:ListEditItem Text="Lista de Alvará Sanitário Lanc. Abertos" Value="4" />
                    </Items>
                    <ClientSideEvents SelectedIndexChanged="function(s, e) {
	LoadingPanel.Show();
}" />
                </dx:ASPxRadioButtonList>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
            <Content VerticalAlign="Top">
            </Content>
        </Styles>
        <Images SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css">
            <LoadingPanel Url="~/App_Themes/Aqua/Web/Loading.gif">
            </LoadingPanel>
        </Images>
    </dx:ASPxDockPanel>
    <dx:ASPxDockPanel runat="server" ID="DataPanel" PanelUID="Data" HeaderText="Filtro Data"
        OwnerZoneUID="LeftZone" ClientInstanceName="data" VisibleIndex="0" Height="189px"
        LoadingPanelImagePosition="Top" ShowOnPageLoad="False" Width="362px">
        <ContentCollection>
            <dx:PopupControlContentControl>
                <dx:ASPxCheckBox ID="cbFiltroData" runat="server" Checked="false" CheckState="Checked"
                    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" Height="16px"
                    OnCheckedChanged="cbFiltroData_CheckedChanged" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                    Text="Filtrar" TextSpacing="2px" AutoPostBack="True">
                    <ClientSideEvents CheckedChanged="function(s, e) {
                    	LoadingPanel.Show();

}" />
                </dx:ASPxCheckBox>
                <dx:ASPxRadioButtonList ID="rbListaData" runat="server" AutoPostBack="True"
                    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                    SelectedIndex="0" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" Width="100%"
                    TextSpacing="2px" Enabled="False"
                    OnSelectedIndexChanged="rbListaData_SelectedIndexChanged">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="Data Emissão" Value="0" />
                        <dx:ListEditItem Text="Data Petição" Value="1" />
                        <dx:ListEditItem Text="Sem Data Emissão" Value="2" />
                        <dx:ListEditItem Text="Sem Data Petição" Value="3" />
                    </Items>
                    <ClientSideEvents SelectedIndexChanged="function(s, e) {
	LoadingPanel.Show();
}" />
                </dx:ASPxRadioButtonList>
                <div style="width: 64%; height: 39px;">
                    <dx:ASPxLabel ID="ASPxLabel2" runat="server" Text="Data Inicio">
                    </dx:ASPxLabel>
                    <dx:ASPxDateEdit ID="EditDataInicio" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                        CssPostfix="Aqua" ShowShadow="False" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                        Enabled="False" AutoPostBack="True">
                        <CalendarProperties>
                            <HeaderStyle Spacing="1px" />
                            <FooterStyle Spacing="17px" />
                        </CalendarProperties>
                        <ClientSideEvents CloseUp="function(s, e) {
	LoadingPanel.Show();
}"
                            ValueChanged="function(s, e) {
	LoadingPanel.Show();
}"
                            DateChanged="function(s, e) {
		LoadingPanel.Show();
}" />
                        <DropDownButton>
                            <Image>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                            </Image>
                        </DropDownButton>
                        <ValidationSettings>
                            <ErrorFrameStyle ImageSpacing="4px">
                                <ErrorTextPaddings PaddingLeft="4px" />
                            </ErrorFrameStyle>
                        </ValidationSettings>
                    </dx:ASPxDateEdit>
                </div>
                <div style="width: 65%; height: 38px;">
                    <dx:ASPxLabel ID="ASPxLabel3" runat="server" Text="Data Fim">
                    </dx:ASPxLabel>
                    <dx:ASPxDateEdit ID="EditDataFim" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                        CssPostfix="Aqua" ShowShadow="False" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                        Enabled="False" AutoPostBack="True">
                        <CalendarProperties>
                            <HeaderStyle Spacing="1px" />
                            <FooterStyle Spacing="17px" />
                        </CalendarProperties>
                        <ClientSideEvents CloseUp="function(s, e) {
		LoadingPanel.Show();
}"
                            DateChanged="function(s, e) {
		LoadingPanel.Show();
}"
                            ValueChanged="function(s, e) {
		LoadingPanel.Show();
}" />
                        <DropDownButton>
                            <Image>
                                <SpriteProperties HottrackedCssClass="dxEditors_edtDropDownHover_Aqua" PressedCssClass="dxEditors_edtDropDownPressed_Aqua" />
                            </Image>
                        </DropDownButton>
                        <ValidationSettings>
                            <ErrorFrameStyle ImageSpacing="4px">
                                <ErrorTextPaddings PaddingLeft="4px" />
                            </ErrorFrameStyle>
                        </ValidationSettings>
                    </dx:ASPxDateEdit>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
        <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
            <Content VerticalAlign="Top">
            </Content>
        </Styles>
        <Images SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css">
            <LoadingPanel Url="~/App_Themes/Aqua/Web/Loading.gif">
            </LoadingPanel>
        </Images>
    </dx:ASPxDockPanel>
    <dx:ASPxDockPanel ID="ASPxDockPanel1" runat="server"
        ClientInstanceName="filtroFiscalizacao" HeaderText="Situação da fiscalização"
        LoadingPanelImagePosition="Top" OwnerZoneUID="LeftZone"
        PanelUID="Status Fiscalização" ShowOnPageLoad="False">
        <ContentCollection>
            <dx:PopupControlContentControl runat="server">
                <dx:ASPxRadioButtonList ID="rblSituacaoFiscalizacao" runat="server"
                    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                    SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" TextSpacing="2px"
                    AutoPostBack="True" SelectedIndex="0">
                    <Items>
                        <dx:ListEditItem Text="Não Informado" Value="0" Selected="True" />
                        <dx:ListEditItem Text="Pendente" Value="1" />
                        <dx:ListEditItem Text="Deferido" Value="2" />
                        <dx:ListEditItem Text="Indeferido" Value="3" />
                    </Items>
                </dx:ASPxRadioButtonList>
                &nbsp;
            </dx:PopupControlContentControl>
        </ContentCollection>
        <Styles CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua">
            <Content VerticalAlign="Top">
            </Content>
        </Styles>
        <Images SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css">
            <LoadingPanel Url="~/App_Themes/Aqua/Web/Loading.gif">
            </LoadingPanel>
        </Images>
    </dx:ASPxDockPanel>
    <p>
        <dx:ASPxLabel ID="lbTitulo" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
            CssPostfix="Aqua" Font-Bold="True" Font-Size="Large" ForeColor="#0000CC">
        </dx:ASPxLabel>
    </p>
    <dx:ASPxButton runat="server" ID="btnPersonalizar" ClientInstanceName="btnPersonalizar"
        Text="Personalizar Colunas" UseSubmitBehavior="False" AutoPostBack="False" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
        CssPostfix="Office2003Blue" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
        Width="157px">
        <ClientSideEvents Click="btnPersonalizar_Click" />
    </dx:ASPxButton>
    <dx:ASPxGridView ID="grid" runat="server" AutoGenerateColumns="False" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css"
        CssPostfix="Office2010Blue" EnableCallBacks="False"
        KeyFieldName="IdAlvara" Width="100%"
        ClientInstanceName="gvSelecao">
        <SettingsText GroupContinuedOnNextPage="(Continua na próxima página)" GroupPanel="Arraste uma coluna aqui para agrupar"
            EmptyDataRow="Nenhum registro encontrado" CustomizationWindowCaption="Escolha as Colunas"
            CommandClearFilter="Limpar" />
        <SettingsBehavior ProcessSelectionChangedOnServer="True" />
        <Styles CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue">
            <Header ImageSpacing="5px" SortingImageSpacing="5px">
            </Header>
            <LoadingPanel ImageSpacing="5px">
            </LoadingPanel>
        </Styles>
        <ImagesFilterControl>
            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
            </LoadingPanel>
        </ImagesFilterControl>
        <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
            <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
            </LoadingPanelOnStatusBar>
            <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif">
            </LoadingPanel>
        </Images>
        <ClientSideEvents ColumnGrouping="function(s, e) {
	LoadingPanel.Show();
}"
            ColumnSorting="function(s, e) {
	LoadingPanel.Show();
}"
            ColumnStartDragging="function(s, e) {
	LoadingPanel.Show();
}"
            BeginCallback="function(s, e) {
	LoadingPanel.Show();
}" />
        <Columns>
            <dx:GridViewCommandColumn ShowClearFilterButton="true" ShowSelectCheckbox="True" VisibleIndex="0" ShowInCustomizationForm="False"
                Visible="False">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataHyperLinkColumn ToolTip="Detalhes Processo" VisibleIndex="0" ShowInCustomizationForm="False">
                <DataItemTemplate>
                    <%--<asp:HyperLink ID="hypLink" runat="server" Text="Detalhes" ToolTip="Número Processo"
                        NavigateUrl="#" 
                        onclick='<%#"javascript:window.parent.CreateWindow('{ID_ALVARA_SANITARIO}', 'Detalhes', 'View.aspx?est=2320&amp;ID_ALVARA_SANITARIO=" + DataBinder.Eval(Container.DataItem,"IdAlvara").ToString()  + "')" %>'
                        Visible="true">
                    </asp:HyperLink>--%>
                </DataItemTemplate>
            </dx:GridViewDataHyperLinkColumn>
            <dx:GridViewDataTextColumn Caption="Razão Social" FieldName="RazaoSocial" ToolTip="Razão Social"
                VisibleIndex="6" UnboundType="String">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Cmc" VisibleIndex="7" Caption="CMC" ToolTip="CMC"
                UnboundType="String">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="CPF/CNPJ" FieldName="CPF_CNPJ" ToolTip="CPF/CNPJ"
                UnboundType="String" VisibleIndex="8">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="IdAlvara" Visible="False" VisibleIndex="12"
                ShowInCustomizationForm="False" Caption="Id" ToolTip="Id" UnboundType="Integer">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Tipo Processo" FieldName="NomeTipoProcesso" ToolTip="Tipo Processo"
                UnboundType="String" VisibleIndex="3">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data Petição" FieldName="DataPeticao" ToolTip="Data Petição"
                UnboundType="String" VisibleIndex="10">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data Validade" FieldName="DataValidade" ToolTip="Data Validade"
                UnboundType="String" VisibleIndex="11">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Data Emissão" FieldName="DataEmissao" ToolTip="Data Emissão"
                UnboundType="String" VisibleIndex="9">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Número Processo" FieldName="NumProcesso" ToolTip="Número Processo"
                UnboundType="String" VisibleIndex="4">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Número Alvará" FieldName="NumAlvara" ToolTip="Número Alvará"
                UnboundType="String" VisibleIndex="2">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Situação Pessoa" FieldName="SituacaoAlvara" ToolTip="Situação Pessoa"
                UnboundType="String" VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Ativo" FieldName="Ativo" ToolTip="Ativo" UnboundType="String"
                VisibleIndex="14">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Exercício" FieldName="Exercicio" ToolTip="Exercício"
                UnboundType="Integer" VisibleIndex="1">
            </dx:GridViewDataTextColumn>
        </Columns>
        <SettingsCustomizationWindow Enabled="True" PopupVerticalAlign="Middle" PopupHorizontalAlign="Center" />
        <SettingsBehavior AllowSelectSingleRowOnly="true" />
        <SettingsLoadingPanel Text="Carregando&amp;hellip;" />
        <SettingsPager PageSize="30">
            <AllButton Text="All">
            </AllButton>
            <NextPageButton Text="Próximo &gt;">
            </NextPageButton>
            <PrevPageButton Text="&lt; Anterior">
            </PrevPageButton>
            <Summary AllPagesText="Páginas: {0} - {1} ({2} itens)" Text="Página {0} de {1} ({2} itens)" />
        </SettingsPager>
        <StylesPager>
            <PageNumber ForeColor="#3E4846">
            </PageNumber>
            <Summary ForeColor="#1E395B">
            </Summary>
        </StylesPager>
        <Settings ShowFilterRow="True" ShowGroupPanel="True" />
        <StylesEditors ButtonEditCellSpacing="0">
            <ProgressBar Height="21px">
            </ProgressBar>
        </StylesEditors>
        <SettingsLoadingPanel Mode="ShowOnStatusBar" />
    </dx:ASPxGridView>
    <dx:ASPxLoadingPanel ID="LoadingPanel" runat="server" Text="Aguarde..." ClientInstanceName="LoadingPanel"
        Modal="True" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue">
        <Image Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
        </Image>
    </dx:ASPxLoadingPanel>
</asp:Content>
