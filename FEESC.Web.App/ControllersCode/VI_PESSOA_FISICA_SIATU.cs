using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;
using FEESC.Framework.BLL;
using Aquarium.Data;
using NHibernate;
using System.Data;
using FEESC.Framework.List;
using NHibernate.Mapping;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;

namespace Visa {
    public class VI_PESSOA_FISICA_SIATU : Aquarium.Data.IActionHandler {
        #region IActionHandler Members

        public void AfterSqlAction(ActionArgs args, ActionResult result) {
            throw new Exception("The method or operation is not implemented.");
            }

        public void BeforeSqlAction(ActionArgs args, ActionResult result) {
            if (args.CommandName.Equals("Insert") || args.CommandName.Equals("Update")) {
                try {
                    result.Canceled = true;
                    String Fretorno = "";
                    string LogradForaBlu = "";
                    string Complemento = "";
                    string telefone = "";
                    string email = "";
                    string bairroForaBlu = "";
                    DateTime data;
                    if (args["LOGRAD_FORA_BLU"].Value != null)
                        LogradForaBlu = args["LOGRAD_FORA_BLU"].Value.ToString();
                    if (args["COMPLEMENTO"].Value != null)
                        Complemento = args["COMPLEMENTO"].Value.ToString();
                    if (args["TELEFONE"].Value != null)
                        telefone = args["TELEFONE"].Value.ToString();
                    if (args["EMAIL"].Value != null)
                        email = args["EMAIL"].Value.ToString();
                    if (args["BAIRO_FORA_BLU"].Value != null)
                       bairroForaBlu =args["BAIRO_FORA_BLU"].Value.ToString();
                   //if (args["DATA_NASC"].Value != null)
                       data = Convert.ToDateTime(args["DATA_NASC"].Value.ToString());

                    Singleton<ViPessoaFisicaSiatuBLL>.Instance.InseriPessoaSiatuPagina(
                       false,
                       0,
                       args["CPF_CNPJ_FORM"].Value.ToString(),
                       args["RAZAO_SOCIAL"].Value.ToString(),
                       int.Parse(args["ID_LOGRADOURO"].Value.ToString()),
                       LogradForaBlu,
                       int.Parse(args["NUMERO"].Value.ToString()),
                       Complemento,
                       int.Parse(args["ID_BAIRRO"].Value.ToString()),
                       int.Parse(args["ID_ESTADO"].Value.ToString()),
                       int.Parse(args["ID_MUNICIPIO"].Value.ToString()),
                       telefone,
                       email,
                       int.Parse(args["CEP"].Value.ToString()),
                       data,
                       args["RG"].Value.ToString(),
                       args["NOME_MAE"].Value.ToString(),
                       bairroForaBlu,
                       Fretorno);
                    } catch (Exception e) {
                    if (e.InnerException != null) {
                        result.Errors.Add(e.InnerException.Message);
                        }
                    result.Errors.Add(e.Message);
                    }
                }
            }

        public void ExecuteAction(ActionArgs args, ActionResult result) {
            throw new Exception("The method or operation is not implemented.");
            }

        #endregion
        }
    }
