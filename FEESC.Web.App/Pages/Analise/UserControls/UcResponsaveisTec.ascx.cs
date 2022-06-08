using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Analise.UserControls
{
    public partial class UcResponsaveisTec : System.Web.UI.UserControl
    {
        public TipoProcessoCDL tipoProcesso { get; set; }
        public AlvaraSanitarioCDL alvara { get; set; }
        public ProcessoCDL processo { get; set; }

        public void AtualizaComponentes()
        {
            gvInclusos.DataBind();
            gvRetirados.DataBind();
            gvTecnicos.DataBind();
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvInclusos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvInclusos.DataBind();
        }

        protected void gvRetirados_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvRetirados.DataBind();
        }

        protected void pRetirados_Load(object sender, EventArgs e)
        {
            pRetirados.ClientVisible = tipoProcesso != null && tipoProcesso.Id == 42;
        }

        protected void pInclusos_Load(object sender, EventArgs e)
        {
            pInclusos.ClientVisible = tipoProcesso != null && tipoProcesso.Id == 10;
        }

        protected void odsTecnicos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (alvara == null)
            {
                e.Cancel = true;
                return;
            }
            e.InputParameters["idAlvara"] = alvara.Id;
        }

        protected void gvTecnicos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvTecnicos.DataBind();
        }

        protected void odsRetirados_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(processo.Id);
            if (baixa == null)
            {
                e.Cancel = true;
                return;
            }
            else
                e.InputParameters["idBaixa"] = baixa.Id;

        }

        protected void odsIncluidos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(processo.Id); 
            if (inclusao == null)
            {
                e.Cancel = true;
                return;
            }
            else
                e.InputParameters["idInclusao"] = inclusao.Id;

        }

        protected void cbpRespTecs_Init(object sender, EventArgs e)
        {
            cbpRespTecs.ClientVisible = !(alvara == null);
        }

    }
}