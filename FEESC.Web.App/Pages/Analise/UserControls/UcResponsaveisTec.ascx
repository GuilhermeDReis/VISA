<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="UcResponsaveisTec.ascx.cs" Inherits="Visa.Pages.Analise.UserControls.UcResponsaveisTec" %>
<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>






<style type="text/css">
    .dxgvControl_Office2010Blue,
    .dxgvDisabled_Office2010Blue {
        border: 1px solid #8ba0bc;
        font: 11px Verdana, Geneva, sans-serif;
        background-color: #e4effa;
        color: Black;
        cursor: default;
    }

    td {
        margin: 0;
        padding: 0;
    }

    .dxgvTable_Office2010Blue {
        -webkit-tap-highlight-color: rgba(0,0,0,0);
    }

    .dxgvTable_Office2010Blue {
        background-color: White;
        border-width: 0;
        border-collapse: separate !important;
        overflow: hidden;
        color: Black;
    }

    .dxgvHeader_Office2010Blue,
    .dxgvHeader_Office2010Blue table {
        color: #1e395b;
    }

    .dxgvHeader_Office2010Blue {
        cursor: pointer;
        white-space: nowrap;
        padding: 5px 6px;
        border: 1px solid #8ba0bc;
        overflow: hidden;
        font-weight: normal;
        text-align: left;
    }

        .dxgvHeader_Office2010Blue td {
            white-space: nowrap;
        }

    .dxgvEditFormDisplayRow_Office2010Blue td.dxgv,
    .dxgvDataRow_Office2010Blue td.dxgv,
    .dxgvDataRowAlt_Office2010Blue td.dxgv,
    .dxgvSelectedRow_Office2010Blue td.dxgv,
    .dxgvFocusedRow_Office2010Blue td.dxgv {
        overflow: hidden;
        border-bottom: 1px solid #cfddee;
        border-right: 1px solid #cfddee;
        border-top-width: 0;
        border-left-width: 0;
        padding: 4px 6px;
    }

    .dxgvPagerTopPanel_Office2010Blue,
    .dxgvPagerBottomPanel_Office2010Blue {
        background: #e4effa none;
    }

    div {
        margin: 0;
        padding: 0;
    }


    .dxgvControl_Office2010Blue .dxpControl_Office2010Blue td.dxpCtrl_Office2010Blue,
    .dxgvDisabled_Office2010Blue .dxpControl_Office2010Blue td.dxpCtrl_Office2010Blue,
    .dxgvControl_Office2010Blue .dxpLite_Office2010Blue,
    .dxgvDisabled_Office2010Blue .dxpLite_Office2010Blue {
        padding-top: 4px;
    }

    .dxpLite_Office2010Blue {
        font: 11px Verdana, Geneva, sans-serif;
        color: #1e395b;
        padding: 5px 2px;
        float: left;
    }

    .dxpDesignMode,
    .dxpDesignMode b {
        float: none !important;
    }

    .dxpDesignMode {
        display: inline;
    }

    .dxpLite_Office2010Blue .dxp-summary,
    .dxpLite_Office2010Blue .dxp-ellip {
        white-space: nowrap;
        padding: 6px 4px;
    }

    .dxpLite_Office2010Blue .dxp-summary,
    .dxpLite_Office2010Blue .dxp-sep,
    .dxpLite_Office2010Blue .dxp-button,
    .dxpLite_Office2010Blue .dxp-pageSizeItem,
    .dxpLite_Office2010Blue .dxp-num,
    .dxpLite_Office2010Blue .dxp-current,
    .dxpLite_Office2010Blue .dxp-ellip {
        margin-left: 2px;
        font-weight: normal;
    }

    .dxp-summary,
    .dxp-sep,
    .dxp-button,
    .dxp-pageSizeItem,
    .dxp-num,
    .dxp-current,
    .dxp-ellip {
        display: block;
        float: left;
        line-height: 100%;
    }

    .dxpLite_Office2010Blue .dxp-button.dxp-bi {
        padding: 0;
    }

    .dxpLite_Office2010Blue .dxp-disabledButton,
    .dxpLite_Office2010Blue .dxp-disabledButton span {
        text-decoration: none;
        color: #b2b7bd;
        cursor: default;
    }

    .dxpLite_Office2010Blue .dxp-button {
        color: #1e395b;
        white-space: nowrap;
        text-align: center;
        cursor: pointer;
        text-decoration: none;
        padding: 6px 6px;
    }

        .dxpLite_Office2010Blue .dxp-button img {
            border: none;
            vertical-align: middle;
            text-decoration: none;
        }

    .dxWeb_rpHeaderTopLeftCorner_Office2010Blue,
    .dxWeb_rpHeaderTopRightCorner_Office2010Blue,
    .dxWeb_rpBottomLeftCorner_Office2010Blue,
    .dxWeb_rpBottomRightCorner_Office2010Blue,
    .dxWeb_rpTopLeftCorner_Office2010Blue,
    .dxWeb_rpTopRightCorner_Office2010Blue,
    .dxWeb_rpGroupBoxBottomLeftCorner_Office2010Blue,
    .dxWeb_rpGroupBoxBottomRightCorner_Office2010Blue,
    .dxWeb_rpGroupBoxTopLeftCorner_Office2010Blue,
    .dxWeb_rpGroupBoxTopRightCorner_Office2010Blue,
    .dxWeb_mHorizontalPopOut_Office2010Blue,
    .dxWeb_mVerticalPopOut_Office2010Blue,
    .dxWeb_mVerticalPopOutRtl_Office2010Blue,
    .dxWeb_mSubMenuItem_Office2010Blue,
    .dxWeb_mSubMenuItemChecked_Office2010Blue,
    .dxWeb_mScrollUp_Office2010Blue,
    .dxWeb_mScrollDown_Office2010Blue,
    .dxWeb_tcScrollLeft_Office2010Blue,
    .dxWeb_tcScrollRight_Office2010Blue,
    .dxWeb_tcScrollLeftHover_Office2010Blue,
    .dxWeb_tcScrollRightHover_Office2010Blue,
    .dxWeb_tcScrollLeftPressed_Office2010Blue,
    .dxWeb_tcScrollRightPressed_Office2010Blue,
    .dxWeb_tcScrollLeftDisabled_Office2010Blue,
    .dxWeb_tcScrollRightDisabled_Office2010Blue,
    .dxWeb_nbCollapse_Office2010Blue,
    .dxWeb_nbExpand_Office2010Blue,
    .dxWeb_splVSeparator_Office2010Blue,
    .dxWeb_splVSeparatorHover_Office2010Blue,
    .dxWeb_splHSeparator_Office2010Blue,
    .dxWeb_splHSeparatorHover_Office2010Blue,
    .dxWeb_splVCollapseBackwardButton_Office2010Blue,
    .dxWeb_splVCollapseBackwardButtonHover_Office2010Blue,
    .dxWeb_splHCollapseBackwardButton_Office2010Blue,
    .dxWeb_splHCollapseBackwardButtonHover_Office2010Blue,
    .dxWeb_splVCollapseForwardButton_Office2010Blue,
    .dxWeb_splVCollapseForwardButtonHover_Office2010Blue,
    .dxWeb_splHCollapseForwardButton_Office2010Blue,
    .dxWeb_splHCollapseForwardButtonHover_Office2010Blue,
    .dxWeb_pcCloseButton_Office2010Blue,
    .dxWeb_pcPinButton_Office2010Blue,
    .dxWeb_pcRefreshButton_Office2010Blue,
    .dxWeb_pcCollapseButton_Office2010Blue,
    .dxWeb_pcMaximizeButton_Office2010Blue,
    .dxWeb_pcSizeGrip_Office2010Blue,
    .dxWeb_pcSizeGripRtl_Office2010Blue,
    .dxWeb_pPopOut_Office2010Blue,
    .dxWeb_pPopOutDisabled_Office2010Blue,
    .dxWeb_pAll_Office2010Blue,
    .dxWeb_pAllDisabled_Office2010Blue,
    .dxWeb_pPrev_Office2010Blue,
    .dxWeb_pPrevDisabled_Office2010Blue,
    .dxWeb_pNext_Office2010Blue,
    .dxWeb_pNextDisabled_Office2010Blue,
    .dxWeb_pLast_Office2010Blue,
    .dxWeb_pLastDisabled_Office2010Blue,
    .dxWeb_pFirst_Office2010Blue,
    .dxWeb_pFirstDisabled_Office2010Blue,
    .dxWeb_tvColBtn_Office2010Blue,
    .dxWeb_tvColBtnRtl_Office2010Blue,
    .dxWeb_tvExpBtn_Office2010Blue,
    .dxWeb_tvExpBtnRtl_Office2010Blue,
    .dxWeb_ncBackToTop_Office2010Blue,
    .dxWeb_smBullet_Office2010Blue,
    .dxWeb_tiBackToTop_Office2010Blue,
    .dxWeb_fmFolder_Office2010Blue,
    .dxWeb_fmFolderLocked_Office2010Blue,
    .dxWeb_fmCreateButton_Office2010Blue,
    .dxWeb_fmMoveButton_Office2010Blue,
    .dxWeb_fmRenameButton_Office2010Blue,
    .dxWeb_fmDeleteButton_Office2010Blue,
    .dxWeb_fmRefreshButton_Office2010Blue,
    .dxWeb_fmDwnlButton_Office2010Blue,
    .dxWeb_fmCreateButtonDisabled_Office2010Blue,
    .dxWeb_fmMoveButtonDisabled_Office2010Blue,
    .dxWeb_fmRenameButtonDisabled_Office2010Blue,
    .dxWeb_fmDeleteButtonDisabled_Office2010Blue,
    .dxWeb_fmRefreshButtonDisabled_Office2010Blue,
    .dxWeb_fmDwnlButtonDisabled_Office2010Blue,
    .dxWeb_fmThumbnailCheck_Office2010Blue,
    .dxWeb_ucClearButton_Office2010Blue,
    .dxWeb_ucClearButtonDisabled_Office2010Blue,
    .dxWeb_isPrevBtnHor_Office2010Blue,
    .dxWeb_isNextBtnHor_Office2010Blue,
    .dxWeb_isPrevBtnVert_Office2010Blue,
    .dxWeb_isNextBtnVert_Office2010Blue,
    .dxWeb_isPrevPageBtnHor_Office2010Blue,
    .dxWeb_isNextPageBtnHor_Office2010Blue,
    .dxWeb_isPrevPageBtnVert_Office2010Blue,
    .dxWeb_isNextPageBtnVert_Office2010Blue,
    .dxWeb_isPrevBtnHorDisabled_Office2010Blue,
    .dxWeb_isNextBtnHorDisabled_Office2010Blue,
    .dxWeb_isPrevBtnVertDisabled_Office2010Blue,
    .dxWeb_isNextBtnVertDisabled_Office2010Blue,
    .dxWeb_isPrevPageBtnHorDisabled_Office2010Blue,
    .dxWeb_isNextPageBtnHorDisabled_Office2010Blue,
    .dxWeb_isPrevPageBtnVertDisabled_Office2010Blue,
    .dxWeb_isNextPageBtnVertDisabled_Office2010Blue,
    .dxWeb_isDot_Office2010Blue,
    .dxWeb_isDotDisabled_Office2010Blue,
    .dxWeb_isDotSelected_Office2010Blue,
    .dxWeb_isPlayBtn_Office2010Blue,
    .dxWeb_isPauseBtn_Office2010Blue,
    .dxWeb_igCloseButton_Office2010Blue,
    .dxWeb_igNextButton_Office2010Blue,
    .dxWeb_igPrevButton_Office2010Blue,
    .dxWeb_igPlayButton_Office2010Blue,
    .dxWeb_igPauseButton_Office2010Blue,
    .dxWeb_igNavigationBarMarker_Office2010Blue {
        display: block;
    }

    .dxWeb_pPrevDisabled_Office2010Blue {
        background-position: -41px -132px;
        width: 23px;
        height: 23px;
    }

    .dxigControl_Office2010Blue.dxTouchUI .dxWeb_igCloseButton_Office2010Blue,
    .dxigControl_Office2010Blue.dxTouchUI .dxWeb_igPauseButton_Office2010Blue,
    .dxigControl_Office2010Blue.dxTouchUI .dxWeb_igPlayButton_Office2010Blue,
    .dxpc-collapseBtnChecked .dxWeb_pcCollapseButton_Office2010Blue,
    .dxpc-maximizeBtnChecked .dxWeb_pcMaximizeButton_Office2010Blue,
    .dxpc-pinBtnChecked .dxWeb_pcPinButton_Office2010Blue,
    .dxWeb_edtCheckBoxChecked_Office2010Blue,
    .dxWeb_edtCheckBoxCheckedDisabled_Office2010Blue,
    .dxWeb_edtCheckBoxGrayed_Office2010Blue,
    .dxWeb_edtCheckBoxGrayedDisabled_Office2010Blue,
    .dxWeb_edtCheckBoxUnchecked_Office2010Blue,
    .dxWeb_edtCheckBoxUncheckedDisabled_Office2010Blue,
    .dxWeb_fmCopyButton_Office2010Blue,
    .dxWeb_fmCopyButtonDisabled_Office2010Blue,
    .dxWeb_fmCreateButton_Office2010Blue,
    .dxWeb_fmCreateButtonDisabled_Office2010Blue,
    .dxWeb_fmDeleteButton_Office2010Blue,
    .dxWeb_fmDeleteButtonDisabled_Office2010Blue,
    .dxWeb_fmDwnlButton_Office2010Blue,
    .dxWeb_fmDwnlButtonDisabled_Office2010Blue,
    .dxWeb_fmFolder_Office2010Blue,
    .dxWeb_fmFolderLocked_Office2010Blue,
    .dxWeb_fmMoveButton_Office2010Blue,
    .dxWeb_fmMoveButtonDisabled_Office2010Blue,
    .dxWeb_fmRefreshButton_Office2010Blue,
    .dxWeb_fmRefreshButtonDisabled_Office2010Blue,
    .dxWeb_fmRenameButton_Office2010Blue,
    .dxWeb_fmRenameButtonDisabled_Office2010Blue,
    .dxWeb_fmThumbnailCheck_Office2010Blue,
    .dxWeb_igCloseButton_Office2010Blue,
    .dxWeb_igNavigationBarMarker_Office2010Blue,
    .dxWeb_igNextButton_Office2010Blue,
    .dxWeb_igNextButtonDisabled_Office2010Blue,
    .dxWeb_igNextButtonHover_Office2010Blue,
    .dxWeb_igNextButtonPressed_Office2010Blue,
    .dxWeb_igPauseButton_Office2010Blue,
    .dxWeb_igPlayButton_Office2010Blue,
    .dxWeb_igPrevButton_Office2010Blue,
    .dxWeb_igPrevButtonDisabled_Office2010Blue,
    .dxWeb_igPrevButtonHover_Office2010Blue,
    .dxWeb_igPrevButtonPressed_Office2010Blue,
    .dxWeb_isDot_Office2010Blue,
    .dxWeb_isDotDisabled_Office2010Blue,
    .dxWeb_isDotPressed_Office2010Blue,
    .dxWeb_isDotSelected_Office2010Blue,
    .dxWeb_isNextBtnHor_Office2010Blue,
    .dxWeb_isNextBtnHorDisabled_Office2010Blue,
    .dxWeb_isNextBtnVert_Office2010Blue,
    .dxWeb_isNextBtnVertDisabled_Office2010Blue,
    .dxWeb_isNextPageBtnHor_Office2010Blue,
    .dxWeb_isNextPageBtnHorDisabled_Office2010Blue,
    .dxWeb_isNextPageBtnVert_Office2010Blue,
    .dxWeb_isNextPageBtnVertDisabled_Office2010Blue,
    .dxWeb_isPauseBtn_Office2010Blue,
    .dxWeb_isPlayBtn_Office2010Blue,
    .dxWeb_isPrevBtnHor_Office2010Blue,
    .dxWeb_isPrevBtnHorDisabled_Office2010Blue,
    .dxWeb_isPrevBtnVert_Office2010Blue,
    .dxWeb_isPrevBtnVertDisabled_Office2010Blue,
    .dxWeb_isPrevPageBtnHor_Office2010Blue,
    .dxWeb_isPrevPageBtnHorDisabled_Office2010Blue,
    .dxWeb_isPrevPageBtnVert_Office2010Blue,
    .dxWeb_isPrevPageBtnVertDisabled_Office2010Blue,
    .dxWeb_mHorizontalPopOut_Office2010Blue,
    .dxWeb_mScrollDown_Office2010Blue,
    .dxWeb_mScrollUp_Office2010Blue,
    .dxWeb_mSubMenuItem_Office2010Blue,
    .dxWeb_mSubMenuItemChecked_Office2010Blue,
    .dxWeb_mVerticalPopOut_Office2010Blue,
    .dxWeb_mVerticalPopOutRtl_Office2010Blue,
    .dxWeb_nbCollapse_Office2010Blue,
    .dxWeb_nbExpand_Office2010Blue,
    .dxWeb_ncBackToTop_Office2010Blue,
    .dxWeb_pAll_Office2010Blue,
    .dxWeb_pAllDisabled_Office2010Blue,
    .dxWeb_pcCloseButton_Office2010Blue,
    .dxWeb_pcCollapseButton_Office2010Blue,
    .dxWeb_pcMaximizeButton_Office2010Blue,
    .dxWeb_pcPinButton_Office2010Blue,
    .dxWeb_pcRefreshButton_Office2010Blue,
    .dxWeb_pcSizeGrip_Office2010Blue,
    .dxWeb_pcSizeGripRtl_Office2010Blue,
    .dxWeb_pFirst_Office2010Blue,
    .dxWeb_pFirstDisabled_Office2010Blue,
    .dxWeb_pLast_Office2010Blue,
    .dxWeb_pLastDisabled_Office2010Blue,
    .dxWeb_pNext_Office2010Blue,
    .dxWeb_pNextDisabled_Office2010Blue,
    .dxWeb_pPopOut_Office2010Blue,
    .dxWeb_pPopOutDisabled_Office2010Blue,
    .dxWeb_pPrev_Office2010Blue,
    .dxWeb_pPrevDisabled_Office2010Blue,
    .dxWeb_rMinBtn_Office2010Blue,
    .dxWeb_rMinBtn_Office2010Blue.dxWeb_rMinBtnHover_Office2010Blue,
    .dxWeb_rMinBtn_Office2010Blue.dxWeb_rMinBtnPressed_Office2010Blue,
    .dxWeb_rMinBtnChecked_Office2010Blue.dxWeb_rMinBtn_Office2010Blue,
    .dxWeb_rMinBtnChecked_Office2010Blue.dxWeb_rMinBtnHover_Office2010Blue,
    .dxWeb_rMinBtnChecked_Office2010Blue.dxWeb_rMinBtnPressed_Office2010Blue,
    .dxWeb_rpBottomLeftCorner_Office2010Blue,
    .dxWeb_rpBottomRightCorner_Office2010Blue,
    .dxWeb_rpGroupBoxBottomLeftCorner_Office2010Blue,
    .dxWeb_rpGroupBoxBottomRightCorner_Office2010Blue,
    .dxWeb_rpGroupBoxTopLeftCorner_Office2010Blue,
    .dxWeb_rpGroupBoxTopRightCorner_Office2010Blue,
    .dxWeb_rpHeaderTopLeftCorner_Office2010Blue,
    .dxWeb_rpHeaderTopRightCorner_Office2010Blue,
    .dxWeb_rPopOut_Office2010Blue,
    .dxWeb_rpTopLeftCorner_Office2010Blue,
    .dxWeb_rpTopRightCorner_Office2010Blue,
    .dxWeb_smBullet_Office2010Blue,
    .dxWeb_splHCollapseBackwardButton_Office2010Blue,
    .dxWeb_splHCollapseBackwardButtonHover_Office2010Blue,
    .dxWeb_splHCollapseForwardButton_Office2010Blue,
    .dxWeb_splHCollapseForwardButtonHover_Office2010Blue,
    .dxWeb_splHSeparator_Office2010Blue,
    .dxWeb_splHSeparatorHover_Office2010Blue,
    .dxWeb_splVCollapseBackwardButton_Office2010Blue,
    .dxWeb_splVCollapseBackwardButtonHover_Office2010Blue,
    .dxWeb_splVCollapseForwardButton_Office2010Blue,
    .dxWeb_splVCollapseForwardButtonHover_Office2010Blue,
    .dxWeb_splVSeparator_Office2010Blue,
    .dxWeb_splVSeparatorHover_Office2010Blue,
    .dxWeb_tcScrollLeft_Office2010Blue,
    .dxWeb_tcScrollLeftDisabled_Office2010Blue,
    .dxWeb_tcScrollLeftHover_Office2010Blue,
    .dxWeb_tcScrollLeftPressed_Office2010Blue,
    .dxWeb_tcScrollRight_Office2010Blue,
    .dxWeb_tcScrollRightDisabled_Office2010Blue,
    .dxWeb_tcScrollRightHover_Office2010Blue,
    .dxWeb_tcScrollRightPressed_Office2010Blue,
    .dxWeb_tiBackToTop_Office2010Blue,
    .dxWeb_tvColBtn_Office2010Blue,
    .dxWeb_tvColBtnRtl_Office2010Blue,
    .dxWeb_tvExpBtn_Office2010Blue,
    .dxWeb_tvExpBtnRtl_Office2010Blue,
    .dxWeb_ucClearButton_Office2010Blue,
    .dxWeb_ucClearButtonDisabled_Office2010Blue {
        background-repeat: no-repeat;
        background-color: transparent;
    }

    img {
        border-width: 0;
    }

    img {
        border: 0;
    }

    .dxpLite_Office2010Blue .dxp-current {
        color: #1e395b;
        text-decoration: none;
        background: #f7e7a6 none;
        padding: 4px;
        cursor: text;
        border: 1px solid #c08930;
    }

    .dxpLite_Office2010Blue .dxp-num {
        color: #1e395b;
        text-decoration: none;
        padding: 5px 6px;
        margin-top: 1px;
        cursor: pointer;
    }

    .dxWeb_pNextDisabled_Office2010Blue {
        background-position: -161px -132px;
        width: 23px;
        height: 23px;
    }

    .dx-clear {
        display: block;
        clear: both;
        height: 0;
        width: 0;
        font-size: 0;
        line-height: 0;
        overflow: hidden;
        visibility: hidden;
    }
