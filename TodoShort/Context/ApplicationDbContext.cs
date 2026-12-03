using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TodoShort.Models;

namespace TodoShort.Context
{
    public class ApplicationDbContext : DbContext
    {





        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer(ConnectionString = ""Data Source = ServerName  ; Initial Catalog = DatabaseName ") 
            optionsBuilder.UseSqlServer("Data Source=localhost\\SQLEXPRESS;Database = TodoDemo ;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30 ");
                
                }

        // fLUENT Api

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Category>().
            //    Property(c => c.Name).HasMaxLength(80)
            //    .IsRequired(false);
        }
        public DbSet<Todo> Todos { get; set; }
        
        public DbSet<Category> category { get; set; }

    }
}
