<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcRespTecAdm.ascx.cs" Inherits="Visa.Pages.EmitirProcesso.UserControl.UcRespTecAdm" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<asp:ObjectDataSource ID="odsRespTecs" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.ResponsavelTecnicoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" SelectMethod="Select" TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL" UpdateMethod="Update"></asp:ObjectDataSource>
<dx:ASPxPanel ID="pRespTecAlv" runat="server" Width="100%">
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxRoundPanel ID="rdpRespTecs" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%" OnLoad="rdpRespTecs_Load">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxGridView ID="gvTecnicos" runat="server" ClientInstanceName="gvTecnicos" DataSourceID="odsTecnicos" Width="100%" OnCustomCallback="gvTecnicos_CustomCallback" KeyFieldName="Id" Theme="MetropolisBlue" OnRowUpdating="gvTecnicos_RowUpdating" OnRowDeleting="gvTecnicos_RowDeleting" OnRowInserting="gvTecnicos_RowInserting">
                            <SettingsEditing Mode="PopupEditForm">
                            </SettingsEditing>
                            <Columns>
                                <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowInCustomizationForm="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="50px">
                                </dx:GridViewCommandColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1"></dx:GridViewDataTextColumn>
                                <dx:GridViewDataComboBoxColumn ReadOnly="false" Caption="Nome" FieldName="ResponsavelTecnico.Id" VisibleIndex="4">
                                    <PropertiesComboBox DataSourceID="odsRespTecs" TextField="Pessoa.Nome" ValueField="Id">
                                        <ValidationSettings Display="Dynamic">
                                            <RequiredField IsRequired="true" />
                                        </ValidationSettings>
                                    </PropertiesComboBox>
                                </dx:GridViewDataComboBoxColumn>
                                <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="5" Width="100px">
                                    <EditFormSettings Visible="False" />
                                </dx:GridViewDataTextColumn>
                            </Columns>
                        </dx:ASPxGridView>
                        <asp:ObjectDataSource runat="server" SelectMethod="RetornaTecnicosPorAlvara" TypeName="FEESC.Model.BLL.Visa.AlvaraSanitarioTecnicoBLL" ID="odsTecnicos" OnSelecting="odsTecnicos_Selecting" DataObjectTypeName="FEESC.Model.CDL.Visa.AlvaraSanitarioTecnicoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter Name="idAlvara" Type="Int32"></asp:Parameter>
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxPanel>
<br />
<dx:ASPxPanel ID="pInclusos" runat="server" Width="100%" ClientInstanceName="pInclusos" OnLoad="pInclusos_Load">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="rdpRespIncs" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos sendo incluidos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxGridView ID="gvInclusos" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsIncluidos" OnCustomCallback="gvInclusos_CustomCallback" KeyFieldName="Id" OnRowUpdating="gvInclusos_RowUpdating" OnRowInserting="gvInclusos_RowInserting" OnRowDeleting="gvInclusos_RowDeleting">
                            <SettingsEditing Mode="PopupEditForm">
                            </SettingsEditing>
                            <Columns>
                                <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowInCustomizationForm="True" ShowNewButtonInHeader="True" VisibleIndex="0" Width="50px">
                                </dx:GridViewCommandColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1"></dx:GridViewDataTextColumn>
                                <dx:GridViewDataComboBoxColumn Caption="Nome" FieldName="ResponsavelTecnico.Id" VisibleIndex="2">
                                    <PropertiesComboBox DataSourceID="odsRespTecs" TextField="Pessoa.Nome" ValueField="Id">
                                        <ValidationSettings Display="Dynamic">
                                            <RequiredField IsRequired="true" />
                                        </ValidationSettings>
                                    </PropertiesComboBox>
                                </dx:GridViewDataComboBoxColumn>
                                <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="3" Width="100px">
                                    <EditFormSettings Visible="False" />
                                </dx:GridViewDataTextColumn>
                            </Columns>
                        </dx:ASPxGridView>
                        <asp:ObjectDataSource ID="odsIncluidos" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvsanRespTecIncCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsIncluidos_Selecting" SelectMethod="RetornaTecnicosResponsaveis" TypeName="FEESC.Model.BLL.Visa.VsAlvsanRespTecIncBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter Name="idInclusao" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxPanel>
<br />
<dx:ASPxPanel ID="pRetirados" runat="server" Width="100%" ClientInstanceName="pRetirados" OnLoad="pRetirados_Load">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos sendo retirados" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxGridView ID="gvRetirados" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsRetirados" OnCustomCallback="gvRetirados_CustomCallback" KeyFieldName="Id" OnRowUpdating="gvRetirados_RowUpdating">
                            <SettingsEditing Mode="PopupEditForm">
                            </SettingsEditing>
                            <Columns>
                                <dx:GridViewCommandColumn ShowEditButton="True" ShowInCustomizationForm="True" VisibleIndex="0" Width="50px">
                                </dx:GridViewCommandColumn>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="1"></dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Nome" FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="2">
                                    <EditFormSettings Visible="False" />
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataComboBoxColumn Caption="Nome" FieldName="ResponsavelTecnico.Id" VisibleIndex="2" Visible="false">
                                    <EditFormSettings Visible="True" />
                                    <PropertiesComboBox DataSourceID="odsRespTecAlv" TextField="Pessoa.Nome" ValueField="Id">
                                        <ValidationSettings Display="Dynamic">
                                            <RequiredField IsRequired="true" />
                                        </ValidationSettings>
                                    </PropertiesComboBox>
                                </dx:GridViewDataComboBoxColumn>
                                <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="3" Width="100px">
                                    <EditFormSettings Visible="False" />
                                </dx:GridViewDataTextColumn>
                            </Columns>
                        </dx:ASPxGridView>
                        <asp:ObjectDataSource ID="odsRetirados" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvsanRespTecBaixaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsRetirados_Selecting" SelectMethod="RetornaTecnicosBaixa" TypeName="FEESC.Model.BLL.Visa.VsAlvsanRespTecBaixaBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter Name="idBaixa" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                        <asp:ObjectDataSource ID="odsRespTecAlv" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.ResponsavelTecnicoCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsRespTecAlv_Selecting" SelectMethod="RetornaRespTecDoAlvara" TypeName="FEESC.Model.BLL.Visa.ResponsavelTecnicoBLL" UpdateMethod="Update">
                            <SelectParameters>
                                <asp:Parameter Name="idAlv" Type="Int32" />
                            </SelectParameters>
                        </asp:ObjectDataSource>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxPanel>
