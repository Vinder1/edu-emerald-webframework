using Amber;
using Emerald;
using System.Reflection;
using Amber.Middleware;
using Emerald.Services.Logging;
using Amber.Validation;
using Amber.Dto;

var app = new HttpApp("http://localhost:5000/");

//DefaultConfigFileInitializer.Initialize("config.json");
app.AddServiceConfigurator("config.json");

app.UseStaticFiles("public");

app.AddControllersFromAssembly(Assembly.GetExecutingAssembly());

app.UseLogger<ConsoleLogger>();
app.UseExceptionHandler<ErrorPageExceptionHandler>();

app.AddValidator<SignUpDto, UserCreateValidator>();
app.AddValidator<UpdateUserDto, UserUpdateValidator>();
app.AddValidator<CreateFileDto,  FileCreateValidator>();
app.AddValidator<CreateDirectoryDto,  DirectoryCreateValidator>();
app.AddValidator<NewProjectDto, ProjectCreateValidator>();

app.AddMiddleware<StopwatchMiddleware>();
app.AddStaticFilesMiddleware();
app.AddEndPointFindMiddleware();
app.AddMiddleware<AuthenticationMiddleware>();
app.AddMiddleware<AuthorizationMiddleware>();
app.AddMiddleware<JsonBodyParserMiddleware>();
app.AddMiddleware<ValidationMiddleware>();

app.Build();

var appTokenSource = new CancellationTokenSource();
Console.CancelKeyPress += (s, e) =>
{
    appTokenSource.Cancel();
};

await app.RunAsync(appTokenSource.Token);