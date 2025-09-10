// using Microsoft.AspNetCore.Diagnostics;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
// using System.Text;
// using System.Text.Json.Serialization;
// using Microsoft.OpenApi.Models;
// using payroll.web.Data;
// using payroll.web.Services;
// using FluentValidation;
// using System.Reflection;
// using Serilog;
// using Microsoft.Extensions.Diagnostics.HealthChecks;

// var builder = WebApplication.CreateBuilder(args);
// Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// // --- Serilog Logging ---
// builder.Host.UseSerilog((context, services, configuration) => configuration
//     .ReadFrom.Configuration(context.Configuration)
//     .ReadFrom.Services(services));

// // --- Kestrel configuration ---
// builder.WebHost.ConfigureKestrel(options =>
// {
//     options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:KeepAliveTimeoutMinutes", 5));
//     options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:RequestHeadersTimeoutMinutes", 5));
// });

// // --- Add services ---
// builder.Services.AddControllers()
//     .AddJsonOptions(options =>
//     {
//         options.JsonSerializerOptions.PropertyNamingPolicy = null;
//         options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//     });

// builder.Services.AddScoped<IEarningsService, EarningsService>();
// builder.Services.AddScoped<IDeductionService, DeductionService>();
// builder.Services.AddScoped<CalendarImporter>();
// builder.Services.AddScoped<IEmployeeSalaryMappingService, EmployeeSalaryMappingService>();

// // --- CORS policy ---
// var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
// if (allowedOrigins == null || allowedOrigins.Length == 0)
// {
//     throw new InvalidOperationException("CORS allowed origins are not configured in appsettings.json.");
// }

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowFrontend", corsBuilder =>
//     {
//         corsBuilder.WithOrigins(allowedOrigins)
//                    .AllowAnyMethod() // Allow GET, POST, etc.
//                    .AllowAnyHeader() // Allow Authorization, Content-Type, etc.
//                    .AllowCredentials();
//     });
// });

// // --- EF Core DbContext ---
// builder.Services.AddDbContext<PayrollDbContext>(options =>
// {
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
//     if (builder.Environment.IsDevelopment())
//     {
//         options.EnableSensitiveDataLogging()
//                .LogTo(Console.WriteLine, LogLevel.Information);
//     }
// });

// // --- JWT Authentication ---
// var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
// if (jwtKey.Length < 16) throw new InvalidOperationException("JWT Key must be at least 16 characters long.");
// var issuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured.");
// var audience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured.");

// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = issuer,
//         ValidAudience = audience,
//         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
//     };
// });

// // --- Authorization ---
// builder.Services.AddAuthorization();

// // --- Swagger ---
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new OpenApiInfo
//     {
//         Title = "Payroll API",
//         Version = "v1",
//         Description = "API for Payroll Management System"
//     });

//     var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
//     var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
//     Console.WriteLine($"XML Path: {xmlPath}, Exists: {File.Exists(xmlPath)}");
//     if (File.Exists(xmlPath))
//     {
//         c.IncludeXmlComments(xmlPath);
//     }

//     c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//     {
//         In = ParameterLocation.Header,
//         Description = "Enter JWT as: Bearer <token>",
//         Name = "Authorization",
//         Type = SecuritySchemeType.ApiKey,
//         Scheme = "Bearer"
//     });

//     c.AddSecurityRequirement(new OpenApiSecurityRequirement
//     {
//         {
//             new OpenApiSecurityScheme
//             {
//                 Reference = new OpenApiReference
//                 {
//                     Type = ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 }
//             },
//             Array.Empty<string>()
//         }
//     });
// });

// builder.Services.AddHealthChecks()
//                 .AddDbContextCheck<PayrollDbContext>();

// var app = builder.Build();

// // --- Global Exception Handler ---
// app.UseExceptionHandler(errorApp =>
// {
//     errorApp.Run(async context =>
//     {
//         context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//         context.Response.ContentType = "application/json";

