using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Administrativo
{
    public partial class CadPalestras : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

      
        protected void odsAgendaPalestras_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("indexGridPalestras");
            var id = Convert.ToInt32(gridPalestras.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            e.InputParameters["idPalestra"] = id;
        }

        protected void odsColaboradorPalestra_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            ASPxGridView grid = gridPalestras.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridPalestras")), "gridAgendaPalestras") as ASPxGridView;

            var id = Convert.ToInt32(grid.GetRowValues(Convert.ToInt32(hfLinhaExpandida.Get("indexGridAgendaPalestras")), "Id"));

            e.InputParameters["idPalestra"] = id;
        }

        protected void odsAgendaMedicaColaborador_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {

            ASPxGridView gridAgendaPalestras = gridPalestras.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridPalestras")), "gridAgendaPalestras") as ASPxGridView;

            ASPxGridView gridColaboradorPalestras = gridAgendaPalestras.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridAgendaPalestras")), "gridColaboradorPalestras") as ASPxGridView;
            
            var id = Convert.ToInt32(gridColaboradorPalestras.GetRowValues(Convert.ToInt32(hfLinhaExpandida.Get("indexGridColaboradorPalestras")), "Id"));

            e.InputParameters["idPalestraColaborador"] = id;
        }

        protected void gridColaboradorPalestras_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var grid = sender as ASPxGridView;
            var id = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "IdPessoaPf"));

            if (e.Column.FieldName.Equals("nome"))
            {
                e.Value = Singleton<PessoaPfBLL>.Instance.SelectByKey(id).Nome;
            }

            if (e.Column.FieldName.Equals("pessoa.Cpf"))
            {
                e.Value = Singleton<PessoaPfBLL>.Instance.SelectByKey(id).CpfCnpj;
            }                      

            if (e.Column.FieldName.Equals("pessoa.Telefone"))
            {
                e.Value = Singleton<PessoaPfBLL>.Instance.SelectByKey(id).Telefone;
            }

        }

        protected void gridAgendaMedicaColaboradores_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var grid = sender as ASPxGridView;
            var id = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "Id"));
            var consulta = Singleton<ConsultaMedColaboradorBLL>.Instance.SelectByKey(id);

            if (e.Column.FieldName.Equals("pessoa.Cpf"))
            {
                e.Value = Singleton<PessoaPfBLL>.Instance.SelectByKey(id).CpfCnpj;
            }
        }
       
        protected void gridPalestras_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var palestrante = Singleton<VsPalestranteBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["IdPalestrante.usuarioSiatu.Nome"]));

            e.NewValues.Add("IdPalestrante", palestrante);

            e.NewValues.Remove("IdPalestrante.usuarioSiatu.Nome");

        }

        protected void gridPalestras_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var palestrante = Singleton<VsPalestranteBLL>.Instance.SelectByKey(Convert.ToInt32(e.NewValues["IdPalestrante.usuarioSiatu.Nome"]));
           
            e.NewValues.Add("IdPalestrante", palestrante);

            e.NewValues.Remove("IdPalestrante.usuarioSiatu.Nome");
           
            e.OldValues.Remove("IdPalestrante.usuarioSiatu.Nome");

        }

        
        protected void gridAgendaPalestras_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("indexGridPalestras");
            var id = Convert.ToInt32(gridPalestras.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));

            e.NewValues.Add("Palestra", Singleton<PalestraBLL>.Instance.SelectByKey(id));

            e.NewValues.Remove("Palestra.Id");

        }

        protected void gridAgendaPalestras_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var numLinhaExpandida = hfLinhaExpandida.Get("indexGridPalestras");
            var id = Convert.ToInt32(gridPalestras.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));

            e.NewValues.Add("Palestra", Singleton<PalestraBLL>.Instance.SelectByKey(id));

            e.NewValues.Remove("Palestra.Id");
            e.OldValues.Remove("Palestra.Id");
        }

        protected void gridColaboradorPalestras_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            ASPxGridView grid = gridPalestras.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridPalestras")), "gridAgendaPalestras") as ASPxGridView;

            var IdPalestraAgenda = Convert.ToInt32(grid.GetRowValues(Convert.ToInt32(hfLinhaExpandida.Get("indexGridAgendaPalestras")), "Id"));
                      
            var numLinhaExpandida = hfLinhaExpandida.Get("indexGridAgendaPalestras");

            var cpf = e.NewValues["pessoa.Cpf"].ToString().Replace(".", "").Replace("-", "");

            e.NewValues.Add("IdPessoaPf", Singleton<PessoaPfBLL>.Instance.RetornarPessoaPorCpf(cpf).Id);

            e.NewValues.Add("IdPalestraAgenda", IdPalestraAgenda);

            e.NewValues.Remove("Palestra.Cpf");
        }
              
        protected void gridAgendaMedicaColaboradores_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            //ASPxGridView gridPalestraAgenda = gridPalestras.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridPalestras")), "gridAgendaPalestras") as ASPxGridView;
            
            //ASPxGridView gridColaboradorPalestras = gridPalestraAgenda.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridAgendaPalestras")), "gridColaboradorPalestras") as ASPxGridView;

            //var idColaboradorPalestra = Convert.ToInt32(gridColaboradorPalestras.GetRowValues(Convert.ToInt32(hfLinhaExpandida.Get("indexGridColaboradorPalestras")), "Id"));

            //e.NewValues.Add("PalestraColaborador", Singleton<PalestraColaboradorBLL>.Instance.SelectByKey(idColaboradorPalestra));

            ////MONTAR OBJETO
            //var dataPalestra = gridPalestraAgenda.GetRowValues(Convert.ToInt32(hfLinhaExpandida.Get("indexGridColaboradorPalestras")), "DataPalestra");

            //var horaInicio = gridPalestraAgenda.GetRowValues(Convert.ToInt32(hfLinhaExpandida.Get("indexGridColaboradorPalestras")), "HoraPalestra");

            //var agMedCartSaude = new AgendaMedicoCartSaudeCDL();

            //agMedCartSaude.DataAgenda = Convert.ToDateTime(dataPalestra);

            //agMedCartSaude.HoraInicio = Convert.ToDateTime(horaInicio);
            

            //e.NewValues.Add("AgMedCartSaude", Singleton<PalestraColaboradorBLL>.Instance.SelectByKey(idColaboradorPalestra));
                      
            ////

        }

        protected void CallbackAgendaMedica_Callback(object source, CallbackEventArgs e)
        {
            //Deserializa objeto vindo do javascript
            JavaScriptSerializer ser = new JavaScriptSerializer();
            var dict = ser.Deserialize<Dictionary<string, object>>(e.Parameter);

            //pegar colaboradorPalestra dos outros grids(pai)
            ASPxGridView gridPalestraAgenda = gridPalestras.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridPalestras")), "gridAgendaPalestras") as ASPxGridView;

            ASPxGridView gridColaboradorPalestras = gridPalestraAgenda.FindDetailRowTemplateControl(Convert.ToInt32(hfLinhaExpandida.Get("indexGridAgendaPalestras")), "gridColaboradorPalestras") as ASPxGridView;

            var idColaboradorPalestra = Convert.ToInt32(gridColaboradorPalestras.GetRowValues(Convert.ToInt32(hfLinhaExpandida.Get("indexGridColaboradorPalestras")), "Id"));


            //Monta consulta para inserir no banco
            var consultaMedica = new ConsultaMedColaboradorCDL();

            consultaMedica.AgMedCartSaude = Singleton<AgendaMedicoCartSaudeBLL>.Instance.SelectByKey(Convert.ToInt32(dict["IdAgendaMedCart"]));

            consultaMedica.Compareceu = Convert.ToInt32(dict["Compareceu"]) == 1 ? FEESC.Model.CDL.Visa.ConsultaMedColaboradorCDL.EnumCompareceu.Sim : 
                                                                                        FEESC.Model.CDL.Visa.ConsultaMedColaboradorCDL.EnumCompareceu.Não;

            consultaMedica.PalestraColaborador = Singleton<PalestraColaboradorBLL>.Instance.SelectByKey(idColaboradorPalestra);

            //consultaMedica.PessoaFisica = Singleton<ViPessoaFisicaSiatuBLL>.Instance.SelectByKey(consultaMedica.AgMedCartSaude.MedicoCarteiraSaude.PfSiatu.Id);
                     
            var i = Singleton<ConsultaMedColaboradorBLL>.Instance;

            ITransaction trans = i.CurrentSession.BeginTransaction();
            try
            {
                i.Insert(consultaMedica);
                trans.Commit();
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Registro adicionado com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);

            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                //AVISO CUSTOMIZADO DO ERRO
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro ao inserir registro, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
            }
        }



    }
}