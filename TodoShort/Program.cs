using TodoShort.Context;
//using TodoShort.Migrations;
using TodoShort.Models;

namespace TodoShort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region OldWayBefore Database Connection 
            // string Goal;
            // string goalDescription; 
            // List <Todo> todos = new List<Todo>(); 
            // Console.WriteLine("whats your plan for today say one : ");
            // Goal = Console.ReadLine();


            // Console.WriteLine("whats your plan for today say one : ");
            // goalDescription = Console.ReadLine();
            // Todo todo = new Todo();
            // todo.Name = Goal;
            // todo.Description = goalDescription; 


            //todos.Add(todo); 
            #endregion

            ApplicationDbContext _context = new ApplicationDbContext();

            #region Manual Crud 
            //// add todo in database 
            ////in application Todo 
            //Category category = new Category();
            //category.Name = "Work";
            //category.Email = "yousifdev@gmail.com";

            //_context.category.Add(category);

            //_context.SaveChanges();
            //var categories = _context.category.ToList();

            //foreach (var item in categories)
            //{
            //    Console.WriteLine(item.Id + " " + item.Name);
            //}

            //Todo tod = new Todo("AfterNoon Meeting with al 7onsh ", "Finshing 2 sprints " , 1);

            ////tod.Name = "AfterNoon Meeting with al 7onsh ";
            ////tod.Description = "Finshing 2 sprints ";


            //_context.Todos.Add(tod);
            //_context.SaveChanges();



            int userInput;
            #endregion
            Console.WriteLine("\t\t Welcome to the Todo App ");

            Console.WriteLine(" choose 1 to go into category Control ");
            Console.WriteLine("choose 2 to go into Todo Control");
            userInput = int.Parse(Console.ReadLine());

            if (userInput == 1)
            {
                int userInputCategory;
                Console.WriteLine("1. List All Caqtegories ");
                Console.WriteLine("2. Add Category ");
                Console.WriteLine("3. Delete category  ");
                userInputCategory = int.Parse(Console.ReadLine());

                switch (userInputCategory)
                {
                    case 1:
                        var categories = _context.category.ToList();
                        foreach (var item in categories)
                        {
                            Console.WriteLine(item.Id + " " + item.Name);
                        }
                        break;
                    case 2:
                        Category category = new Category();
                        Console.WriteLine("Enter the name of the category : ");
                        category.Name = Console.ReadLine();
                        Console.WriteLine("Enter the email of the category : ");
                        category.Email = Console.ReadLine();
                        _context.category.Add(category);
                        _context.SaveChanges();
                        break;
                    case 3:
                        Console.WriteLine("Enter the id of the category to delete : ");
                        int idToDelete = int.Parse(Console.ReadLine());
                        var categoryToDelete = _context.category.Find(idToDelete);
                        if (categoryToDelete != null)
                        {
                            _context.category.Remove(categoryToDelete);
                            _context.SaveChanges();
                            Console.WriteLine("Category deleted successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Category not found.");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

            }
            else if (userInput == 2)
            {
                int userInputTodo;
                Console.WriteLine("1. List All Todos ");
                Console.WriteLine("2. Add Todo ");
                Console.WriteLine("3. Delete Todo  ");
                userInputTodo = int.Parse(Console.ReadLine());
                switch (userInputTodo)
                {
                    case 1:
                        var todos = _context.Todos.ToList();
                        foreach (var item in todos)
                        {
                            Console.WriteLine(item.Id + " " + item.Name + " " + item.Description);
                        }
                        break;
                    case 2:
                        Todo todo = new Todo();
                        Console.WriteLine("Enter the name of the todo : ");
                        todo.Name = Console.ReadLine();
                        Console.WriteLine("Enter the description of the todo : ");
                        todo.Description = Console.ReadLine();
                        Console.WriteLine("Enter the category id of the todo : ");
                        todo.CategoryId = int.Parse(Console.ReadLine());
                        _context.Todos.Add(todo);
                        _context.SaveChanges();
                        break;
                    case 3:
                        Console.WriteLine("Enter the id of the todo to delete : ");
                        int idToDeleteTodo = int.Parse(Console.ReadLine());
                        var todoToDelete = _context.Todos.Find(idToDeleteTodo);
                        if (todoToDelete != null)
                        {
                            _context.Todos.Remove(todoToDelete);
                            _context.SaveChanges();
                            Console.WriteLine("Todo deleted successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Todo not found.");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

            }


        }
    }
}