//         var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
//         if (exceptionHandlerPathFeature != null)
//         {
//             var ex = exceptionHandlerPathFeature.Error;
//             app.Logger.LogError(ex, "Unhandled exception");
//             var errorResponse = new
//             {
//                 error = "An unexpected error occurred",
//                 details = app.Environment.IsDevelopment() ? ex.Message : null
//             };
//             await context.Response.WriteAsJsonAsync(errorResponse);
//         }
//     });
// });

// // --- Serve static files from wwwroot ---
// app.UseStaticFiles(); // Serves files from wwwroot by default
// app.UseStaticFiles(new StaticFileOptions
// {
//     FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
//         Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Uploads")),
//     RequestPath = "/Uploads"
// });

// // --- Swagger ---
// app.UseSwagger();
// app.UseSwaggerUI(c =>
// {
//     c.SwaggerEndpoint("/swagger/v1/swagger.json", "Payroll API V1");
//     c.RoutePrefix = "swagger";
// });

// // --- Middleware pipeline ---
// if (!app.Environment.IsDevelopment())
// {
//     app.UseHttpsRedirection();
// }

// app.UseCors("AllowFrontend");
// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();
// app.MapHealthChecks("/health");

// try
// {
//     app.Logger.LogInformation("Application starting at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     app.Run();
// }
// catch (Exception ex)
// {
//     app.Logger.LogCritical(ex, "Application failed to start at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     throw;
// }

// using Microsoft.AspNetCore.Diagnostics;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
// using System.Text;
// using System.Text.Json.Serialization;
// using Microsoft.OpenApi.Models;
// using payroll.web.Data;
// using payroll.web.Services;
// using FluentValidation;
// using System.Reflection;
// using Serilog;
// using Microsoft.Extensions.Diagnostics.HealthChecks;

// var builder = WebApplication.CreateBuilder(args);
// Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// // --- Serilog Logging ---
// builder.Host.UseSerilog((context, services, configuration) => configuration
//     .ReadFrom.Configuration(context.Configuration)
//     .ReadFrom.Services(services));

// // --- Kestrel configuration ---
// builder.WebHost.ConfigureKestrel(options =>
// {
//     options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:KeepAliveTimeoutMinutes", 5));
//     options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:RequestHeadersTimeoutMinutes", 5));
// });

// // --- Add services ---
// builder.Services.AddControllers()
//     .AddJsonOptions(options =>
//     {
//         options.JsonSerializerOptions.PropertyNamingPolicy = null;
//         options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//     });

// builder.Services.AddScoped<IEarningsService, EarningsService>();
// builder.Services.AddScoped<IDeductionService, DeductionService>();
// builder.Services.AddScoped<CalendarImporter>();
// builder.Services.AddScoped<IEmployeeSalaryMappingService, EmployeeSalaryMappingService>();
// builder.Services.AddScoped<PayrollService>();

// // --- CORS policy ---
// var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
// if (allowedOrigins == null || allowedOrigins.Length == 0)
// {
//     throw new InvalidOperationException("CORS allowed origins are not configured in appsettings.json.");
// }

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowFrontend", corsBuilder =>
//     {
//         corsBuilder.WithOrigins(allowedOrigins)
//                    .AllowAnyMethod()
//                    .AllowAnyHeader()
//                    .AllowCredentials();
//     });
// });

// // --- EF Core DbContext ---
// builder.Services.AddDbContext<PayrollDbContext>(options =>
// {
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
//     if (builder.Environment.IsDevelopment())
//     {
//         options.EnableSensitiveDataLogging()
//                .LogTo(Console.WriteLine, LogLevel.Information);
//     }
// });

// // --- JWT Authentication ---
// var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
// if (jwtKey.Length < 16) throw new InvalidOperationException("JWT Key must be at least 16 characters long.");
// var issuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured.");
// var audience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured.");

// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = issuer,
//         ValidAudience = audience,
//         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
//     };
// });

// // --- Authorization ---
// builder.Services.AddAuthorization();

// // --- Swagger ---
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new OpenApiInfo
//     {
//         Title = "Payroll API",
//         Version = "v1",
//         Description = "API for Payroll Management System"
//     });

