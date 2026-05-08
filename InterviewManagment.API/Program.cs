namespace InterviewManagment.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddOpenApiDocument(config =>
            //{
            //    config.DocumentName = "InterviewManagmentAPI";
            //    config.Title = "Interview Managment API";
            //    config.Version = "v1";
            //});


            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                //app.UseOpenApi();
                //app.UseSwaggerUi();
                app.UseDeveloperExceptionPage();
            }


            app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}
