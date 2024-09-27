using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Helpers
{
    public class ConstMessage
    {
        public const string Deleted = "Se elimino correctamente la información";
        public const string Duplicated = "Ya existe la información";
        public const string NotFound = "No se encontró";
        public const string Error = "Ha ocurrido un error inesperado, intente más tarde";
        public const string Saved = "Se guardo correctamente la información";
        public const string NoDeleted = "No se elimino la información";
        public const string NoSaved = "No se guardo la información";
        public const string NoUpdated = "No se actualizo la información";
        public const string LoginWrong = "Usuario o contraseña incorrectos";
        public const string PasswordWrong = "La contraseña actual no es correcta";
        public const string PasswordUpdated = "Se actualizo correctamente la información";
        public const string Updated = "Se actualizo correctamente la información";
        public const string NotSendEmail = "Ha ocurrido un error al enviar el mensaje";
    }
}