//     var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
//     var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
//     Console.WriteLine($"XML Path: {xmlPath}, Exists: {File.Exists(xmlPath)}");
//     if (File.Exists(xmlPath))
//     {
//         c.IncludeXmlComments(xmlPath);
//     }

//     c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//     {
//         In = ParameterLocation.Header,
//         Description = "Enter JWT as: Bearer <token>",
//         Name = "Authorization",
//         Type = SecuritySchemeType.ApiKey,
//         Scheme = "Bearer"
//     });

//     c.AddSecurityRequirement(new OpenApiSecurityRequirement
//     {
//         {
//             new OpenApiSecurityScheme
//             {
//                 Reference = new OpenApiReference
//                 {
//                     Type = ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 }
//             },
//             Array.Empty<string>()
//         }
//     });
// });

// builder.Services.AddHealthChecks()
//                 .AddDbContextCheck<PayrollDbContext>();

// var app = builder.Build();

// // --- Global Exception Handler ---
// app.UseExceptionHandler(errorApp =>
// {
//     errorApp.Run(async context =>
//     {
//         context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//         context.Response.ContentType = "application/json";

//         var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
//         if (exceptionHandlerPathFeature != null)
//         {
//             var ex = exceptionHandlerPathFeature.Error;
//             app.Logger.LogError(ex, "Unhandled exception");
//             var errorResponse = new
//             {
//                 error = "An unexpected error occurred",
//                 details = app.Environment.IsDevelopment() ? ex.Message : null
//             };
//             await context.Response.WriteAsJsonAsync(errorResponse);
//         }
//     });
// });

// // --- Serve static files from wwwroot ---
// app.UseStaticFiles();
// app.UseStaticFiles(new StaticFileOptions
// {
//     FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
//         Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Uploads")),
//     RequestPath = "/Uploads"
// });

// // --- Swagger ---
// app.UseSwagger();
// app.UseSwaggerUI(c =>
// {
//     c.SwaggerEndpoint("/swagger/v1/swagger.json", "Payroll API V1");
//     c.RoutePrefix = "swagger";
// });

// // --- Middleware pipeline ---
// if (!app.Environment.IsDevelopment())
// {
//     app.UseHttpsRedirection();
// }

// app.UseCors("AllowFrontend");
// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();
// app.MapHealthChecks("/health");

// try
// {
//     app.Logger.LogInformation("Application starting at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     app.Run();
// }
// catch (Exception ex)
// {
//     app.Logger.LogCritical(ex, "Application failed to start at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     throw;
// }


// using Microsoft.AspNetCore.Diagnostics;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
// using System.Text;
// using System.Text.Json.Serialization;
// using Microsoft.OpenApi.Models;
// using payroll.web.Data;
// using payroll.web.Services;
// using FluentValidation;
// using System.Reflection;
// using Serilog;
// using Microsoft.Extensions.Diagnostics.HealthChecks;

// var builder = WebApplication.CreateBuilder(args);
// Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// // --- Serilog Logging ---
// builder.Host.UseSerilog((context, services, configuration) => configuration
//     .ReadFrom.Configuration(context.Configuration)
//     .ReadFrom.Services(services));

// // --- Kestrel configuration ---
// builder.WebHost.ConfigureKestrel(options =>
// {
//     options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:KeepAliveTimeoutMinutes", 5));
//     options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:RequestHeadersTimeoutMinutes", 5));
// });

// // --- Add services ---
// builder.Services.AddControllers()
//     .AddJsonOptions(options =>
//     {
//         options.JsonSerializerOptions.PropertyNamingPolicy = null;
//         options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//     });

// builder.Services.AddScoped<IEarningsService, EarningsService>();
// builder.Services.AddScoped<IDeductionService, DeductionService>();
// builder.Services.AddScoped<CalendarImporter>();
// builder.Services.AddScoped<IEmployeeSalaryMappingService, EmployeeSalaryMappingService>();

// // --- CORS policy ---
// var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
// if (allowedOrigins == null || allowedOrigins.Length == 0)
// {
//     throw new InvalidOperationException("CORS allowed origins are not configured in appsettings.json.");
// }

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowFrontend", corsBuilder =>
//     {
//         corsBuilder.WithOrigins(allowedOrigins)
//                    .AllowAnyMethod() // Allow GET, POST, etc.
//                    .AllowAnyHeader() // Allow Authorization, Content-Type, etc.
//                    .AllowCredentials();
//     });
// });

