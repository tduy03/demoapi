# DemoApi

API quản lý người dùng bằng ASP.NET Core .NET 8, Entity Framework Core và PostgreSQL.

## Cấu hình kết nối

`appsettings.json` chứa password nên **không được commit**. File này vẫn nằm trên máy bạn và đã được thêm vào `.gitignore`.

Để cấu hình trên máy khác:

```powershell
copy appsettings.example.json appsettings.json
```

Sau đó sửa `<your-password>` trong `appsettings.json`, hoặc dùng user-secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=UserManagementDb;Username=postgres;Password=<your-password>"
```

## Chạy ứng dụng

```powershell
dotnet restore
dotnet build
dotnet run
```

## Migration

```powershell
dotnet tool install --global dotnet-ef --version 8.0.8
dotnet ef database update
```
