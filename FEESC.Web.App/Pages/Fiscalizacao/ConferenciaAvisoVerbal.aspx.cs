using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;

namespace Visa.Pages.Fiscalizacao
{
    public partial class ConferenciaAvisoVerbal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gridAvisoVerbal_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
        {
           // memoObs
            if (!e.Expanded)
            {
                return;
            }

            object obs = gridAvisoVerbal.GetRowValues(e.VisibleIndex, "Observacao");
            if (obs == null)
            {
                return;
            }

            ASPxMemo memo = (ASPxMemo)gridAvisoVerbal.FindDetailRowTemplateControl(e.VisibleIndex, "memoObs");
            memo.Text = obs.ToString();

            var idAvisoVerbal = gridAvisoVerbal.GetRowValues(e.VisibleIndex, "Id");
            ASPxLabel lbNomePessoa = gridAvisoVerbal.FindDetailRowTemplateControl(e.VisibleIndex, "lbNomePessoa") as ASPxLabel;
            ASPxLabel lbCpfPessoa = gridAvisoVerbal.FindDetailRowTemplateControl(e.VisibleIndex, "lbCpfPessoa") as ASPxLabel;

            AvisoVerbalCDL avisoVerbal = Singleton<AvisoVerbalBLL>.Instance.SelectByKey(idAvisoVerbal);
            if (avisoVerbal.Pessoa == null)
            {
                lbNomePessoa.Text = "não informado";
                lbCpfPessoa.Text = "não informado";
            }
            else
            {
                lbNomePessoa.Text = avisoVerbal.Pessoa.Nome;
                lbCpfPessoa.Text = avisoVerbal.Pessoa.CpfCnpjFormatado;
            }
        }

        protected void odsAvisoVerbal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(
                Int32.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));

            e.InputParameters["idFiscal"] = fiscal.Id;
        }

        protected void gridAvisoVerbal_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            if (e.ButtonID.Equals("concluir"))
            {
                ITransaction trans = Singleton<AvisoVerbalBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    int idAvisoVerbal = Convert.ToInt32(gridAvisoVerbal.GetRowValues(e.VisibleIndex, "Id"));
                    AvisoVerbalCDL avisoVerbal = Singleton<AvisoVerbalBLL>.Instance.SelectByKey(idAvisoVerbal);
                    avisoVerbal.Concluido = true;
                    Singleton<AvisoVerbalBLL>.Instance.Update(avisoVerbal);
                    trans.Commit();
                }catch(Exception ex)
                {
                    trans.Rollback();
                    DevExpressMessage.ShowMessage("Ocorreu um erro ao concluir");
                }
                gridAvisoVerbal.DataBind();
            }
        }
    }
}