// // --- EF Core DbContext ---
// builder.Services.AddDbContext<PayrollDbContext>(options =>
// {
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
//     if (builder.Environment.IsDevelopment())
//     {
//         options.EnableSensitiveDataLogging()
//                .LogTo(Console.WriteLine, LogLevel.Information);
//     }
// });

// // --- JWT Authentication ---
// var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
// if (jwtKey.Length < 16) throw new InvalidOperationException("JWT Key must be at least 16 characters long.");
// var issuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured.");
// var audience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured.");

// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = issuer,
//         ValidAudience = audience,
//         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
//     };
// });

// // --- Authorization ---
// builder.Services.AddAuthorization();

// // --- Swagger ---
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new OpenApiInfo
//     {
//         Title = "Payroll API",
//         Version = "v1",
//         Description = "API for Payroll Management System"
//     });

//     var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
//     var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
//     Console.WriteLine($"XML Path: {xmlPath}, Exists: {File.Exists(xmlPath)}");
//     if (File.Exists(xmlPath))
//     {
//         c.IncludeXmlComments(xmlPath);
//     }

//     c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//     {
//         In = ParameterLocation.Header,
//         Description = "Enter JWT as: Bearer <token>",
//         Name = "Authorization",
//         Type = SecuritySchemeType.ApiKey,
//         Scheme = "Bearer"
//     });

//     c.AddSecurityRequirement(new OpenApiSecurityRequirement
//     {
//         {
//             new OpenApiSecurityScheme
//             {
//                 Reference = new OpenApiReference
//                 {
//                     Type = ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 }
//             },
//             Array.Empty<string>()
//         }
//     });
// });

// builder.Services.AddHealthChecks()
//                 .AddDbContextCheck<PayrollDbContext>();

// var app = builder.Build();

// // --- Global Exception Handler ---
// app.UseExceptionHandler(errorApp =>
// {
//     errorApp.Run(async context =>
//     {
//         context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//         context.Response.ContentType = "application/json";

//         var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
//         if (exceptionHandlerPathFeature != null)
//         {
//             var ex = exceptionHandlerPathFeature.Error;
//             app.Logger.LogError(ex, "Unhandled exception");
//             var errorResponse = new
//             {
//                 error = "An unexpected error occurred",
//                 details = app.Environment.IsDevelopment() ? ex.Message : null
//             };
//             await context.Response.WriteAsJsonAsync(errorResponse);
//         }
//     });
// });

// // --- Serve static files from wwwroot ---
// app.UseStaticFiles(); // Serves files from wwwroot by default
// app.UseStaticFiles(new StaticFileOptions
// {
//     FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
//         Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Uploads")),
//     RequestPath = "/Uploads"
// });

// // --- Swagger ---
// app.UseSwagger();
// app.UseSwaggerUI(c =>
// {
//     c.SwaggerEndpoint("/swagger/v1/swagger.json", "Payroll API V1");
//     c.RoutePrefix = "swagger";
// });

// // --- Middleware pipeline ---
// if (!app.Environment.IsDevelopment())
// {
//     app.UseHttpsRedirection();
// }

// app.UseCors("AllowFrontend");
// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();
// app.MapHealthChecks("/health");

// try
// {
//     app.Logger.LogInformation("Application starting at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     app.Run();
// }
// catch (Exception ex)
// {
//     app.Logger.LogCritical(ex, "Application failed to start at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     throw;
// }

// using Microsoft.AspNetCore.Diagnostics;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
// using System.Text;
// using System.Text.Json.Serialization;
// using Microsoft.OpenApi.Models;
// using payroll.web.Data;
// using payroll.web.Services;
// using FluentValidation;
// using System.Reflection;
// using Serilog;
// using Microsoft.Extensions.Diagnostics.HealthChecks;