</style>


<dx:ASPxCallbackPanel ID="cbpRespTecs" runat="server" Width="100%" ClientInstanceName="cbpRespTecs" OnInit="cbpRespTecs_Init">
    <PanelCollection>
        <dx:PanelContent>
            <dx:ASPxRoundPanel ID="rdpRespTecs" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxGridView runat="server" ClientInstanceName="gvTecnicos" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" CssPostfix="Office2010Blue" AutoGenerateColumns="False" EnableRowsCache="False" DataSourceID="odsTecnicos" Width="100%" ID="gvTecnicos" OnCustomCallback="gvTecnicos_CustomCallback" KeyFieldName="Id" Theme="MetropolisBlue">
                            <Columns>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0"></dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Nome" FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="2" Width="100px">
                                </dx:GridViewDataTextColumn>
                            </Columns>
                            <Images SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css">
                                <LoadingPanelOnStatusBar Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanelOnStatusBar>
                                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                            </Images>
                            <ImagesFilterControl>
                                <LoadingPanel Url="~/App_Themes/Office2010Blue/GridView/Loading.gif"></LoadingPanel>
                            </ImagesFilterControl>
                            <Styles CssPostfix="Office2010Blue" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css">
                                <Header SortingImageSpacing="5px" ImageSpacing="5px"></Header>
                                <LoadingPanel ImageSpacing="5px"></LoadingPanel>
                            </Styles>
                            <StylesPager>
                                <PageNumber ForeColor="#3E4846"></PageNumber>
                                <Summary ForeColor="#1E395B"></Summary>
                            </StylesPager>
                            <StylesEditors ButtonEditCellSpacing="0">
                                <ProgressBar Height="21px"></ProgressBar>
                            </StylesEditors>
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
</dx:ASPxCallbackPanel>
<br />
<dx:ASPxPanel ID="pInclusos" runat="server" Width="100%" ClientInstanceName="pInclusos" OnLoad="pInclusos_Load">
    <PanelCollection>
        <dx:PanelContent runat="server">
            <dx:ASPxRoundPanel ID="rdpRespIncs" runat="server" AllowCollapsingByHeaderClick="True" HeaderText="Responsáveis técnicos sendo incluidos" ShowCollapseButton="True" Theme="MetropolisBlue" Width="100%">
                <PanelCollection>
                    <dx:PanelContent runat="server">
                        <dx:ASPxGridView ID="gvInclusos" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsIncluidos" OnCustomCallback="gvInclusos_CustomCallback">
                            <Columns>
                                <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0"></dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Nome" FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1">
                                </dx:GridViewDataTextColumn>
                                <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="2" Width="100px">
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
                                    <dx:ASPxGridView ID="gvRetirados" runat="server" Theme="MetropolisBlue" Width="100%" AutoGenerateColumns="False" DataSourceID="odsRetirados" OnCustomCallback="gvRetirados_CustomCallback">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="Id" Visible="False" VisibleIndex="0"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Nome" FieldName="ResponsavelTecnico.Pessoa.Nome" VisibleIndex="1">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn Caption="Número do conselho" FieldName="ResponsavelTecnico.NroConselho" VisibleIndex="2" Width="100px">
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
            <asp:ObjectDataSource ID="odsRetirados" runat="server" DataObjectTypeName="FEESC.Model.CDL.Visa.VsAlvsanRespTecBaixaCDL" DeleteMethod="Delete" InsertMethod="Insert" OldValuesParameterFormatString="original_{0}" OnSelecting="odsRetirados_Selecting" SelectMethod="RetornaTecnicosBaixa" TypeName="FEESC.Model.BLL.Visa.VsAlvsanRespTecBaixaBLL" UpdateMethod="Update">
                <SelectParameters>
                    <asp:Parameter Name="idBaixa" Type="Int32" />
                </SelectParameters>
            </asp:ObjectDataSource>
                    </dx:PanelContent>
                </PanelCollection>
            </dx:ASPxRoundPanel>
        </dx:PanelContent>
    </PanelCollection>
</dx:ASPxPanel>



