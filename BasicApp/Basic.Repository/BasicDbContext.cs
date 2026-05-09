using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Basic.Repository
{
    public class BasicDbContext: DbContext
    {
        public BasicDbContext(DbContextOptions<BasicDbContext> options) : base(options)
        { 
            
        }
    }
}
