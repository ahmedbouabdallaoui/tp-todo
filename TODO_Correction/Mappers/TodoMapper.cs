using TODO_Correction.Models;
using TODO_Correction.ViewModels;

namespace TODO_Correction.Mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVM vm)
        {
            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                Statut = vm.Statut,
                DateLimite = vm.DateLimite,
            };
        }




        //Mappage 
       /* todo.Libelle = vm.Libelle;
            todo.DateLimite = vm.DateLimite;
            todo.Statut = vm.Statut;
            todo.Description = vm.Description; */

    }
}