// var builder = WebApplication.CreateBuilder(args);
// Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// // --- Serilog Logging ---
// builder.Host.UseSerilog((context, services, configuration) => configuration
//     .ReadFrom.Configuration(context.Configuration)
//     .ReadFrom.Services(services));

// // --- Kestrel configuration ---
// builder.WebHost.ConfigureKestrel(options =>
// {
//     options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:KeepAliveTimeoutMinutes", 5));
//     options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:RequestHeadersTimeoutMinutes", 5));
// });

// // --- Add services ---
// builder.Services.AddControllers()
//     .AddJsonOptions(options =>
//     {
//         options.JsonSerializerOptions.PropertyNamingPolicy = null;
//         options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//     });

// builder.Services.AddScoped<IEarningsService, EarningsService>();
// builder.Services.AddScoped<IDeductionService, DeductionService>();
// builder.Services.AddScoped<CalendarImporter>();
// builder.Services.AddScoped<IEmployeeSalaryMappingService, EmployeeSalaryMappingService>();
// builder.Services.AddScoped<PayrollService>();

// // --- CORS policy ---
// var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
// if (allowedOrigins == null || allowedOrigins.Length == 0)
// {
//     throw new InvalidOperationException("CORS allowed origins are not configured in appsettings.json.");
// }

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowFrontend", corsBuilder =>
//     {
//         corsBuilder.WithOrigins(allowedOrigins)
//                    .AllowAnyMethod()
//                    .AllowAnyHeader()
//                    .AllowCredentials();
//     });
// });

// // --- EF Core DbContext ---
// builder.Services.AddDbContext<PayrollDbContext>(options =>
// {
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
//     if (builder.Environment.IsDevelopment())
//     {
//         options.EnableSensitiveDataLogging()
//                .LogTo(Console.WriteLine, LogLevel.Information);
//     }
// });

// // --- JWT Authentication ---
// var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
// if (jwtKey.Length < 16) throw new InvalidOperationException("JWT Key must be at least 16 characters long.");
// var issuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured.");
// var audience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured.");

// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = issuer,
//         ValidAudience = audience,
//         IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
//     };
// });

// // --- Authorization ---
// builder.Services.AddAuthorization();

// // --- Swagger ---
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen(c =>
// {
//     c.SwaggerDoc("v1", new OpenApiInfo
//     {
//         Title = "Payroll API",
//         Version = "v1",
//         Description = "API for Payroll Management System"
//     });

//     var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
//     var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
//     Console.WriteLine($"XML Path: {xmlPath}, Exists: {File.Exists(xmlPath)}");
//     if (File.Exists(xmlPath))
//     {
//         c.IncludeXmlComments(xmlPath);
//     }

//     c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//     {
//         In = ParameterLocation.Header,
//         Description = "Enter JWT as: Bearer <token>",
//         Name = "Authorization",
//         Type = SecuritySchemeType.ApiKey,
//         Scheme = "Bearer"
//     });

//     c.AddSecurityRequirement(new OpenApiSecurityRequirement
//     {
//         {
//             new OpenApiSecurityScheme
//             {
//                 Reference = new OpenApiReference
//                 {
//                     Type = ReferenceType.SecurityScheme,
//                     Id = "Bearer"
//                 }
//             },
//             Array.Empty<string>()
//         }
//     });
// });

// builder.Services.AddHealthChecks()
//                 .AddDbContextCheck<PayrollDbContext>();

// var app = builder.Build();

// // --- Global Exception Handler ---
// app.UseExceptionHandler(errorApp =>
// {
//     errorApp.Run(async context =>
//     {
//         context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//         context.Response.ContentType = "application/json";

//         var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
//         if (exceptionHandlerPathFeature != null)
//         {
//             var ex = exceptionHandlerPathFeature.Error;
//             app.Logger.LogError(ex, "Unhandled exception");
//             var errorResponse = new
//             {
//                 error = "An unexpected error occurred",
//                 details = app.Environment.IsDevelopment() ? ex.Message : null
//             };
//             await context.Response.WriteAsJsonAsync(errorResponse);
//         }
//     });
// });

// // --- Serve static files from wwwroot ---
// app.UseStaticFiles();
// app.UseStaticFiles(new StaticFileOptions
// {
//     FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
//         Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Uploads")),
//     RequestPath = "/Uploads"
// });

// // --- Swagger ---
// app.UseSwagger();
// app.UseSwaggerUI(c =>
// {
//     c.SwaggerEndpoint("/swagger/v1/swagger.json", "Payroll API V1");
//     c.RoutePrefix = "swagger";
// });

// // --- Middleware pipeline ---
// if (!app.Environment.IsDevelopment())
// {
//     app.UseHttpsRedirection();
// }

// app.UseCors("AllowFrontend");
// app.UseAuthentication();
// app.UseAuthorization();

// app.MapControllers();
// app.MapHealthChecks("/health");

// try
// {
//     app.Logger.LogInformation("Application starting at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     app.Run();
// }
// catch (Exception ex)
// {
//     app.Logger.LogCritical(ex, "Application failed to start at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
//     throw;
// }


using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.OpenApi.Models;
using payroll.web.Data;
using payroll.web.Services; // Added for PayrollGenerationService
using FluentValidation;
using System.Reflection;
using Serilog;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// --- Serilog Logging ---
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services));

