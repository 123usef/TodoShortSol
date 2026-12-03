using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TodoShort.Models
{
    public class Category
    {
        //[Key]
        public int Id { get; set; }
        
        //[MaxLength(80)]
        //[DataType(DataType.Text)]
        public string? Name { get; set; }
        //[DataType(DataType.EmailAddress)]

        public string  Email { get; set; }

        public List<Todo> todos { get; set; } = new List<Todo>();

    }
}
