using AccountManagement.Model;
using AccountManagement.Persistence;
using DepotManagement.WebApi;
using FundsManagement;
using FundsManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using ReportDemo.Model;
using ReportDemo.Persistence;
using Security.AccessTokenHandling;
using System.Data.Fuse;
using System.Data.Fuse.Convenience;
using System.Data.Fuse.Ef;
using System.Data.Fuse.Ef.InstanceManagement;
using System.Data.Fuse.FileSupport;
using System.Data.Fuse.SchemaResolving;
using System.Web.UJMW;

var builder = WebApplication.CreateBuilder(args);

ITestService test = ServiceProxyFactory.CreateAdvancedProxy<ITestService, ITestService1, string>(
  (s) => {
    if (s == "Michael") {
      return new MichaelTestService();
    } else {
      return new LauraTestService();
    }
  }, "person"
);

test.DoStuff("Michael");
test.DoStuff("Laura");

Action<string, Action<ITestService1>> callOnInnerService = (s, c) => {
  ITestService1 innerService;
  if (s == "Michael") {
    innerService = new MichaelTestService();
  } else {
    innerService = new LauraTestService();
  }
  c(innerService);
  //dispose innerService
};

ITestService test2 = ServiceProxyFactory2.CreateCallbackAdapter<ITestService, ITestService1>(
  callOnInnerService, "person"
);
test2.DoStuff("Michael");
test2.DoStuff("Laura");
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(
  (options) => options.AddPolicy(
    "CorsAll",
    (builder) => builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()
  )
);

builder.Services.AddDbContext<AccountManagementDbContext>(
  options => options.UseSqlServer(
    "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DepotManagementDev;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
  )
);
builder.Services.AddDbContext<FundsManagementDbContext>(
  options => options.UseSqlServer(
    "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DepotManagementDev;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
  )
);
builder.Services.AddDbContext<ReportDbContext>(
  options => options.UseSqlServer(
    "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DepotManagementDev;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
  )
);

// AccountManagement: UniversalRepository
string connectionStringAccountMgmt = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DepotManagementDev;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
builder.Services.AddScoped<EfDictUniversalRepository>((s) => {
  IDbContextInstanceProvider dbContextProvider = new ShortLivingDbContextInstanceProvider(
    () => new AccountManagementDbContext(connectionStringAccountMgmt)
  );
  return new EfDictUniversalRepository(
     dbContextProvider,
     new DbContextRuntimeEntityResolver(dbContextProvider, true)
  );
});
builder.Services.AddScoped<IUniversalRepository>((s) => {
  IDbContextInstanceProvider dbContextProvider = new ShortLivingDbContextInstanceProvider(
    () => new AccountManagementDbContext(connectionStringAccountMgmt)
  );
  return new EfDictUniversalRepository(
     dbContextProvider,
     new DbContextRuntimeEntityResolver(dbContextProvider, true)
  );
});
builder.Services.AddScoped<ISchemaProvider>((s) => {
  IDbContextInstanceProvider dbContextProvider = new ShortLivingDbContextInstanceProvider(
    () => new AccountManagementDbContext(connectionStringAccountMgmt)
  );
  return new EfDictUniversalRepository(
     dbContextProvider,
     new DbContextRuntimeEntityResolver(dbContextProvider, true)
  );
});

//builder.Services.AddScoped<IRepository<Person, int>>((s) => {
//  return new FileRepository<Person, int>("F:\\FileDb", ModelReader.GetSchema(typeof(Person).Assembly, "AccountManagement.Model"));
//  return new EfRepository<Person, int>(s.GetService<AccountManagementDbContext>());
//});

// FundsManagement: MoodelVsEntityRepositories
builder.Services.AddScoped<IEfDataStore>((s) => {
  Func<FundsManagementDbContext> factory = () => {
    return new FundsManagementDbContext(connectionStringAccountMgmt);
  };
  IDbContextInstanceProvider dbContextProvider = new ShortLivingDbContextInstanceProvider<FundsManagementDbContext>(
    factory
  );
  return new EfDataStore<FundsManagementDbContext>(dbContextProvider);
});

builder.Services.AddScoped<RepositoryCollection>((s) => {
  RepositoryCollection? dataStore = new RepositoryCollection(
    new ListBasedEntityResolver(
      new Type[] { typeof(Fund), typeof(Depot), typeof(FundsTransaction) }
    )
  );
  IEfDataStore efDataStore = s.GetService<IEfDataStore>()!;
  dataStore.RegisterRepository(
    ConversionHelper.CreateModelVsEntityRepositry<Depot, DepotEntity, int>(
      efDataStore, dataStore
    )
  );
  dataStore.RegisterRepository(
    ConversionHelper.CreateModelVsEntityRepositry<FundsTransaction, FundsTransactionEntity, int>(
      s.GetService<IEfDataStore>()!, dataStore
    )
  );
  dataStore.RegisterRepository(
    ConversionHelper.CreateModelVsEntityRepositry<Fund, FundEntity, int>(
      s.GetService<IEfDataStore>()!, dataStore
    )
  );
  return dataStore;
});

builder.Services.AddScoped<DummyFundsDataStore>((s) => {
  RepositoryCollection? dataStore = s.GetService<RepositoryCollection>();
  if (dataStore == null) {
    throw new Exception("IFundsManagementDataStore is null");
  }
  return new DummyFundsDataStore(dataStore);
});

