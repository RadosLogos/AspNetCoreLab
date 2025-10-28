# Asp.Net Core Lab

This repository contains a collection of labs and exercises designed to help developers learn and practice ASP.NET Core development. 
Each lab focuses on different aspects of ASP.NET Core, 
including web APIs, MVC, Razor Pages, authentication, and more.

This project will use clean architecture principles to ensure a well-structured 
and maintainable codebase.

## Clean Architecture Overview


## Windows Authentication

```code
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
builder.Services.AddAuthorization(options => 
{
    options.FallbackPolicy = options.DefaultPolicy;
});

app.UseAuthentication();
app.UseAuthorization();

```

### Show Login User Name
```code
<li class="nav-item ms-auto">
    @if (User.Identity.IsAuthenticated)
    {
        var fullUserName = User.Identity.Name;
        var parts = fullUserName.Split('\\');
        var userNameOnly = parts.Length > 1 ? parts[1] : fullUserName;
        <span class="nav-link text-dark">
            User: @userNameOnly
        </span>
    }
    else
    {
        <span class="nav-link text-dark">
            User: Guest
        </span>
    }
</li>
```



## Serilog Configuration

```code
"Serilog": {
    "Using": [],
    "MinimumLevel": {
      "Default": "Error",
      "Override": {
        "Microsoft": "Error",
        "System": "Error",
        "Microsoft.Hosting.Lifetime": "Information",
        "Microsoft.AspNetCore": "Error"
      }
    },
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "../AspNetCoreLab.Log/log-.txt",
          "rollingInterval": "Day"
        }
      }
    ],
    "Enrich": [
      "FromLogContext",
      "WithMachineName",
      "WithProcessId",
      "WithThreadId"
    ],
    "Properties": {
      "ApplicationName": "AspNetCoreLab"
    }
  },

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));


```