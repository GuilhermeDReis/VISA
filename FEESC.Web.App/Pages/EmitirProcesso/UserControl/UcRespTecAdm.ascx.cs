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

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcRespTecAdm : System.Web.UI.UserControl
    {
        public TipoProcessoCDL TipoProcesso { get; set; }
        public AlvaraSanitarioCDL AlvaraSanitario { get; set; }
        public ProcessoCDL Processo { get; set; }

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
            pRetirados.ClientVisible = TipoProcesso != null && TipoProcesso.Id == 42 && AlvaraSanitario.TipoProcesso.Id != 42 && !Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(Processo.Id);
        }

        protected void pInclusos_Load(object sender, EventArgs e)
        {
            pInclusos.ClientVisible = TipoProcesso != null && TipoProcesso.Id == 10 && AlvaraSanitario.TipoProcesso.Id != 10 && !Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(Processo.Id);
        }

        protected void odsTecnicos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (AlvaraSanitario == null)
            {
                e.Cancel = true;
                return;
            }
            e.InputParameters["idAlvara"] = AlvaraSanitario.Id;
        }

        protected void gvTecnicos_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            //gvTecnicos.DataBind();
        }

        protected void odsRetirados_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var baixa = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(Processo.Id);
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
            var inclusao = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(Processo.Id);
            if (inclusao == null)
            {
                e.Cancel = true;
                return;
            }
            else
                e.InputParameters["idInclusao"] = inclusao.Id;

        }

        protected void gvTecnicos_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var tec = (AlvaraSanitarioTecnicoCDL)gvTecnicos.GetRow(gvTecnicos.FindVisibleIndexByKeyValue(e.Keys["Id"]));
            ResponsavelTecnicoCDL respNovo = new ResponsavelTecnicoCDL();

            if (e.NewValues["ResponsavelTecnico.Id"] != null)
                respNovo = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["ResponsavelTecnico.Id"]));
            else
            {
                e.Cancel = true;
                gvTecnicos.CancelEdit();
                return;
            }

            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(Processo, "Foi alterado o responsável técnico de " + tec.ResponsavelTecnico.Pessoa.Nome + " para " + respNovo.Pessoa.Nome + " no alvará sanitário.", null);
            tec.ResponsavelTecnico = respNovo;
            tec.Alvara = AlvaraSanitario;

            Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Update(tec);

            e.Cancel = true;

            gvTecnicos.CancelEdit();
        }

        protected void gvInclusos_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var tec = (VsAlvsanRespTecIncCDL)gvInclusos.GetRow(gvInclusos.FindVisibleIndexByKeyValue(e.Keys["Id"]));
            ResponsavelTecnicoCDL respNovo = new ResponsavelTecnicoCDL();

            if (e.NewValues["ResponsavelTecnico.Id"] != null)
                respNovo = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["ResponsavelTecnico.Id"]));
            else
            {
                e.Cancel = true;
                gvInclusos.CancelEdit();
                return;
            }

            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(Processo, "Foi alterado o responsável técnico de " + tec.ResponsavelTecnico.Pessoa.Nome + " para " + respNovo.Pessoa.Nome + " na inclusão de responsável técnico.", null);
            tec.ResponsavelTecnico = respNovo;
            //tec.InclusaoRt = alvara;

            Singleton<VsAlvsanRespTecIncBLL>.Instance.Update(tec);

            e.Cancel = true;

            gvInclusos.CancelEdit();
        }

        protected void gvRetirados_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var tec = (VsAlvsanRespTecBaixaCDL)gvRetirados.GetRow(gvInclusos.FindVisibleIndexByKeyValue(e.Keys["Id"]));
            ResponsavelTecnicoCDL respNovo = new ResponsavelTecnicoCDL();

            if (e.NewValues["ResponsavelTecnico.Id"] != null)
                respNovo = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["ResponsavelTecnico.Id"]));
            else
            {
                e.Cancel = true;
                gvRetirados.CancelEdit();
                return;
            }
            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(Processo, "Foi alterado o responsável técnico de " + tec.ResponsavelTecnico.Pessoa.Nome + " para " + respNovo.Pessoa.Nome + " da baixa de responsável técnico.", null);
            tec.ResponsavelTecnico = respNovo;
            Singleton<VsAlvsanRespTecBaixaBLL>.Instance.Update(tec);

            e.Cancel = true;

            gvRetirados.CancelEdit();
        }

        protected void odsRespTecAlv_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAlv"] = AlvaraSanitario.Id;
        }

        protected void gvInclusos_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var tec = new VsAlvsanRespTecIncCDL();

            if (e.NewValues["ResponsavelTecnico.Id"] != null)
                tec.ResponsavelTecnico = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["ResponsavelTecnico.Id"]));
            else
            {
                e.Cancel = true;
                gvInclusos.CancelEdit();
                return;
            }

            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(Processo, "Foi adicionado o responsável técnico " + tec.ResponsavelTecnico.Pessoa.Nome + " na inclusão de responsável técnico.", null);
            tec.InclusaoRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(Processo.Id);

            Singleton<VsAlvsanRespTecIncBLL>.Instance.Insert(tec);

            e.Cancel = true;

            gvInclusos.CancelEdit();
        }

        protected void gvTecnicos_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            var teste = e.Values["ResponsavelTecnico.Id"];
            ResponsavelTecnicoCDL respNovo = new ResponsavelTecnicoCDL();

            if (teste != null)
                respNovo = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(teste));

            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(Processo, "Foi removido o responsável técnico " + respNovo.Pessoa.Nome + " da do alvará sanitário.", null);
        }

        protected void gvInclusos_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            var teste = e.Values["ResponsavelTecnico.Id"];
            ResponsavelTecnicoCDL respNovo = new ResponsavelTecnicoCDL();

            if (teste != null)
                respNovo = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(teste));

            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(Processo, "Foi removido o responsável técnico " + respNovo.Pessoa.Nome + " da inclusão de responsável técnico.", null);

        }

        //protected void pRespTecAlv_Init(object sender, EventArgs e)
        //{
        //    //pRespTecAlv.ClientVisible = alvara != null && !Singleton<VsControleEntregaAlvaraBLL>.Instance.ExisteControleParaProcesso(processo.Id);
        //}

        protected void gvTecnicos_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var tec = new AlvaraSanitarioTecnicoCDL();

            if (e.NewValues["ResponsavelTecnico.Id"] != null)
                tec.ResponsavelTecnico = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["ResponsavelTecnico.Id"]));
            else
            {
                e.Cancel = true;
                gvInclusos.CancelEdit();
                return;
            }

            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(Processo, "Foi adicionado o responsável técnico " + tec.ResponsavelTecnico.Pessoa.Nome + " no alvará sanitário.", null);
            tec.Alvara = AlvaraSanitario;

            Singleton<AlvaraSanitarioTecnicoBLL>.Instance.Insert(tec);

            e.Cancel = true;

            gvTecnicos.CancelEdit();
        }

        //Só é feito isso para tratar processos antigos em que o alvará em si é o processo de baixa de RT ou inclusão de RT
        protected void rdpRespTecs_Load(object sender, EventArgs e)
        {
            if (AlvaraSanitario != null)
            {
                if (AlvaraSanitario.TipoProcesso.Id == 10)
                    rdpRespTecs.HeaderText = "Responsáveis técnicos sendo incluidos";
                else if (AlvaraSanitario.TipoProcesso.Id == 42)
                    rdpRespTecs.HeaderText = "Responsáveis técnicos sendo retirados";
            }
        }
    }
}