builder.Services.AddScoped<IRepository<Fund, int>>((s) => {
  RepositoryCollection? dataStore = s.GetService<RepositoryCollection>();
  if (dataStore == null) {
    throw new Exception("IFundsManagementDataStore is null");
  }
  return dataStore.GetRepository<Fund, int>();
});

builder.Services.AddScoped<IRepository<Depot, int>>((s) => {
  RepositoryCollection? dataStore = s.GetService<RepositoryCollection>();
  if (dataStore == null) {
    throw new Exception("IFundsManagementDataStore is null");
  }
  return dataStore.GetRepository<Depot, int>();
});

builder.Services.AddScoped<IRepository<FundsTransaction, int>>((s) => {
  RepositoryCollection? dataStore = s.GetService<RepositoryCollection>();
  if (dataStore == null) {
    throw new Exception("IFundsManagementDataStore is null");
  }
  return dataStore.GetRepository<FundsTransaction, int>();
});

// ReportService
//builder.Services.AddScoped<IReportService<Report>>((s) => {
//  return new EfReportService<Report>(
//    s.GetService<ReportDbContext>()!
//  );
//});

builder.Services.AddScoped<IReportService>((s) => {
  return new SqlReportService<Report>(
    "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=DepotManagementDev;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False",
    nameof(Report)
  );
});

// DemoService
builder.Services.AddSingleton<IDemoService, DemoService>();

// AuthTokenHandling

Security.AccessTokenHandling.AccessTokenValidator.ConfigureTokenValidation(
  new LocalJwtIntrospector("TestSecret")
);

// DynamicUjmwControllers
DynamicUjmwControllerOptions controllerOptions = new DynamicUjmwControllerOptions() {
  ControllerRoute = "AccountManagement",
  EnableRequestSidechannel = false,
  EnableResponseSidechannel = false,
  AuthAttribute = typeof(EvaluateBearerTokenAttribute),
  AuthAttributeConstructorParams = new object[] { new string[] { } }
};
DynamicUjmwControllerOptions controllerOptions2 = new DynamicUjmwControllerOptions() {
  ControllerRoute = "FundsManagement/Depot",
  EnableRequestSidechannel = false,
  EnableResponseSidechannel = false,
  AuthAttribute = typeof(EvaluateBearerTokenAttribute),
  AuthAttributeConstructorParams = new object[] { new string[] { } }
};

builder.Services.AddDynamicUjmwControllers(r => {
  r.AddControllerFor<ISchemaProvider>("AccountManagement");
  r.AddControllerFor<IUniversalRepository>("AccountManagement");
  //r.AddControllerFor<EfDictUniversalRepository>("AccountManagement");
  //r.AddControllerFor<IRepository<Depot, int>>(controllerOptions2);
  r.AddControllerFor<IRepository<Fund, int>>("FundsManagement/Fund");
  //r.AddControllerFor<IRepository<FundsTransaction, int>>("FundsManagement/FundsTransaction");
  r.AddControllerFor<IRepository<Person, int>>("FundsManagement/Person");
  r.AddControllerFor<IReportService>("ReportService");
  //r.AddControllerFor<DummyFundsDataStore>("FundsManagement",(opt) => { opt }); //TODO_KRN: Naming Conflict of Response/Request objects???
  r.AddControllerFor<IDemoService>("DemoService");
});

var app = builder.Build();

app.UseCors("CorsAll");

using (var serviceScope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope()) {
  AccountManagementDbContext? context = serviceScope.ServiceProvider.GetService<AccountManagementDbContext>();
  if (context != null) {
    context.Database.Migrate();
  }
  FundsManagementDbContext? context2 = serviceScope.ServiceProvider.GetService<FundsManagementDbContext>();
  if (context2 != null) {
    context2.Database.Migrate();
  }
  ReportDbContext? context3 = serviceScope.ServiceProvider.GetService<ReportDbContext>();
  if (context3 != null) {
    context3.Database.Migrate();
    string[] Users = new string[] {
      "Admin", "User1", "Rafi", "Jean Claude","Bruce","Jackie","Jet"
    };
    string[] Applications = new string[] {
      "DepotManagement", "FundsManagement", "ReportService"
    };
    string[] Actions = new string[] {
      "Read", "Write", "Delete","Execute","Administrate","Report","ReportAdministrate"
    };
    DateTime[] ExecutionDates = new DateTime[] {
      DateTime.Now, DateTime.Now.AddDays(-1), DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-3), DateTime.Now.AddDays(-4)
    };
    string[] Servers = new string[] {
      "Server1", "Server2", "Server3", "Server4", "Server5"
    };
    foreach (string action in Actions) {
      foreach (string user in Users) {
        foreach (string application in Applications) {
          foreach (DateTime executionDate in ExecutionDates) {
            foreach (string server in Servers) {
              int count = Random.Shared.Next(1, 10);
              for (int i = 0; i < count; i++) {
                //context3.Reports.Add(new Report() {
                //  Action = action,
                //  User = user,
                //  Application = application,
                //  ExecutionDate = executionDate,
                //  Server = server,
                //  Duration = Random.Shared.Next(1, 1000)
                //});
              }
            }
          }
        }
      }
    }
    context3.SaveChanges();
  }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
