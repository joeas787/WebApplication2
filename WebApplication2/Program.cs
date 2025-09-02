namespace WebApplication2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();
            //builder.Services.Add();

            if (app.Environment.IsDevelopment()) { 
            
            
   app.UseDeveloperExceptionPage();
            
            }
            
//

                app.MapGet("/", async context =>
                {



                    await context.Response.WriteAsync("hello");


                });








          
            app.Run();
        }
    }
}
