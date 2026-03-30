
namespace APIVue
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //CORS
            builder.Services.AddCors();

            var app = builder.Build();

            app.UseCors(policy =>
                        policy.AllowAnyOrigin()
                               .AllowAnyHeader()
                               .AllowAnyMethod());

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            var dsXe = new List<XeHoi>
            {
                new XeHoi{MaXe = 1, TenXe = "Camry"},
                new XeHoi{MaXe = 2, TenXe = "Civic"}
            };

            var xeApi = app.MapGroup("api/XeHoi");

            //Get list
            xeApi.MapGet("", () => dsXe);

            //Get by ID
            xeApi.MapGet("/{id}", (int id) =>
            {
                var xe = dsXe.FirstOrDefault(x => x.MaXe == id);
                return xe is null ? Results.NotFound() : Results.Ok(xe);
            });
            //create
            xeApi.MapPost("", (XeHoi xe) =>
            {
                var xedb = dsXe.FirstOrDefault(x => x.MaXe == xe.MaXe);
                if (xedb != null) return Results.BadRequest();
                dsXe.Add(xe);
                return Results.Ok(xe);
            });
            //Edit
            xeApi.MapPut("/{id}", (int id, XeHoi xeupdate) =>
            {
                var xedb = dsXe.FirstOrDefault(x => x.MaXe == id);
                if (xedb == null) return Results.NotFound();
                xedb.TenXe = xeupdate.TenXe;
                return Results.Ok(xedb);
            });
            //Delete
            xeApi.MapDelete("/{id}", (int id) =>
            {
                var xedb = dsXe.FirstOrDefault(x => x.MaXe == id);
                if (xedb == null) return Results.NotFound();
                dsXe.Remove(xedb);
                return Results.Ok();
            });


            app.Run();
        }
    }

    public class XeHoi
    {
        public int MaXe { get; set; }
        public string TenXe { get; set; }
    }
}
