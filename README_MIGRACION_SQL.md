# Configuración SQL Server + Entity Framework Core

## 1. Instalar paquetes

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.EntityFrameworkCore.Design
```

## 2. Crear migración

```powershell
Add-Migration InitialCreate
```

## 3. Aplicar migración

```powershell
Update-Database
```

## 4. Ejecutar proyecto

```powershell
dotnet run
```

## 5. Swagger

```txt
https://localhost:xxxx/swagger
```

## 6. Permitir acceso desde otros dispositivos

Ejecutar:

```powershell
dotnet run --urls="http://0.0.0.0:5000"
```

Luego usar:

```txt
http://IP-DE-TU-PC:5000
```
