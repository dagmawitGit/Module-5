using Microsoft.AspNetCore.Authentication; 
var builder = WebApplication.CreateBuilder(args);
builder.Services .AddAuthentication("Training") .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("Training", null);
builder.Services.AddAuthorization(); 
builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddControllers();

builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});
builder.Services
    .AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();
var app = builder.Build();
app.UseRouting();
app.UseAuthentication(); // Who are you? 
app.UseAuthorization(); // Are you allowed?

app.MapGet("/api/assessments/results", () => Results.Ok(new { courseCode = "CS-101", studentId = "S-001", letterGrade = "A" })) .RequireAuthorization();
app.Run();
