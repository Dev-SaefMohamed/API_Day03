
using API_G02.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace API_G02
{
    public class Program
    {
        // 1- Domain models - Mapping 
        //    Dbcontext - Pkges - DB

        // 2- Logic(Endpoints)(Controller)
        // call Context

        // Repository Layer : sql queries : Endpoint > Repo > Context
        // Service Layer : buissines logic : Emdpoint > Service > REpo > context

        // Domain model
        // 1- serialization ?
        // 2- Business ?    No

        // Custom class
        // 1- NO NP >> serialization smooth
        // 2- Flexibility 
        // Merge more than one model
        // req properties (Light)
        // 3- Secure! Performance!
        // 4- Clean >> separation of concern (Maintain-Test)
        // Data transfere object (DTO) >> Record (self >> LinkedIn)
        // ViewModel
        // Practice : DTO All the way >> object transfere between client and server

        // EndPoint : Dept Name + No Emp
        // 0 - DTO
        // 1 - Req (Route)
        // 2- Logic (Mapping)
        // 3- Res (Status Code)

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers()
                .AddNewtonsoftJson(
                X => X.SerializerSettings
                .ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            #region AddDatabase
            builder.Services.AddDbContext<SocietyDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Rowad"));
            });
            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();
            // NAming Convention Routing
            // attribute Routing

            app.Run();
        }
    }
}
