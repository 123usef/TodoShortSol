using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace TodoShort.Models
{

    //POCCO Class : 
    public class Todo
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
        public Todo()
        {
            
        }

        public Todo(string Name , string Description , int CategoryId)
        {
            this.Name = Name;
            this.Description = Description;
            this.CategoryId = CategoryId;
        }

        public Category category { get; set; }


        [ForeignKey("category")]
        public int CategoryId { get; set; }


    }
}
