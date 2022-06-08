namespace FEESC.Report.Visa.AlvaraSanitario
{
    partial class MultItemImpressao
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.subMultBaixaRtAntiga = new DevExpress.XtraReports.UI.XRSubreport();
            this.subMultAlvBaixa = new DevExpress.XtraReports.UI.XRSubreport();
            this.subMultBaixaRt = new DevExpress.XtraReports.UI.XRSubreport();
            this.subMultIncRt = new DevExpress.XtraReports.UI.XRSubreport();
            this.subMultLic = new DevExpress.XtraReports.UI.XRSubreport();
            this.subMultAlv = new DevExpress.XtraReports.UI.XRSubreport();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.subMultBaixaRtAntiga,
            this.subMultAlvBaixa,
            this.subMultBaixaRt,
            this.subMultIncRt,
            this.subMultLic,
            this.subMultAlv});
            this.Detail.HeightF = 148.9584F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBandExceptLastEntry;
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // subMultBaixaRtAntiga
            // 
            this.subMultBaixaRtAntiga.CanShrink = true;
            this.subMultBaixaRtAntiga.LocationFloat = new DevExpress.Utils.PointFloat(5.5631E-05F, 72.12501F);
            this.subMultBaixaRtAntiga.Name = "subMultBaixaRtAntiga";
            this.subMultBaixaRtAntiga.SizeF = new System.Drawing.SizeF(776F, 23F);
            this.subMultBaixaRtAntiga.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.subMultBaixaRtAntiga_BeforePrint);
            // 
            // subMultAlvBaixa
            // 
            this.subMultAlvBaixa.CanShrink = true;
            this.subMultAlvBaixa.LocationFloat = new DevExpress.Utils.PointFloat(0F, 119.1667F);
            this.subMultAlvBaixa.Name = "subMultAlvBaixa";
            this.subMultAlvBaixa.SizeF = new System.Drawing.SizeF(775.9999F, 24.04168F);
            this.subMultAlvBaixa.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.subMultAlvBaixa_BeforePrint);
            // 
            // subMultBaixaRt
            // 
            this.subMultBaixaRt.CanShrink = true;
            this.subMultBaixaRt.LocationFloat = new DevExpress.Utils.PointFloat(0F, 95.12501F);
            this.subMultBaixaRt.Name = "subMultBaixaRt";
            this.subMultBaixaRt.SizeF = new System.Drawing.SizeF(775.9999F, 24.04166F);
            this.subMultBaixaRt.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.subMultBaixaRt_BeforePrint);
            // 
            // subMultIncRt
            // 
            this.subMultIncRt.CanShrink = true;
            this.subMultIncRt.LocationFloat = new DevExpress.Utils.PointFloat(6.357829E-05F, 48.08334F);
            this.subMultIncRt.Name = "subMultIncRt";
            this.subMultIncRt.SizeF = new System.Drawing.SizeF(775.9999F, 24.04167F);
            this.subMultIncRt.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.subMultIncRt_BeforePrint);
            // 
            // subMultLic
            // 
            this.subMultLic.CanShrink = true;
            this.subMultLic.LocationFloat = new DevExpress.Utils.PointFloat(0F, 24.04167F);
            this.subMultLic.Name = "subMultLic";
            this.subMultLic.SizeF = new System.Drawing.SizeF(776.0001F, 24.04167F);
            this.subMultLic.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.subMultLic_BeforePrint);
            // 
            // subMultAlv
            // 
            this.subMultAlv.CanShrink = true;
            this.subMultAlv.LocationFloat = new DevExpress.Utils.PointFloat(3.178914E-05F, 0F);
            this.subMultAlv.Name = "subMultAlv";
            this.subMultAlv.SizeF = new System.Drawing.SizeF(775.9999F, 24.04167F);
            this.subMultAlv.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.subMultAlv_BeforePrint);
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 29F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 11F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // MultItemImpressao
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin});
            this.Margins = new System.Drawing.Printing.Margins(24, 27, 29, 11);
            this.PageHeight = 1169;
            this.PageWidth = 827;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "15.2";
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private DevExpress.XtraReports.UI.XRSubreport subMultAlvBaixa;
        private DevExpress.XtraReports.UI.XRSubreport subMultBaixaRt;
        private DevExpress.XtraReports.UI.XRSubreport subMultIncRt;
        private DevExpress.XtraReports.UI.XRSubreport subMultLic;
        private DevExpress.XtraReports.UI.XRSubreport subMultAlv;
        private DevExpress.XtraReports.UI.XRSubreport subMultBaixaRtAntiga;
    }
}