// --- Kestrel configuration ---
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:KeepAliveTimeoutMinutes", 5));
    options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(builder.Configuration.GetValue<int>("Kestrel:RequestHeadersTimeoutMinutes", 5));
});

// --- Add services ---
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Register services
builder.Services.AddScoped<IEarningsService, EarningsService>();
builder.Services.AddScoped<IDeductionService, DeductionService>();
builder.Services.AddScoped<CalendarImporter>();
builder.Services.AddScoped<IEmployeeSalaryMappingService, EmployeeSalaryMappingService>();
builder.Services.AddScoped<PayrollService>();
builder.Services.AddMemoryCache(); // Add memory cache service
builder.Services.AddScoped<PayrollGenerationService>(); // Register PayrollGenerationService

// --- CORS policy ---
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
if (allowedOrigins == null || allowedOrigins.Length == 0)
{
    throw new InvalidOperationException("CORS allowed origins are not configured in appsettings.json.");
}

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", corsBuilder =>
    {
        corsBuilder.WithOrigins(allowedOrigins)
                   .AllowAnyMethod()
                   .AllowAnyHeader()
                   .AllowCredentials();
    });
});

// --- EF Core DbContext ---
builder.Services.AddDbContext<PayrollDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging()
               .LogTo(Console.WriteLine, LogLevel.Information);
    }
});

// --- JWT Authentication ---
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
if (jwtKey.Length < 16) throw new InvalidOperationException("JWT Key must be at least 16 characters long.");
var issuer = builder.Configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured.");
var audience = builder.Configuration["Jwt:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

// --- Authorization ---
builder.Services.AddAuthorization();

// --- Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Payroll API",
        Version = "v1",
        Description = "API for Payroll Management System"
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    Console.WriteLine($"XML Path: {xmlPath}, Exists: {File.Exists(xmlPath)}");
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Enter JWT as: Bearer <token>",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddHealthChecks()
                .AddDbContextCheck<PayrollDbContext>();

var app = builder.Build();

// --- Global Exception Handler ---
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionHandlerPathFeature != null)
        {
            var ex = exceptionHandlerPathFeature.Error;
            app.Logger.LogError(ex, "Unhandled exception");
            var errorResponse = new
            {
                error = "An unexpected error occurred",
                details = app.Environment.IsDevelopment() ? ex.Message : null
            };
            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    });
});

// --- Serve static files from wwwroot ---
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Uploads")),
    RequestPath = "/Uploads"
});

// --- Swagger ---
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Payroll API V1");
    c.RoutePrefix = "swagger";
});

// --- Middleware pipeline ---
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

try
{
    app.Logger.LogInformation("Application starting at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
    app.Run();
}
catch (Exception ex)
{
    app.Logger.LogCritical(ex, "Application failed to start at {Time}", DateTime.UtcNow.AddHours(3).ToString("yyyy-MM-ddTHH:mm:ssZ"));
    throw;
}