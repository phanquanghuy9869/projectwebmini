using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .AddDatabase("lmsdb");

builder.AddProject<Projects.LMS_Api>("lms-api")
    .WithReference(sql);

builder.Build().Run();
